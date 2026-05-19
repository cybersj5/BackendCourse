using Application.Features.Rentals.Commands.ActivateRental;
using Application.Features.Rentals.Commands.CancelRental;
using Application.Features.Rentals.Commands.ReserveRental;
using Application.Features.Rentals.Commands.ReturnRental;
using Application.Features.Rentals.Queries.GetRental;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ScooterRental.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RentalsController : ControllerBase
    {
        private readonly ReserveRentalCommandHandler _reserveHandler;
        private readonly ActivateRentalCommandHandler _activateHandler;
        private readonly ReturnRentalCommandHandler _returnHandler;
        private readonly CancelRentalCommandHandler _cancelHandler;
        private readonly GetRentalQueryHandler _getHandler;
        public RentalsController(
        ReserveRentalCommandHandler reserveHandler,
        ActivateRentalCommandHandler activateHandler,
        ReturnRentalCommandHandler returnHandler,
        CancelRentalCommandHandler cancelHandler,
        GetRentalQueryHandler getHandler)
        {
            _reserveHandler = reserveHandler;
            _activateHandler = activateHandler;
            _returnHandler = returnHandler;
            _cancelHandler = cancelHandler;
            _getHandler = getHandler;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Reserve([FromBody] ReserveRentalRequest request, CancellationToken ct)
        {
            var command = new ReserveRentalCommand(request.ScooterId, request.UserId, request.StartDate, request.EndDate);
            var result = await _reserveHandler.Handle(command, ct);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [Authorize]
        [HttpPost("{id:guid}/activate")]
        public async Task<IActionResult> Activate([FromBody] ActivateRentalRequest request, CancellationToken ct)
        {
            var command = new ActivateRentalCommand(request.RentalId);
            var result = await _activateHandler.Handle(command, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("{id:guid}/return")]
        public async Task<IActionResult> Return([FromBody] ReturnRentalRequest request, CancellationToken ct)
        {
            var command = new ReturnRentalCommand(request.RentalId);
            var result = await _returnHandler.Handle(command, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("{id:guid}/cancel")]
        public async Task<IActionResult> Cancel([FromBody] CancelRentalRequest request, CancellationToken ct)
        {
            var command = new CancelRentalCommand(request.RentalId);
            var result = await _cancelHandler.Handle(command, ct);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken ct)
        {
            var query = new GetRentalQuery(id);
            var result = await _getHandler.Handle(query, ct);
            return Ok(result);
        }
    }
}
