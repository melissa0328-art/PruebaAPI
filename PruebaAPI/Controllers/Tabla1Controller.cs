using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Linq;
using PruebaAPI.Data;
using PruebaAPI.Models;
using System.Text.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PruebaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Tabla1Controller : ControllerBase
    {
        private readonly AppDbContext _db;

        public Tabla1Controller(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/<Tabla1Controller>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tabla1>>> Get()
        {
            var data = await _db.Tabla1.ToListAsync();
            return Ok(data);
        }

        // GET api/<Tabla1Controller>/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Tabla1>> Get(int id)
        {
            var registro = await _db.Tabla1.FindAsync(id);
            if (registro == null) return NotFound();
            return Ok(registro);
        }

        // POST api/<Tabla1Controller>
        [HttpPost]
        public async Task<ActionResult<Tabla1>> Post([FromBody] Tabla1 model)
        {
            _db.Tabla1.Add(model);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }

        // PUT api/<Tabla1Controller>/5
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Tabla1 model)
        {
            if (id != model.Id) return BadRequest();
            var exists = await _db.Tabla1.AnyAsync(x => x.Id == id);
            if (!exists) return NotFound();
            _db.Entry(model).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/<Tabla1Controller>/5
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var registro = await _db.Tabla1.FindAsync(id);
            if (registro == null) return NotFound();
            _db.Tabla1.Remove(registro);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true, message = "Registro eliminado correctamente.", data = registro });
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult> PatchTabla1(int id, [FromBody] Dictionary<string, object> Actualiza)
        {
            var registro = await _db.Tabla1.FindAsync(id);
            if (registro == null) return NotFound();

            foreach (var campo in Actualiza)
            {
                switch (campo.Key.ToLower())
                {
                    case "nombre":
                        registro.Nombre = campo.Value?.ToString();
                        break;
                    case "apellido":
                        registro.Apellido = campo.Value?.ToString();
                        break;
                    case "cantidad":
                            registro.Cantidad = ConvierteEntero(campo.Value);
                        break;
                    case "descripcion":
                        registro.Descripcion = ConvierteEntero(campo.Value).ToString();
                        break;
                }
            }

            await _db.SaveChangesAsync();
            return Ok(new { ok = true, message = "Registro actualizado correctamente.", data = registro });
        }

        private int ConvierteEntero(object valor)
        {
            if (valor == null)
                return 0;
            if (valor is JsonElement elementojson)
            {
                return elementojson.GetInt32();
            }
            if (valor is string cadenaValor)
            {
                return int.Parse(cadenaValor);
            }
            return Convert.ToInt32(valor);
        }
    }
}




