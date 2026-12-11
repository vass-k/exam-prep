using System.ComponentModel.DataAnnotations;

namespace exam_prep.DTOs
{
    public class CreateClientDto
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be 2 to 50 characters.")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be 2 to 50 characters.")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Enter a valid phone number.")]
        public string PhoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = null!;
    }

    public class UpdateClientDto : CreateClientDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Client ID must be positive.")]
        public int Id { get; set; }
    }

    public class ClientDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
    }

    public class ClientDetailsDto : ClientDto
    {
        public long RemainingAmount { get; set; }
        public List<LoanDto> Loans { get; set; } = new List<LoanDto>();
    }
}