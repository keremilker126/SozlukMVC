using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SozlukMVC.Data;


namespace SozlukMVC.Controllers.Api
{
    [Route("api/KelimeApi")]
    [ApiController]
    public class KelimeApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public KelimeApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // TÜM KELİMELERİ GETİR
        [HttpGet]
        public async Task<ActionResult<IEnumerable<KelimeDto>>> TumKelimeleriGetir()
        {
            var kelimeler = await _context.Kelimeler
                .Select(k => new KelimeDto
                {
                    Id = k.Id,
                    Metin = k.Metin,
                    Anlam = k.Anlam,
                    Cumle = k.Cumle
                })
                .ToListAsync();

            return Ok(kelimeler);
        }

        // TEK KELİME GETİR
        [HttpGet("{id}")]
        public async Task<ActionResult<KelimeDto>> KelimeGetir(int id)
        {
            var kelime = await _context.Kelimeler.FindAsync(id);
            if (kelime == null) return NotFound();

            return new KelimeDto
            {
                Id = kelime.Id,
                Metin = kelime.Metin,
                Anlam = kelime.Anlam,
                Cumle = kelime.Cumle
            };
        }

        // KELİME EKLE
        [HttpPost]
        public async Task<ActionResult<KelimeDto>> KelimeEkle(KelimeDto dto)
        {
            var kelime = new Kelime
            {
                Metin = dto.Metin,
                Anlam = dto.Anlam,
                Cumle = dto.Cumle
            };

            _context.Kelimeler.Add(kelime);
            await _context.SaveChangesAsync();

            dto.Id = kelime.Id;
            return CreatedAtAction(nameof(KelimeGetir), new { id = kelime.Id }, dto);
        }

        // KELİME GÜNCELLE
        [HttpPut("{id}")]
        public async Task<IActionResult> KelimeGuncelle(int id, KelimeDto dto)
        {
            var kelime = await _context.Kelimeler.FindAsync(id);
            if (kelime == null) return NotFound();

            kelime.Metin = dto.Metin;
            kelime.Anlam = dto.Anlam;
            kelime.Cumle = dto.Cumle;

            _context.Kelimeler.Update(kelime);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // KELİME SİL
        [HttpDelete("{id}")]
        public async Task<IActionResult> KelimeSil(int id)
        {
            var kelime = await _context.Kelimeler.FindAsync(id);
            if (kelime == null) return NotFound();

            _context.Kelimeler.Remove(kelime);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
