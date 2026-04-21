using GLMS.Web.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace GLMS.Tests.Tests
{
    public class CurrencyServiceTests
    {
        private readonly CurrencyService _currencyService;

        public CurrencyServiceTests()
        {
            var httpClient = new HttpClient();
            var logger = NullLogger<CurrencyService>.Instance;
            _currencyService = new CurrencyService(httpClient, logger);
        }

        [Fact]
        public void ConvertUsdToZar_CorrectCalculation()
        {
            // Arrange
            decimal usdAmount = 100m;
            decimal rate = 18.5m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(1850.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroAmount_ReturnsZero()
        {
            // Arrange
            decimal usdAmount = 0m;
            decimal rate = 18.5m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(0m, result);
        }

        [Fact]
        public void ConvertUsdToZar_RoundsToTwoDecimalPlaces()
        {
            // Arrange
            decimal usdAmount = 10m;
            decimal rate = 18.333m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(183.33m, result);
        }

        [Fact]
        public void ConvertUsdToZar_LargeAmount_CalculatesCorrectly()
        {
            // Arrange
            decimal usdAmount = 50000m;
            decimal rate = 19.25m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(962500.00m, result);
        }

        [Fact]
        public void ConvertUsdToZar_SmallFractionalAmount_CalculatesCorrectly()
        {
            // Arrange
            decimal usdAmount = 0.99m;
            decimal rate = 18.5m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(18.32m, result);
        }

        [Fact]
        public void ConvertUsdToZar_ZeroRate_ReturnsZero()
        {
            // Arrange
            decimal usdAmount = 100m;
            decimal rate = 0m;

            // Act
            decimal result = _currencyService.ConvertUsdToZar(usdAmount, rate);

            // Assert
            Assert.Equal(0m, result);
        }
    }
}