using Microsoft.AspNetCore.Mvc;

namespace MiBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // Clase User DENTRO del controlador o en archivo separado
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    private static List<User> _users = new List<User>
    {
        new User { Id = 1, Name = "Ana García", Email = "ana@email.com" },
        new User { Id = 2, Name = "Carlos López", Email = "carlos@email.com" },
        new User { Id = 3, Name = "María Rodríguez", Email = "maria@email.com" }
    };

    [HttpGet]
    public IActionResult GetUsers()
    {
        return Ok(_users);
    }

    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null) 
            return NotFound();
        return Ok(user);
    }
}