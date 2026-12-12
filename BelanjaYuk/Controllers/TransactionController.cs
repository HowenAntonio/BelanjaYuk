using BelanjaYuk.DTOs.Transaction;
using BelanjaYuk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsController(
        ITransactionService service)
    {
        _service = service;
    }

    private string UserId =>
        User.FindFirstValue("idUser")
        ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<IActionResult> GetTransactions()
    {
        try
        {
            var result =
                await _service.GetTransactionsAsync(UserId);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        CheckoutDto dto)
    {
        try
        {
            var result =
                await _service.CheckoutAsync(
                    UserId,
                    dto);

            return StatusCode(
                StatusCodes.Status201Created,
                result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}