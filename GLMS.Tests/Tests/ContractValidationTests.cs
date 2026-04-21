using GLMS.Web.Services;
using GLMS.Tests.Helpers;

namespace GLMS.Tests.Tests
{
    public class ContractValidationTests
    {
        private readonly ContractValidationService _validationService;

        public ContractValidationTests()
        {
            _validationService = new ContractValidationService();
        }

        // ✅ Active contract should pass
        [Fact]
        public void ValidateForServiceRequest_ActiveContract_ReturnsTrue()
        {
            // Arrange
            var contract = TestHelpers.CreateActiveContract();

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.True(isValid);
            Assert.Equal(string.Empty, errorMessage);
        }

        // ❌ Expired contract should fail
        [Fact]
        public void ValidateForServiceRequest_ExpiredContract_ReturnsFalse()
        {
            // Arrange
            var contract = TestHelpers.CreateExpiredContract();

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.False(isValid);
            Assert.NotEmpty(errorMessage);
        }

        // ❌ OnHold contract should fail
        [Fact]
        public void ValidateForServiceRequest_OnHoldContract_ReturnsFalse()
        {
            // Arrange
            var contract = TestHelpers.CreateOnHoldContract();

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.False(isValid);
            Assert.NotEmpty(errorMessage);
        }

        // ❌ Draft contract should fail
        [Fact]
        public void ValidateForServiceRequest_DraftContract_ReturnsFalse()
        {
            // Arrange
            var contract = TestHelpers.CreateActiveContract();
            contract.Status = GLMS.Web.Models.ContractStatus.Draft;

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.False(isValid);
            Assert.NotEmpty(errorMessage);
        }

        // ❌ Contract not yet started should fail
        [Fact]
        public void ValidateForServiceRequest_FutureContract_ReturnsFalse()
        {
            // Arrange
            var contract = TestHelpers.CreateActiveContract();
            contract.StartDate = DateTime.UtcNow.AddDays(5);
            contract.EndDate = DateTime.UtcNow.AddDays(30);

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.False(isValid);
            Assert.NotEmpty(errorMessage);
        }

        // ❌ Contract end date is today (boundary case)
        [Fact]
        public void ValidateForServiceRequest_ContractEndsToday_ReturnsTrue()
        {
            // Arrange
            var contract = TestHelpers.CreateActiveContract();
            contract.EndDate = DateTime.UtcNow.AddHours(1); // end of today with buffer

            // Act
            var (isValid, errorMessage) = _validationService.ValidateForServiceRequest(contract);

            // Assert
            Assert.True(isValid);
            Assert.Equal(string.Empty, errorMessage);
        }
    }
}