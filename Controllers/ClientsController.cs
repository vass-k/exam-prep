using System.ComponentModel.DataAnnotations;
using exam_prep.Data;
using exam_prep.DTOs;
using exam_prep.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace exam_prep.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ClientsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ClientDetailsDto>>> GetAll([FromQuery] string? search, CancellationToken cancellationToken)
        {
            var clients = _context.Clients.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                clients = clients.Where(client => (client.FirstName + " " + client.LastName).Contains(term)
                    || client.PhoneNumber.Contains(term) || client.Email.Contains(term));
            }

            return await WithDetails(clients.OrderBy(client => client.Id)).ToListAsync(cancellationToken);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ClientDetailsDto>> GetById(int id, CancellationToken cancellationToken)
        {
            var client = await WithDetails(_context.Clients.AsNoTracking().Where(client => client.Id == id))
                .SingleOrDefaultAsync(cancellationToken);
            return client is null ? NotFound() : Ok(client);
        }

        [HttpPost]
        public async Task<ActionResult<ClientDto>> Create(CreateClientDto request, CancellationToken cancellationToken)
        {
            var client = new Client
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetById), new { id = client.Id }, ToDto(client));
        }

        [HttpPut]
        public async Task<ActionResult<ClientDto>> Update(UpdateClientDto request, CancellationToken cancellationToken)
        {
            var client = await _context.Clients.SingleOrDefaultAsync(client => client.Id == request.Id, cancellationToken);
            if (client is null)
            {
                return NotFound();
            }

            client.FirstName = request.FirstName;
            client.LastName = request.LastName;
            client.PhoneNumber = request.PhoneNumber;
            client.Email = request.Email;
            await _context.SaveChangesAsync(cancellationToken);

            return Ok(ToDto(client));
        }

        [HttpDelete]
        public async Task<ActionResult<ClientDto>> Delete(
            [FromQuery, BindRequired, Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
        {
            var client = await _context.Clients.SingleOrDefaultAsync(client => client.Id == id, cancellationToken);
            if (client is null)
            {
                return NotFound();
            }

            if (await _context.Loans.AnyAsync(loan => loan.ClientId == id, cancellationToken))
            {
                return ClientHasLoans();
            }

            _context.Clients.Remove(client);
            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
            {
                // A loan can be added between the check and the delete.
                return ClientHasLoans();
            }

            return Ok(ToDto(client));
        }

        private ObjectResult ClientHasLoans() => Problem(
            statusCode: StatusCodes.Status409Conflict,
            detail: "The client cannot be deleted while they have loan records.");

        private static IQueryable<ClientDetailsDto> WithDetails(IQueryable<Client> clients) =>
            clients.Select(client => new ClientDetailsDto
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                PhoneNumber = client.PhoneNumber,
                Email = client.Email,
                RemainingAmount = client.Loans.Sum(loan => (long?)loan.TotalAmount - loan.ReturnedAmount) ?? 0L,
                Loans = client.Loans.OrderBy(loan => loan.Id)
                    .Select(loan => new LoanDto
                    {
                        Id = loan.Id,
                        ClientId = loan.ClientId,
                        ReceivedAt = DateTime.SpecifyKind(loan.ReceivedAt, DateTimeKind.Utc),
                        TotalAmount = loan.TotalAmount,
                        ReturnedAmount = loan.ReturnedAmount
                    })
                    .ToList()
            });

        private static ClientDto ToDto(Client client) => new ClientDto
        {
            Id = client.Id,
            FirstName = client.FirstName,
            LastName = client.LastName,
            PhoneNumber = client.PhoneNumber,
            Email = client.Email
        };
    }
}
