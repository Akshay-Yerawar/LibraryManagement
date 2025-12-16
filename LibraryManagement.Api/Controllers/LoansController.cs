using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly LoanService _service;

        public LoansController(LoanService service)
        {
            _service = service;
        }

        [HttpPost("issue")]
        public async Task<IActionResult> Issue(CreateLoanDto dto)
        {
            await _service.IssueBookAsync(dto);
            return Ok("Book issued");
        }

        [HttpPost("{loanId}/return")]
        public async Task<IActionResult> Return(int loanId)
        {
            await _service.ReturnBookAsync(loanId);
            return Ok("Book returned");
        }
    }

}
