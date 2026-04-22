using GLMS.Web.Models;

namespace GLMS.Web.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            // Only seed if empty
            if (context.Clients.Any()) return;

            var clients = new List<Client>
            {
                new Client
                {
                    Name = "Acme Freight Co.",
                    ContactDetails = "acme@freight.com | +27 11 123 4567",
                    Region = "Africa"
                },
                new Client
                {
                    Name = "Global Ship Ltd.",
                    ContactDetails = "info@globalship.com | +1 800 555 0199",
                    Region = "North America"
                },
                new Client
                {
                    Name = "EuroLogix GmbH",
                    ContactDetails = "contact@eurologix.de | +49 30 1234567",
                    Region = "Europe"
                }
            };

            context.Clients.AddRange(clients);
            await context.SaveChangesAsync();

            var contracts = new List<Contract>
            {
                new Contract
                {
                    ClientId = clients[0].Id,
                    StartDate = DateTime.UtcNow.AddDays(-30),
                    EndDate = DateTime.UtcNow.AddDays(60),
                    Status = ContractStatus.Active,
                    ServiceLevel = ServiceLevel.Premium
                },
                new Contract
                {
                    ClientId = clients[1].Id,
                    StartDate = DateTime.UtcNow.AddDays(-90),
                    EndDate = DateTime.UtcNow.AddDays(-10),
                    Status = ContractStatus.Expired,
                    ServiceLevel = ServiceLevel.Standard
                },
                new Contract
                {
                    ClientId = clients[2].Id,
                    StartDate = DateTime.UtcNow.AddDays(-5),
                    EndDate = DateTime.UtcNow.AddDays(90),
                    Status = ContractStatus.Active,
                    ServiceLevel = ServiceLevel.Express
                },
                new Contract
                {
                    ClientId = clients[0].Id,
                    StartDate = DateTime.UtcNow.AddDays(10),
                    EndDate = DateTime.UtcNow.AddDays(120),
                    Status = ContractStatus.Draft,
                    ServiceLevel = ServiceLevel.Standard
                }
            };

            context.Contracts.AddRange(contracts);
            await context.SaveChangesAsync();

            var serviceRequests = new List<ServiceRequest>
            {
                new ServiceRequest
                {
                    ContractId = contracts[0].Id,
                    Description = "Freight pickup from Johannesburg warehouse to Durban port.",
                    CostUSD = 1500m,
                    CostZAR = 27750m,
                    ExchangeRateUsed = 18.5m,
                    Status = RequestStatus.InProgress,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new ServiceRequest
                {
                    ContractId = contracts[2].Id,
                    Description = "Express delivery of automotive parts to Frankfurt.",
                    CostUSD = 3200m,
                    CostZAR = 59200m,
                    ExchangeRateUsed = 18.5m,
                    Status = RequestStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-2)
                }
            };

            context.ServiceRequests.AddRange(serviceRequests);
            await context.SaveChangesAsync();
        }
    }
}