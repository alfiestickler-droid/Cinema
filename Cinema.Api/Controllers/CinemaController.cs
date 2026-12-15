using Cinema;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CinemaController : ControllerBase
{
    private readonly FullCinema _cinema;

    // ASP.NET Core Dependency Injection passes your registered FullCinema instance here
    public CinemaController(FullCinema cinema)
    {
        _cinema = cinema;
    }

    //GET: api/cinema/movies
    [HttpGet("movies")]
    public ActionResult<List<Movie>> GetMovies()
    {
        return Ok(_cinema.Movies);
    }

    //GET: api/cinema/screenings
    [HttpGet("screenings")]
    public ActionResult<List<Screening>> GetScreenings()
    {
        return Ok(_cinema.Screenings);
    }

    //GET: api/cinema/bookings
    [HttpGet("bookings")]
    public ActionResult<List<Booking>> GetBookings()
    {
        return Ok(_cinema.Bookings);
    }

    //POST: api/cinema/bookings
    public IActionResult CreateBooking([FromBody] CreateBookingRequest request)
    {
        Screening? screening = _cinema.Screenings.FirstOrDefault(s => s.ID == request.ScreeningId);
        if (screening == null)
        {
            return NotFound(new { error = "Screening not found." });
        }

        string result = _cinema.CreateBooking(
            screening,
            request.CustomerName,
            request.GroupSize,
            request.Row,
            request.StartSeat);

        if (result.StartsWith("You have booked"))
        {
            return Ok(new { message = result });
        }

        return BadRequest(new { error = result });
    }

    //Delete: api/cinema/bookings {id}
    [HttpDelete("bookings/{id:guid}")]
    public IActionResult CancelBooking(Guid id)
    {
        Booking? booking = _cinema.Bookings.FirstOrDefault(b => b.ID == id);
        if(booking == null)
        {
            return NotFound(new { error = "Booking not found." });
        }

        string result = booking.ScreeningDetails.CancelBooking(booking);
        return Ok(new { message = result });
    }
}

public record CreateBookingRequest(
    Guid ScreeningId,
    string CustomerName,
    int GroupSize,
    char Row,
    int StartSeat);
