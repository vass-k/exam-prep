using System.ComponentModel.DataAnnotations;
using exam_prep.Data;
using exam_prep.DTOs;
using exam_prep.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace exam_prep.Controllers
{
    [ApiController]
    [Route("api/loans")]
    public class LoansController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LoansController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LoanDetailsDto>>> GetAll(
            [FromQuery, Range(1, int.MaxValue)] int? clientId, CancellationToken cancellationToken)
        {
            var query = _context.Loans.AsNoTracking();
            if (clientId.HasValue)
            {
                query = query.Where(loan => loan.ClientId == clientId.Value);
            }

            var loans = await query.Include(loan => loan.Client).OrderBy(loan => loan.Id).ToListAsync(cancellationToken);
            return loans.Select(ToDetailsDto).ToList();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LoanDetailsDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var loan = await _context.Loans.AsNoTracking().Include(loan => loan.Client)
                .SingleOrDefaultAsync(loan => loan.Id == id, cancellationToken);

            return loan is null ? NotFound() : Ok(ToDetailsDto(loan));
        }

        [HttpPost]
        public async Task<ActionResult<LoanDetailsDto>> Create(CreateLoanDto request, CancellationToken cancellationToken)
        {
            var client = await _context.Clients.SingleOrDefaultAsync(client => client.Id == request.ClientId, cancellationToken);
            if (client is null)
            {
                return ClientNotFound(request.ClientId);
            }

            var loan = new Loan
            {
                Client = client,
                ReceivedAt = request.ReceivedAt.UtcDateTime,
                TotalAmount = request.TotalAmount,
                ReturnedAmount = request.ReturnedAmount
            };

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = loan.Id }, ToDetailsDto(loan));
        }

        [HttpPut]
        public async Task<ActionResult<LoanDto>> Update(UpdateLoanDto request, CancellationToken cancellationToken)
        {
            var loan = await _context.Loans.SingleOrDefaultAsync(loan => loan.Id == request.Id, cancellationToken);
            if (loan is null)
            {
                return NotFound();
            }

            if (!await _context.Clients.AnyAsync(client => client.Id == request.ClientId, cancellationToken))
            {
                return ClientNotFound(request.ClientId);
            }

            loan.ClientId = request.ClientId;
            loan.ReceivedAt = request.ReceivedAt.UtcDateTime;
            loan.TotalAmount = request.TotalAmount;
            loan.ReturnedAmount = request.ReturnedAmount;
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ToDto(loan));
        }

        [HttpDelete]
        public async Task<ActionResult<LoanDto>> Delete(
            [FromQuery, BindRequired, Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
        {
            var loan = await _context.Loans.SingleOrDefaultAsync(loan => loan.Id == id, cancellationToken);
            if (loan is null)
            {
                return NotFound();
            }

            _context.Loans.Remove(loan);
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ToDto(loan));
        }

        private ObjectResult ClientNotFound(int clientId) => Problem(
            statusCode: StatusCodes.Status404NotFound,
            detail: $"Client {clientId} was not found.");

        private static LoanDto ToDto(Loan loan) => new LoanDto
        {
            Id = loan.Id,
            ClientId = loan.ClientId,
            ReceivedAt = DateTime.SpecifyKind(loan.ReceivedAt, DateTimeKind.Utc),
            TotalAmount = loan.TotalAmount,
            ReturnedAmount = loan.ReturnedAmount
        };

        private static LoanDetailsDto ToDetailsDto(Loan loan) => new LoanDetailsDto
        {
            Id = loan.Id,
            ClientId = loan.ClientId,
            ReceivedAt = DateTime.SpecifyKind(loan.ReceivedAt, DateTimeKind.Utc),
            TotalAmount = loan.TotalAmount,
            ReturnedAmount = loan.ReturnedAmount,
            Client = new ClientDto
            {
                Id = loan.Client.Id,
                FirstName = loan.Client.FirstName,
                LastName = loan.Client.LastName,
                PhoneNumber = loan.Client.PhoneNumber,
                Email = loan.Client.Email
            }
        };
    }
}