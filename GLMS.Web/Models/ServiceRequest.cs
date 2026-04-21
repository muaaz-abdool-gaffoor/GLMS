using System.ComponentModel.DataAnnotations;

namespace GLMS.Web.Models
{
    public enum RequestStatus
    {
        Pending,
        InProgress,
        Completed,
        Cancelled
    }

    public class ServiceRequest
    {
        public int Id { get; set; }

        [Required]
        public int ContractId { get; set; }
        public Contract? Contract { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Amount in USD (entered by user)
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost must be greater than 0")]
        public decimal CostUSD { get; set; }

        // Auto-calculated ZAR amount
        public decimal CostZAR { get; set; }

        // Exchange rate used at time of creation
        public decimal ExchangeRateUsed { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}