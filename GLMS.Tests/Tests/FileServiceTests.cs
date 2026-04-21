using GLMS.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using Moq;

namespace GLMS.Tests.Tests
{
    public class FileServiceTests
    {
        private readonly FileService _fileService;

        public FileServiceTests()
        {
            var mockEnv = new Mock<IWebHostEnvironment>();
            mockEnv.Setup(e => e.WebRootPath).Returns("wwwroot");
            _fileService = new FileService(mockEnv.Object);
        }

        private IFormFile CreateMockFile(string fileName, long size = 1024)
        {
            var mockFile = new Mock<IFormFile>();
            mockFile.Setup(f => f.FileName).Returns(fileName);
            mockFile.Setup(f => f.Length).Returns(size);
            return mockFile.Object;
        }

        // ✅ Happy path
        [Fact]
        public void ValidateFile_ValidPdf_ReturnsTrue()
        {
            // Arrange
            var file = CreateMockFile("agreement.pdf");

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.True(isValid);
            Assert.Equal(string.Empty, errorMessage);
        }

        // ❌ Wrong file type
        [Fact]
        public void ValidateFile_ExeFile_ReturnsFalse()
        {
            // Arrange
            var file = CreateMockFile("malicious.exe");

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.False(isValid);
            Assert.Equal("Only PDF files are allowed.", errorMessage);
        }

        // ❌ Wrong file type - .docx
        [Fact]
        public void ValidateFile_DocxFile_ReturnsFalse()
        {
            // Arrange
            var file = CreateMockFile("document.docx");

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.False(isValid);
            Assert.Equal("Only PDF files are allowed.", errorMessage);
        }

        // ❌ Wrong file type - .jpg
        [Fact]
        public void ValidateFile_JpgFile_ReturnsFalse()
        {
            // Arrange
            var file = CreateMockFile("image.jpg");

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.False(isValid);
            Assert.Equal("Only PDF files are allowed.", errorMessage);
        }

        // ❌ File too large
        [Fact]
        public void ValidateFile_FileTooLarge_ReturnsFalse()
        {
            // Arrange - 11MB file
            var file = CreateMockFile("large.pdf", 11 * 1024 * 1024);

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.False(isValid);
            Assert.Equal("File size cannot exceed 10MB.", errorMessage);
        }

        // ❌ Null file
        [Fact]
        public void ValidateFile_NullFile_ReturnsFalse()
        {
            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(null!);

            // Assert
            Assert.False(isValid);
            Assert.Equal("No file selected.", errorMessage);
        }

        // ❌ Empty file
        [Fact]
        public void ValidateFile_EmptyFile_ReturnsFalse()
        {
            // Arrange - 0 bytes
            var file = CreateMockFile("empty.pdf", 0);

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.False(isValid);
            Assert.Equal("No file selected.", errorMessage);
        }

        // ✅ Exactly at size limit
        [Fact]
        public void ValidateFile_ExactlyAtSizeLimit_ReturnsTrue()
        {
            // Arrange - exactly 10MB
            var file = CreateMockFile("limit.pdf", 10 * 1024 * 1024);

            // Act
            var (isValid, errorMessage) = _fileService.ValidateFile(file);

            // Assert
            Assert.True(isValid);
            Assert.Equal(string.Empty, errorMessage);
        }
    }
}