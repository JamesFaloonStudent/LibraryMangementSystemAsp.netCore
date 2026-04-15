using jf_assigment_1.Services;
using jf_assigment_1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections;
using Microsoft.AspNetCore.Authorization;
using jf_assigment_1.Security;

namespace IT_ASSET_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanController(ILoanRepository loanRepository) : ControllerBase
{


    [Authorize(Roles = AppRoles.ITAdmin)]
    [HttpPost]
    [Route("all")]
    public async Task<IActionResult> GetAllLoans()
    {
        try
        {
            var loans = await loanRepository.GetAll();
            return Ok(loans);
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return BadRequest(new { message = $"Error retrieving loans: {ex.Message}" });
        }
    }



    [HttpGet]
    [Route("user/{userId}")]
    public async Task<IEnumerable<Loan>> GetUserLoans(int userId)
    {
        try
        {
            return await loanRepository.GetLoggedInUserLoans(userId);

        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            throw new Exception($"Error retrieving loans for user {userId}: {ex.Message}");
        }
    }



    [HttpPost]
    [Route("checkin/{loanId}/user/{userId}")]
    public async Task<IActionResult> Checkin(int loanId, int userId)
    {
        try
        {
            await loanRepository.ReturnDevice(loanId, userId);
            return Ok(new { message = "Checkin successful." });
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return BadRequest(new { message = $"Error during checkin: {ex.Message}" });
        }
    }

    [HttpPost]
    [Route("checkout/{equipmentId}/user/{userId}")]
    public async Task<IActionResult> Checkout(int equipmentId, int userId)
    {
        try
        {
            await loanRepository.CheckoutDevice(equipmentId, userId);
            return Ok(new { message = "Checkout successful." });
        }
        catch (Exception ex)
        {
            // Log the exception (not implemented here)
            return BadRequest(new { message = $"Error during checkout: {ex.Message}" });
        }
    }
}
