using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserCrud.DTOs;
using UserCrud.Repository;

namespace UserCrud.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _service;

    public UserController(IUserService service)
    {
        _service = service;
    }

    [HttpGet("GetAllUsers")]
    public async Task<IActionResult> GetAll([FromQuery] UserQueryParams query)
    {
        var result = await _service.GetAllUsers(query);
        return Ok(result);
    }

    [HttpGet("GetUserById/{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetUserById(id);
        return Ok(result);
    }

    [HttpPost("AddUser")]
    public async Task<IActionResult> AddUser(CreateUserDTO dto)
    {
        var result = await _service.CreateUser(dto);
        return Ok(result);
    }

    [HttpPut("UpdateUser/{id}")]
    public async Task<IActionResult> UpdateUser(int id, UpdateUserDTO dto)
    {
        var result = await _service.UpdateUser(id, dto);
        if (!result)
        {
            return BadRequest("Product not Found");
        }
        return NoContent();
    }

    [HttpDelete("DeleteUser/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var result = await _service.DeleteUser(id);
        if (!result)
        {
            return BadRequest("Product Not Found");
        }
        return NoContent();
    }
}
