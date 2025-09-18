using FINTECH.Data;
using FINTECH.Model;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly FintechDbContext _context;

    public UsersController(FintechDbContext context)
    {
        _context = context;
    }

    // GET: api/users
    [HttpGet]
    [Authorize(Roles = "Admin,Contributor,Reader")]
    public IActionResult GetUsers()
    {
        return Ok(_context.Users.ToList());
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Contributor,Reader")]
    public IActionResult GetUser(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();
        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    [Authorize(Roles = "Admin,Contributor")]
    public IActionResult CreateUser(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult DeleteUser(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null) return NotFound();

        _context.Users.Remove(user);
        _context.SaveChanges();
        return NoContent();
    }
}

