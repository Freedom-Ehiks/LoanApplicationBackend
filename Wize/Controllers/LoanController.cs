using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wize.Interface;
using Microsoft.Extensions.Logging;
using Wize.DTOs;

namespace Wize.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class LoanController : ControllerBase
    {
        private readonly ILoanApplicationService _repo;
        private readonly ILogger<LoanController> _logger;

        public LoanController(ILoanApplicationService repo, ILogger<LoanController> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        /// <summary>
        /// Gets all Loans in the database.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(500)]  // Added response type for error
        public async Task<IActionResult> GetAllLoans()
        {
            try
            {
                _logger.LogInformation("Fetching all loans.");
                var result = await _repo.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching all loans.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database.");
            }
        }

        /// <summary>
        /// Get loan details by customer ID.
        /// </summary>
        [HttpGet("{customerId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)] // Added response type for not found
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetLoanByCustomerId(string customerId)
        {
            try
            {
                _logger.LogInformation($"Fetching loan for customer {customerId}");
                var result = await _repo.GetByCustomerIdAsync(customerId);
                if (result == null)
                {
                    return NotFound($"Loan not found for customer ID {customerId}.");
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while fetching the loan by customer ID.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error retrieving data from the database.");
            }
        }

        /// <summary>
        /// Create a new loan application.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(201)]
        [ProducesResponseType(400)] // Added response type for bad request
        [ProducesResponseType(500)]
        public async Task<IActionResult> CreateLoan([FromBody] LoanApplyDto loanDto)
        {
            if (loanDto == null)
            {
                _logger.LogWarning("Loan application request is null.");
                return BadRequest("Invalid loan application.");
            }

            try
            {
                _logger.LogInformation("Creating a new loan application.");
                var createdLoan = await _repo.CreateAsync(loanDto);

                if (createdLoan == null)
                {
                    return BadRequest("Customer does not exist or failed to create loan.");
                }

                return CreatedAtAction(nameof(GetLoanByCustomerId), new { customerId = createdLoan.CustomerId }, createdLoan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the loan.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error creating the loan.");
            }
        }

        /// <summary>
        /// Delete a loan by its ID.
        /// </summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)] // Added response type for not found
        [ProducesResponseType(500)]
        public async Task<IActionResult> DeleteLoan(int id)
        {
            try
            {
                _logger.LogInformation($"Attempting to delete loan with ID {id}.");
                var result = await _repo.DeleteAsync(id);

                if (!result)
                {
                    return NotFound($"Loan with ID {id} not found.");
                }

                return Ok($"Loan with ID {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting the loan.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error deleting the loan.");
            }
        }
    }
}
