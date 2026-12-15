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

    //POST: api/cinema/movies
    [HttpPost("movies")]
    public IActionResult AddMovie([FromBody] CreateMovieRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Title) ||
           string.IsNullOrWhiteSpace(request.Genre) ||
           string.IsNullOrWhiteSpace(request.AgeRating) ||
           request.DurationMins <= 0)
        {
            return BadRequest(new { error = "Title, genre, age rating, and positive Duration required." });
        }

        string result = _cinema.AddMovie(request.Title, request.Genre, request.DurationMins, request.AgeRating);
        return Ok(new { message =  result });
    }

    //Delete: api/cinema/movies
    [HttpDelete("movies/{id:guid}")]
    public IActionResult RemoveMovie(Guid id)
    {
        Movie? movie = _cinema.Movies.FirstOrDefault(m => m.ID == id);
        if(movie == null)
        {
            return NotFound(new { error = "Movie not found"});
        }

        string result = _cinema.RemoveMovie(movie);
        return Ok(new { message = result });
    }

    //GET: api/cinema/screens
    [HttpGet("screens")]
    public ActionResult<List<CinemaScreen>> GetScreens()
    {
        return Ok(_cinema.Screens);
    }

    //POST: api/cinema/screens
    [HttpPost("screens")]
    public IActionResult AddScreen([FromBody] CreateScreenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Rows <=0 || request.Cols <= 0)
        {
            return BadRequest(new { error = "Screen name, positive rows, and positive columns required." });
        }

        string result = _cinema.AddScreen(request.Name, request.Rows, request.Cols);
        return Ok(new { message = result });
    }

    //DELETE: api/cinema/screens/{id}
    [HttpDelete("screens/{id:guid}")]
    public IActionResult RemoveScreen(Guid id)
    {
        CinemaScreen? screen = _cinema.Screens.FirstOrDefault(s => s.ID == id);
        if (screen == null)
        {
            return NotFound(new { error = "screen not found" });
        }

        string result = _cinema.RemoveScreen(screen);
        return Ok(new { message = result });
    }

    //GET: api/cinema/screenings
    [HttpGet("screenings")]
    public ActionResult<List<Screening>> GetScreenings()
    {
        return Ok(_cinema.Screenings);
    }

    //POST api/cinema/screenings
    [HttpPost("screenings")]
    public IActionResult AddScreening([FromBody] CreateScreeningRequest request)
    {
        Movie? movie = _cinema.Movies.FirstOrDefault(m => m.ID == request.MovieId);
        CinemaScreen? screen = _cinema.Screens.FirstOrDefault(s => s.ID == request.ScreenId);

        if(movie == null || screen == null)
        {
            return NotFound(new { error = "movie or screen not found" });
        }

        string result = _cinema.AddScreening(movie, screen, request.time);
        return Ok(new { message = result });
    }

    //DELETE api/cinema/screenings/{id}
    [HttpDelete("screenings/{id:guid}")]
    public IActionResult RemoveScreening(Guid id)
    {
        Screening? screening = _cinema.Screenings.FirstOrDefault(s => s.ID == id);
        if(screening == null)
        {
            return NotFound(new { error = "screening not found" });
        }

        string result = _cinema.RemoveScreening(screening);
        return Ok(new { message = result });
    }

    //GET: api/cinema/bookings
    [HttpGet("bookings")]
    public ActionResult<List<Booking>> GetBookings()
    {
        return Ok(_cinema.Bookings);
    }

    //POST: api/cinema/bookings
    [HttpPost("bookings")]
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

    //GET: api/cinema/revenue
    [HttpGet("revenue")]
    public IActionResult GetRevenue()
    {
        return Ok(new
        {
            cinemaName = _cinema.Name,
            totalRevenue = _cinema.Screenings.Sum(s => s.TotalRevenue),
            report = _cinema.GetRevenueReport()
        });
    }
}


//request DTOs
public record CreateMovieRequest(
    string Title,
    string Genre,
    int DurationMins,
    string AgeRating);

public record CreateScreenRequest(
    string Name,
    int Rows,
    int Cols);

public record CreateScreeningRequest(
    Guid MovieId,
    Guid ScreenId,
    TimeOnly time);

public record CreateBookingRequest(
    Guid ScreeningId,
    string CustomerName,
    int GroupSize,
    char Row,
    int StartSeat);
