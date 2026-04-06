using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly Dictionary<int, User> UsersStore = new();
    private static int _nextId = 1;

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll()
    {
        return Ok(UsersStore.Values);
    }

    [HttpGet("{id}")]
    public ActionResult<User> GetById(int id)
    {
        if (id <= 0)
            return BadRequest(new { error = "Id must be a positive integer." });

        if (!UsersStore.TryGetValue(id, out var user))
            return NotFound(new { error = $"User with Id {id} was not found." });

        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> Create(User user)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        user.Id = _nextId++;
        UsersStore[user.Id] = user;
        return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updated)
    {
        if (id <= 0)
            return BadRequest(new { error = "Id must be a positive integer." });

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (!UsersStore.TryGetValue(id, out var user))
            return NotFound(new { error = $"User with Id {id} was not found." });

        user.Name = updated.Name;
        user.Email = updated.Email;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(new { error = "Id must be a positive integer." });

        if (!UsersStore.Remove(id))
            return NotFound(new { error = $"User with Id {id} was not found." });

        return NoContent();
    }
}
