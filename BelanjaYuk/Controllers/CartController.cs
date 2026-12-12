using BelanjaYuk.DTOs.Cart;
using BelanjaYuk.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/cart")]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    private string UserId =>
        User.FindFirstValue("idUser")
        ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        return Ok(
            await _service.GetCartAsync(UserId));
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(
        AddToCartDto dto)
    {
        try
        {
            return Ok(
                await _service.AddToCartAsync(
                    UserId,
                    dto));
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

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCart(
        string id,
        UpdateCartDto dto)
    {
        try
        {
            return Ok(
                await _service.UpdateCartAsync(
                    UserId,
                    id,
                    dto));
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveCart(
        string id)
    {
        try
        {
            await _service.RemoveFromCartAsync(
                UserId,
                id);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }
}