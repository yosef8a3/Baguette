using Baguette.Application.Commands.Login;
using Baguette.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace Baguette.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : BaguetteControllerBase
{
    private readonly JwtService _jwtService;

    public AuthController(JwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Login request)
    {
        if (request.Username == "admin" && request.Password == "1234")
        {
            var token = _jwtService.GenerateToken("1", "Admin");
            return Ok(new { token });

        }

        if (request.Username == "customer" && request.Password == "1234")
        {
            var token = _jwtService.GenerateToken("2", "Customer");
            return Ok(new { token });

        }

        return Unauthorized("Invalid credentials");
    }
}
