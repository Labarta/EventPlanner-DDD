using System;
using System.Threading.Tasks;
using EventPlanner.Application.Eventos.GetEventById;
using EventPlanner.Application.Eventos.RegisterAttendee;
using EventPlanner.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventPlanner.Api.Controllers;

[ApiController]
[Route("api/eventos")]
public sealed class EventosController : ControllerBase
{
    private readonly ISender _sender;

    public EventosController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("{eventoId:guid}/registrar")]
    public async Task<IActionResult> RegistrarAsistente(Guid eventoId, [FromBody] Guid usuarioId)
    {
        try
        {
            var command = new RegisterAttendeeCommand(
                EventoId.Create(eventoId),
                UsuarioId.Create(usuarioId));

            await _sender.Send(command);

            return Ok("Registro exitoso");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{eventoId:guid}")]
    public async Task<IActionResult> GetPorId(Guid eventoId)
    {
        try
        {
            var query = new GetEventByIdQuery(EventoId.Create(eventoId));
            var resultado = await _sender.Send(query);

            return Ok(resultado);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
