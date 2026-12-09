using Microsoft.AspNetCore.Http;
using TechnicianPlatform.Helpers;

namespace TechnicianPlatform.Tests.Web
{
    // Upload checks on the server: work photos and documents up to 1 MB, request photos up to 5 MB.
    public class UploadRulesTests
    {
        private static IFormFile FileOf(string name, long size) =>
            new FormFile(new MemoryStream(new byte[1]), 0, size, "File", name);

        [Theory]
        [InlineData("work.jpg", 1024 * 1024, true)]       // exactly 1 MB
        [InlineData("work.jpg", 1024 * 1024 + 1, false)]  // over 1 MB
        [InlineData("id.pdf", 500 * 1024, false)]         // not a photo type
        [InlineData("work.exe", 10, false)]
        public void WorkPhoto_OneMegabyteLimit(string name, long size, bool expected)
        {
            Assert.Equal(expected, UploadRules.IsValid(FileOf(name, size), UploadRules.PhotoTypes, UploadRules.SmallMaxBytes));
        }

        [Fact]
        public void Document_OverOneMegabyte_IsRefused_RequestPhoto_StillFiveMegabytes()
        {
            Assert.False(UploadRules.IsValid(FileOf("id.pdf", 2 * 1024 * 1024), UploadRules.DocumentTypes, UploadRules.SmallMaxBytes));
            Assert.True(UploadRules.IsValid(FileOf("problem.jpg", 2 * 1024 * 1024), UploadRules.PhotoTypes));
        }
    }
}
