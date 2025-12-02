using Microsoft.AspNetCore.Mvc;
using api_poc.Models;
using api_poc.Repositories;

namespace api_poc.Controllers
{
    [ApiController]
    [Route("/api/palette")]
    public class PaletteController : ControllerBase
    {
        private readonly PaletteRepository _repository;

        public PaletteController(PaletteRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var palettes = _repository.GetAllPalettes();
            return Ok(palettes);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var palette = _repository.GetPaletteById(id);
            return palette != null ? Ok(palette) : NotFound();
        }

        [HttpPost]
        public IActionResult Create([FromBody] Palette palette)
        {
            try
            {
                _repository.AddPalette(palette);
                return CreatedAtAction(nameof(GetById), new { id = palette.Id }, palette);
            }
            catch (Exception ex)
            {
                // Handle specific error cases
                if (ex.Message.Contains("already exists"))
                {
                    return Conflict(new { message = "palette already exists" });
                }
                return StatusCode(500, new { message = "Internal server error" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Palette palette)
        {
            if (palette == null || palette.Id != id)
                return BadRequest("Invalid palette data or ID mismatch.");

            var existingpalette = _repository.GetPaletteById(id);
            if (existingpalette == null)
                return NotFound();

            _repository.UpdatePalette(palette);
            var updatedPaletteFromDb = _repository.GetPaletteById(id);
            
            return Ok(updatedPaletteFromDb);
        }
    }
}