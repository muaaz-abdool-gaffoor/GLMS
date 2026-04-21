using GLMS.Web.Models;

namespace GLMS.Tests.Helpers
{
    public static class TestHelpers
    {
        public static Contract CreateActiveContract(int id = 1)
        {
            return new Contract
            {
                Id = id,
                ClientId = 1,
                StartDate = DateTime.UtcNow.AddDays(-10),
                EndDate = DateTime.UtcNow.AddDays(30),
                Status = ContractStatus.Active,
                ServiceLevel = ServiceLevel.Standard
            };
        }

        public static Contract CreateExpiredContract(int id = 2)
        {
            return new Contract
            {
                Id = id,
                ClientId = 1,
                StartDate = DateTime.UtcNow.AddDays(-60),
                EndDate = DateTime.UtcNow.AddDays(-10),
                Status = ContractStatus.Expired,
                ServiceLevel = ServiceLevel.Standard
            };
        }

        public static Contract CreateOnHoldContract(int id = 3)
        {
            return new Contract
            {
                Id = id,
                ClientId = 1,
                StartDate = DateTime.UtcNow.AddDays(-5),
                EndDate = DateTime.UtcNow.AddDays(30),
                Status = ContractStatus.OnHold,
                ServiceLevel = ServiceLevel.Standard
            };
        }
    }
}