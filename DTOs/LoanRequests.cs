using System.ComponentModel.DataAnnotations;

namespace exam_prep.DTOs
{
    public class CreateLoanDto : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "Client ID must be positive.")]
        public int ClientId { get; set; }

        public DateTimeOffset ReceivedAt { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Total amount must be positive.")]
        public int TotalAmount { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Returned amount cannot be negative.")]
        public int ReturnedAmount { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ReceivedAt == default)
            {
                yield return new ValidationResult("A received date is required.", new[] { nameof(ReceivedAt) });
            }

            if (ReturnedAmount > TotalAmount)
            {
                yield return new ValidationResult("Returned amount cannot exceed the total amount.", new[] { nameof(ReturnedAmount) });
            }
        }
    }

    public class UpdateLoanDto : CreateLoanDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Loan ID must be positive.")]
        public int Id { get; set; }
    }
}