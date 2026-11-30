using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Application.Reservations.Queries.GetAllReservations;
using OmniReserve.Domain.Constants;

namespace OmniReserve.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class ReservationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReservationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

public sealed record CreateReservationRequest(
    [Required] Guid RoomId,
    [Required] DateTime StartDate,
    [Required] DateTime EndDate,
    [Required] decimal TotalPrice   
);

//La API ya resive el token y puede extraer el UserId del token, por lo que no es necesario que el cliente envíe el UserId en la solicitud.
    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
    {
        // 1. EXTRACCIÓN SEGURA (Prevención de IDOR)
        var userIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
        {
            return Unauthorized("Token inválido: No contiene información de usuario.");
        }

        var userId = Guid.Parse(userIdClaim);

        // 2. Orquestar el Comando combinando la Verdad Absoluta (UserId) con los Parámetros (Request)
        var command = new CreateReservationCommand(
            roomId: request.RoomId,
            userId: userId,
            startDate: request.StartDate,
            endDate: request.EndDate,
            totalPrice: request.TotalPrice);

        var reservationId = await _mediator.Send(command);

        return Ok(reservationId);
    }

    // Endpoint para obtener todas las reservas, accesible solo para administradores
    [HttpGet("all")]
    [Authorize(Roles = Roles.Admin)]
       public async Task<IActionResult> GetAllReservations()
    {
        var query = new GetAllReservationsQuery();
        var reservations = await _mediator.Send(query);
        
        return Ok(reservations);
    }

}