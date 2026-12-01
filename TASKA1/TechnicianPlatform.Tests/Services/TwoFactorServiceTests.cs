using Microsoft.AspNetCore.Identity;
using Moq;
using TechnicianPlatform.BLL.Services;
using TechnicianPlatform.DAL.Entities;
using TechnicianPlatform.DAL.Enums;

namespace TechnicianPlatform.Tests.Services
{
    // TwoFactorService with a mocked UserManager (Moq): no database, only the rules.
    public class TwoFactorServiceTests
    {
        private readonly Mock<UserManager<User>> _userManager;
        private readonly TwoFactorService _service;
        private readonly User _user = new() { Id = 7, Email = "user@test.local", TwoFactorEnabled = true };

        public TwoFactorServiceTests()
        {
            _userManager = new Mock<UserManager<User>>(
                Mock.Of<IUserStore<User>>(), null!, null!, null!, null!, null!, null!, null!, null!);
            _userManager.Setup(m => m.FindByIdAsync("7")).ReturnsAsync(_user);
            _service = new TwoFactorService(_userManager.Object);
        }

        private void UserIsAdmin(bool isAdmin) =>
            _userManager.Setup(m => m.IsInRoleAsync(_user, UserRole.Admin.ToString())).ReturnsAsync(isAdmin);

        [Fact]
        public async Task Disable_Admin_IsRefused()
        {
            UserIsAdmin(true);

            var result = await _service.DisableAsync(7);

            Assert.False(result.Succeeded);
            Assert.Equal("Two-factor authentication is required for Admin accounts.", result.ErrorMessage);
            _userManager.Verify(m => m.SetTwoFactorEnabledAsync(It.IsAny<User>(), It.IsAny<bool>()), Times.Never);
        }

        [Fact]
        public async Task Disable_Customer_TurnsOffAndResetsKey()
        {
            UserIsAdmin(false);
            _userManager.Setup(m => m.SetTwoFactorEnabledAsync(_user, false)).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(m => m.ResetAuthenticatorKeyAsync(_user)).ReturnsAsync(IdentityResult.Success);

            var result = await _service.DisableAsync(7);

            Assert.True(result.Succeeded);
            _userManager.Verify(m => m.SetTwoFactorEnabledAsync(_user, false), Times.Once);
            _userManager.Verify(m => m.ResetAuthenticatorKeyAsync(_user), Times.Once);
        }

        [Fact]
        public async Task Enable_WrongCode_DoesNotTurnOn()
        {
            _userManager.Setup(m => m.VerifyTwoFactorTokenAsync(_user, It.IsAny<string>(), "000000")).ReturnsAsync(false);

            var result = await _service.EnableAsync(7, "000 000");

            Assert.False(result.Succeeded);
            _userManager.Verify(m => m.SetTwoFactorEnabledAsync(It.IsAny<User>(), true), Times.Never);
        }

        [Fact]
        public async Task Enable_RightCode_TurnsOnAndReturnsTenRecoveryCodes()
        {
            var codes = Enumerable.Range(1, 10).Select(i => "code" + i).ToList();
            _userManager.Setup(m => m.VerifyTwoFactorTokenAsync(_user, It.IsAny<string>(), "123456")).ReturnsAsync(true);
            _userManager.Setup(m => m.SetTwoFactorEnabledAsync(_user, true)).ReturnsAsync(IdentityResult.Success);
            _userManager.Setup(m => m.GenerateNewTwoFactorRecoveryCodesAsync(_user, 10)).ReturnsAsync(codes);

            // Spaces and dashes typed by the user are ignored.
            var result = await _service.EnableAsync(7, "123-456");

            Assert.True(result.Succeeded);
            Assert.Equal(10, result.Data!.Count());
            _userManager.Verify(m => m.SetTwoFactorEnabledAsync(_user, true), Times.Once);
        }

        [Fact]
        public async Task GetStatus_Admin_IsRequired()
        {
            UserIsAdmin(true);
            _userManager.Setup(m => m.CountRecoveryCodesAsync(_user)).ReturnsAsync(8);

            var status = await _service.GetStatusAsync(7);

            Assert.True(status.IsEnabled);
            Assert.True(status.IsRequired);
            Assert.Equal(8, status.RecoveryCodesLeft);
        }
    }
}
