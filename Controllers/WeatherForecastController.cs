using ApiTenis.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApiTenis.Controllers
{
    [EnableCors("AllowAll")]
    [ApiController]
    [Route("api/[controller]")]
    public class TenisController : ControllerBase
    {
        [HttpGet("GetModelos")]
        public IActionResult GetModelos()
        {
            try
            {
                var modelos = Modelo.GetModels();
                return Ok(modelos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetPortadas")]
        public IActionResult GetPortadas()
        {
            try
            {
                var covers = ImagenModelo.GetImagesCover();
                return Ok(covers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetImagenesModeloColor")]
        public IActionResult GetImagenesModeloColor(string id_modelo, string id_color)
        {
            try
            {
                Guid idModeloGuid = Guid.Parse(id_modelo);
                Guid idColorGuid = Guid.Parse(id_color);
                var images = ImagenModelo.GetImagesModelColor(idModeloGuid, idColorGuid);
                return Ok(images);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetTallaModeloColor")]
        public IActionResult GetTallaModeloColor(string id_modelo, string id_color)
        {
            try
            {
                Guid idModeloGuid = Guid.Parse(id_modelo);
                Guid idColorGuid = Guid.Parse(id_color);
                var tallas = Tallas.GetSizeModelColor(idModeloGuid, idColorGuid);
                return Ok(tallas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("GetTallas")]
        public IActionResult GetTallas()
        {
            try
            {
                var tallas = Tallas.getSize();
                return Ok(tallas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }  
       
}
