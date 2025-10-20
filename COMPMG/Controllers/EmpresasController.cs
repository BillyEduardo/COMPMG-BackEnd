using BussinesLayer.IServices;
using BussinesLayer.Services;
using DataBase.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Threading.Tasks;

namespace COMPMG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmpresasController : ControllerBase
    {

        private readonly IEmpresasService empresasService;
        private readonly IDGIIScrapperService dgiiScrapper;

        public EmpresasController(IEmpresasService empresas, IDGIIScrapperService Scrapper)
        {
            empresasService = empresas;
            dgiiScrapper = Scrapper;
        }

        [HttpGet("ObtenerEmpresa")]
        public async Task<IActionResult> GetEmpresas()
        {
            var empresas = await empresasService.ObtenerEmpresasAsync();
            return Ok(empresas);
        }

        [HttpPost("CrearEmpresa")]
        public async Task<IActionResult> CrearEmpresa([FromBody] Empresas empresa)
        {
            try
            {
                var nuevaEmpresa = await empresasService.CrearEmpresaAsync(empresa);
                return Ok(nuevaEmpresa);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrió un error al crear la empresa.", detalle = ex.Message });
            }
        }

        [HttpPut("ActualizarEmpresa")]
        public async Task<IActionResult> ActualizarEmpresa([FromBody] Empresas empresa)
        {
            if (empresa == null)
                return BadRequest(new { mensaje = "La empresa no puede ser nula." });

            try
            {
                var resultado = await empresasService.ActualizarEmpresaAsync(empresa);

                if (!resultado)
                {
                    return NotFound(new { mensaje = $"No se encontró la empresa con Id = {empresa.Id}" });
                }
                return Ok(new { mensaje = "Empresa actualizada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrió un error al actualizar la empresa.", detalle = ex.Message });
            }
        }

        [HttpDelete("EliminarEmpresa/{id}")]
        public async Task<IActionResult> EliminarEmpresa(int id)
        {
            try
            {
                var resultado = await empresasService.EliminarEmpresaAsync(id);

                if (!resultado)
                {
                    return NotFound(new { mensaje = $"No se encontró la empresa con Id = {id}" });
                }
                return Ok(new { mensaje = "Empresa eliminada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Ocurrió un error al eliminar la empresa.", detalle = ex.Message });
            }
        }

        [HttpGet("dgii/{rnc}")]
        public async Task<IActionResult> ConsultarPorRnc(string rnc)
        {
            var empresa = await dgiiScrapper.ConsultarPorRncAsync(rnc);
            if (empresa == null)
                return NotFound(new { mensaje = "RNC no encontrado o DGII no disponible" });

            return Ok(empresa);
        }
    }
}
