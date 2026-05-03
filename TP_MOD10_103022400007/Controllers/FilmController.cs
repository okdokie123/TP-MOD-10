using Microsoft.AspNetCore.Mvc;

namespace TP_MOD10_103022400007.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> _films = new List<Film>
        {
            new Film { Id = 1, Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Id = 2, Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Id = 3, Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        [HttpGet]
        public IEnumerable<Film> GetAll() => _films;

        [HttpGet("{id}")]
        public ActionResult<Film> GetById(int id)
        {
            var film = _films.FirstOrDefault(f => f.Id == id);
            return (film == null) ? NotFound() : film;
        }

        [HttpPost]
        public IActionResult Post([FromBody] Film newFilm)
        {
            _films.Add(newFilm);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var film = _films.FirstOrDefault(f => f.Id == id);
            if (film != null) _films.Remove(film);
            return Ok();
        }
    }
}
