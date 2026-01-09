//using Microsoft.AspNetCore.Mvc;

//namespace Precub_Alexandra_Oana_Lab4.Controllers
//{
//    public class PredictionApiController : Controller
//    {
//        public IActionResult Index()
//        {
//            return View();
//        }
//    }
//}
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Precub_Alexandra_Oana_Lab4.Data;
using Precub_Alexandra_Oana_Lab4.Models.History;

namespace Precub_Alexandra_Oana_Lab4.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionApiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PredictionApiController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/PredictionApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PredictionHistory>>> GetAll()
        {
            var histories = await _context.PredictionHistories
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(histories);
        }

        // DELETE: api/PredictionApi/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var history = await _context.PredictionHistories.FindAsync(id);
            if (history == null)
                return NotFound();

            _context.PredictionHistories.Remove(history);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}