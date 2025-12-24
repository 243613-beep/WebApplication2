using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class studentcontroller : ControllerBase
    {
        private readonly apidbcontext _context;

        public studentcontroller(apidbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<studentmodel>>> Getstudentmodel()
        {
            return await _context.studentmodel.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<studentmodel>> Getstudentmodel(int id)
        {
            var studentmodel = await _context.studentmodel.FindAsync(id);
            if (studentmodel == null)
                return NotFound();
            return studentmodel;
        }

        [HttpPost]
        public async Task<ActionResult<studentmodel>> Poststudentmodel(studentmodel studentmodel)
        {
            _context.studentmodel.Add(studentmodel);
            await _context.SaveChangesAsync();
            return CreatedAtAction("Getstudentmodel", new { id = studentmodel.Id }, studentmodel);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Putstudentmodel(int id, studentmodel studentmodel)
        {
            if (id != studentmodel.Id)
                return BadRequest();

            _context.Entry(studentmodel).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletestudentmodel(int id)
        {
            var studentmodel = await _context.studentmodel.FindAsync(id);
            if (studentmodel == null)
                return NotFound();

            _context.studentmodel.Remove(studentmodel);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}

