using System.ComponentModel.DataAnnotations;
using Moq;
using TechnicianPlatform.BLL.Interfaces;
using TechnicianPlatform.Validators;

namespace TechnicianPlatform.Tests.Web
{
    // [UniqueEmail] / [UniquePhone] with a mocked IAccountService (Moq).
    public class UniqueEmailAttributeTests
    {
        private static ValidationContext ContextWith(IAccountService service)
        {
            var provider = new Mock<IServiceProvider>();
            provider.Setup(p => p.GetService(typeof(IAccountService))).Returns(service);
            return new ValidationContext(new object(), provider.Object, null);
        }

        [Fact]
        public void Email_AlreadyUsed_ReturnsTheError()
        {
            var service = new Mock<IAccountService>();
            service.Setup(s => s.IsEmailInUseAsync("used@test.local")).ReturnsAsync(true);
            var attribute = new UniqueEmailAttribute { ErrorMessage = "Email is already registered." };

            var result = attribute.GetValidationResult("used@test.local", ContextWith(service.Object));

            Assert.NotNull(result);
            Assert.Equal("Email is already registered.", result!.ErrorMessage);
        }

        [Fact]
        public void Email_Free_IsValid()
        {
            var service = new Mock<IAccountService>();
            service.Setup(s => s.IsEmailInUseAsync(It.IsAny<string>())).ReturnsAsync(false);
            var attribute = new UniqueEmailAttribute { ErrorMessage = "Email is already registered." };

            Assert.Equal(ValidationResult.Success, attribute.GetValidationResult("new@test.local", ContextWith(service.Object)));
        }

        [Fact]
        public void Email_Empty_IsLeftToTheRequiredRule()
        {
            var service = new Mock<IAccountService>();
            var attribute = new UniqueEmailAttribute { ErrorMessage = "Email is already registered." };

            Assert.Equal(ValidationResult.Success, attribute.GetValidationResult("", ContextWith(service.Object)));
            service.Verify(s => s.IsEmailInUseAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Phone_AlreadyUsed_ReturnsTheError()
        {
            var service = new Mock<IAccountService>();
            service.Setup(s => s.IsPhoneInUseAsync("01000000001")).ReturnsAsync(true);
            var attribute = new UniquePhoneAttribute { ErrorMessage = "Phone number is already registered." };

            var result = attribute.GetValidationResult(" 01000000001 ", ContextWith(service.Object));

            Assert.Equal("Phone number is already registered.", result!.ErrorMessage);
        }
    }
}
