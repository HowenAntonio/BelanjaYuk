using BelanjaYuk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetPayments()
    {
        return Ok(
            await _service.GetPaymentsAsync());
    }
}