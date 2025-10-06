using Microsoft.AspNetCore.Mvc;
using GICCinemas.Service.Commands.Movies.CreateMovie;
using MediatR;

namespace GICCinemas.Application.Controllers
{
   [ApiController]
[Route("api/[controller]")]
public class MovieController : ControllerBase
{
    private readonly IMediator _mediator;

    public MovieController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMovie([FromBody] CreateMovieCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}

}
