using Microsoft.AspNetCore.Mvc;
using ProjetoEscola.Libary.Domain;
using ProjetoEscola.Libary.Services.Interfaces;

namespace ProjetoEscola.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfessoresController : ControllerBase //Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        private readonly IProfessorService _professorService;

        public ProfessoresController(IProfessorService professorService)
        {
            _professorService = professorService;
        }

        // GET: api/professores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Professor>>> GetAll()
        {
            var professores = await _professorService.ListarProfessoresAsync();
            return Ok(professores);
        }

        // GET: api/professores/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Professor>> GetById(int id)
        {
            var professor = await _professorService.ObterProfessorPorIdAsync(id);

            if (professor == null)
                return NotFound();

            return Ok(professor);
        }

        // POST: api/professores
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Professor professor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _professorService.AdicionarProfessorAsync(professor);

            return CreatedAtAction(nameof(GetById), new { id = professor.Id }, professor);
        }

        // PUT: api/professores/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, [FromBody] Professor professor)
        {
            if (id != professor.Id)
                return BadRequest("ID do professor não confere.");

            await _professorService.AtualizarProfessorAsync(professor);
            return NoContent();
        }

        // DELETE: api/professores/5
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _professorService.RemoverProfessorAsync(id);
            return NoContent();
        }
    }
}
