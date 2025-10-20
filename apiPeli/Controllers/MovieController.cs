using apiPeli.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace apiPeli.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController : ControllerBase
    {

        private readonly ProductoContext _context;

        public MovieController(ProductoContext context)
        {
            _context = context;
        }


        [HttpGet]
        [Route("ListarTodo")]
        public async Task<ActionResult<IEnumerable<Movie>>> listarMovies() {
            var moviess = await _context.Peliculas_tbl.ToListAsync();
            return Ok(moviess);
        }


        [HttpGet]
        [Route("TraerUno")]
        public async Task<ActionResult> traerUno(int id) {

            var moviess = await _context.Peliculas_tbl.FindAsync(id);
            if (moviess == null)
            {
                return BadRequest("elemento no existe");
            }
            return Ok(moviess);
        }


        [HttpPost]
        [Route("Guardar")]
        public async Task<ActionResult> crear(Movie movi) {

            await _context.Peliculas_tbl.AddAsync(movi);
            await _context.SaveChangesAsync();
            return Ok(movi);
        }


        [HttpDelete]
        [Route("Eliminar")]
        public async Task<ActionResult> eliminar(int id) {
            var productoBorrado = await _context.Peliculas_tbl.FindAsync(id);
            _context.Peliculas_tbl.Remove(productoBorrado);

            await _context.SaveChangesAsync();

            return Ok();
        }


        [HttpPut]
        [Route("editar")]
        public async Task<ActionResult> editar(int id, Movie movi) {
            var productoAUp = await _context.Peliculas_tbl.FindAsync(id);
            if (productoAUp == null)
            {
                return NotFound();
            }

            productoAUp.name = movi.name;
            productoAUp.author = movi.author;
            productoAUp.state = movi.state; 
            productoAUp.datePublication = movi.datePublication; 
            productoAUp.price = movi.price;
            productoAUp.productora = movi.productora;


            await _context.SaveChangesAsync();

            return Ok();


        }

    }
}
