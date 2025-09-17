using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPI.Custom;
using WebAPI.Models;
using WebAPI.Models.DTOS;
using Microsoft.AspNetCore.Authorization;
using SuperChinozShared.Models;


namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly DbpruebaContext _dbPruebacontext;
        private readonly Utilidades _utilidades;
        public AccesoController(DbpruebaContext dbPruebacontext, Utilidades utilidades)
        {
            _dbPruebacontext = dbPruebacontext;
            _utilidades = utilidades;
        }

        [HttpPost]
        [Route("Registrarse")]
        public async Task<IActionResult> Registrarse(UsuarioDTO objeto)
        {
            var modeloUsuario = new Usuario
            {
                Nombre = objeto.Nombre,
                Correo = objeto.Correo,
                Clave = _utilidades.encriptarSHA256(objeto.Clave!)

            };

            await _dbPruebacontext.Usuarios.AddAsync(modeloUsuario);
            await _dbPruebacontext.SaveChangesAsync();

            if(modeloUsuario.IdUsuario != 0) return StatusCode(StatusCodes.Status200OK, new {isSuccess = true});
            else return StatusCode(StatusCodes.Status400BadRequest, new { isSuccess = false });
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginDTO objeto) 
        {
            var usuarioEncontrado = await _dbPruebacontext.Usuarios
                                    .Where(u =>
                                    u.Correo == objeto.Correo &&
                                    u.Clave == _utilidades.encriptarSHA256(objeto.Clave!))
                                    .FirstOrDefaultAsync();
            if (usuarioEncontrado == null) return StatusCode(StatusCodes.Status200OK, new { isSuccess = false, token = "" });
            else return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _utilidades.generarJWT(usuarioEncontrado) });
        }
    }
}
