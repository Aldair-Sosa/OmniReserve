using MediatR;
using Microsoft.AspNetCore.Mvc;
using OmniReserve.Application.Rooms.Queries.GetRoomById;
using OmniReserve.Application.Rooms.Commands.CreateRoom;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

namespace OmniReserve.Api.Controllers;

[ApiController]
[Route("api/[Controller]")]
//Se agrego de forma global el limitador de peticiones, para que todos los endpoints de la API tengan un limite de 100 peticiones por minuto
[EnableRateLimiting("GlobalLimit")] 
public class RoomController : ControllerBase
{
    private readonly ISender _sender; 
    
    public RoomController (ISender sender)
    {
        _sender = sender; 
    }

    /// <summary>
    /// Registra una nueva habitación en el sistema.
    /// </summary>
    /// <param name="command">Estructura de datos JSON con el Número, Tipo y Precio.</param>
    /// <returns>El identificador único de la habitación recién creada.</returns>
    /// <remarks>
    /// Ejemplo de cuerpo (body):
    /// 
    ///     POST /api/rooms
    ///     {
    ///        "roomNumber": "202",
    ///        "type": 2,
    ///        "pricePerNight": 250.0
    ///     }
    ///     
    /// </remarks>
    [HttpPost]
     [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Create([FromBody] CreateRoomCommand command)
    {
        var productId = await _sender.Send(command);

        return Ok(productId);
    }
    
    /// <summary>
    /// Obtiene la lista completa de habitaciones del hotel.
    /// </summary>
    /// <returns>Una lista de habitaciones disponibles u ocupadas.</returns>

    //El enpoind Aparece en la plantilla Swagger de manera correcta
    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoom(Guid  id)
    {
        var query = new GetRoomByIdQuery {RoomId = id}; 

        var result = await _sender.Send(query); 

        return Ok(result);
    }  
}