namespace exam_prep.DTOs
{
    public class LoanDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime ReceivedAt { get; set; }
        public int TotalAmount { get; set; }
        public int ReturnedAmount { get; set; }
    }

    public class LoanDetailsDto : LoanDto
    {
        public ClientDto Client { get; set; } = null!;
    }
}