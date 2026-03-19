using DEMO.Model;
using DEMO.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DEMO.Controllers
{
    [Route("api/expenses")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly ExpenseRepository _repository;

        public HomeController(ExpenseRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]        
        public async Task<IActionResult> GetAll()
        {
            var expenses = await _repository.GetAllAsync();
            return Ok(expenses);
        }
        [HttpGet("{id}")]        
        public async Task<IActionResult> GetById(int id)
        {
            var expenses = await _repository.GetByIdAsync(id);

            if (expenses == null)
                return NotFound();

            return Ok(expenses);
        }

        // ✅ CREATE
        [HttpPost("Create")]
        public async Task<IActionResult> Create(Expense expense)
        {
            var id = await _repository.CreateAsync(expense);
            expense.Id = id;
            return CreatedAtAction(nameof(GetById), new { id }, expense);
        }
    }
}
