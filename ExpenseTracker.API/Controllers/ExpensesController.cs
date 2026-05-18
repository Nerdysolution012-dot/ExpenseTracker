using ExpenseTracker.API.Data;
using ExpenseTracker.API.DTO;
using ExpenseTracker.API.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpensesController : ControllerBase
    {
        private readonly ApplicationDbContext applicationDbContext;

        public ExpensesController(ApplicationDbContext _applicationDbContext)
        {
            applicationDbContext = _applicationDbContext;
        }

        [HttpGet]
        [ProducesResponseType(typeof(APIResponse<List<ExpenseDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse<List<ExpenseDto>>>> GetAllExpenses()
        {
            var expenses = await applicationDbContext.Expenses.ToListAsync();
            var responseData = expenses.Select(t => new ExpenseDto
            {
                Id = t.Id,
                Title = t.Title,
                Amount = t.Amount,
                Category = t.Category,
                CreatedDate = DateTime.Now.AddMonths(-1),
                Description = t.Description,
                ExpenseDate = DateTime.Now.AddMonths(-1),
                IsRecurring = t.IsRecurring,
                PaymentMethod = t.PaymentMethod,
                UpdatedDate = DateTime.Now


            }).ToList();
            var response = APIResponse<List<ExpenseDto>>.Ok(responseData, "Expenses retrieved successfully");
            return Ok(response);
        }


        [HttpGet("{id:Guid}")]
        [ProducesResponseType(typeof(APIResponse<ExpenseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(APIResponse<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<APIResponse<ExpenseDto>>> GetExpenseById(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(APIResponse<ExpenseDto>.BadRequest("Invalid expense ID"));
            }

            var expense = await applicationDbContext.Expenses.FirstOrDefaultAsync(e => e.Id == id);

            if (expense == null)
            {
                var response = APIResponse<ExpenseDto>.NotFound("Expense not found");
                return NotFound(response);
            }

            var expenseDto = new ExpenseDto
            {
                Id = expense.Id,
                Title = expense.Title,
                Amount = expense.Amount,
                Category = expense.Category,
                CreatedDate = DateTime.Now.AddMonths(-1),
                Description = expense.Description,
                ExpenseDate = DateTime.Now.AddMonths(-1),
                IsRecurring = expense.IsRecurring,
                PaymentMethod = expense.PaymentMethod,
                UpdatedDate = DateTime.Now
            };

            return Ok(APIResponse<ExpenseDto>.Ok(expenseDto, "Expense retrieved successfully"));

        }


        [HttpPost]
        [ProducesResponseType(typeof(APIResponse<ExpenseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(APIResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(APIResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<APIResponse<ExpenseCreateDto>>> CreateExpense([FromBody] ExpenseCreateDto expenseCreateDto)
        {
            if (expenseCreateDto == null)
            {
                return BadRequest(APIResponse<ExpenseCreateDto>.BadRequest("Expense data is required"));
            }

            var expense = new Expense
            {

                Title = expenseCreateDto.Title,
                Amount = expenseCreateDto.Amount,
                Category = expenseCreateDto.Category,
                Description = expenseCreateDto.Description,
                ExpenseDate = DateTime.Now,
                IsRecurring = expenseCreateDto.IsRecurring,
                PaymentMethod = expenseCreateDto.PaymentMethod,
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };
            await applicationDbContext.Expenses.AddAsync(expense);
            await applicationDbContext.SaveChangesAsync();

            var expenseResponse = new ExpenseDto
            {
                Id = expense.Id,
                Title = expense.Title,
                Amount = expense.Amount,
                Category = expense.Category,
                CreatedDate = DateTime.Now.AddMonths(-1),
                Description = expense.Description,
                ExpenseDate = DateTime.Now.AddMonths(-1),
                IsRecurring = expense.IsRecurring,
                PaymentMethod = expense.PaymentMethod,
                UpdatedDate = DateTime.Now
            };

            return CreatedAtAction(nameof(GetExpenseById), new { id = expenseResponse.Id }, APIResponse<ExpenseCreateDto>.CreateAt(expenseCreateDto, "Expense created successfully"));
        }
    }
}
