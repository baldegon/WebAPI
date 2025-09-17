using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Custom;
using WebAPI.Models;
using WebAPI.Models.DTOS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly DbpruebaContext _dbPruebacontext;
        public ProductoController(DbpruebaContext dbPruebacontext)
        {
            _dbPruebacontext = dbPruebacontext;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
            var listaProductos = await _dbPruebacontext.Productos.ToListAsync();
            return StatusCode(StatusCodes.Status200OK, new { value =  listaProductos });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducto(int id)
        {
            var producto = await _dbPruebacontext.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(producto);
        }
    }
}
