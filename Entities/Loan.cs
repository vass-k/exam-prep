using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace exam_prep.Entities
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime ReceivedAt { get; set; }

        [Required]
        public int TotalAmount { get; set; }

        [Required]
        public int ReturnedAmount { get; set; }

        public int ClientId { get; set; }

        [ForeignKey(nameof(ClientId))]
        public Client Client { get; set; } = null!;
    }
}
