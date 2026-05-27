using CodeFirst.DTOs;
using CodeFirst.Exceptions;
using CodeFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace CodeFirst.Controllers;

[Route("api/pcs")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly IDbService _dbService;

    public PCsController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPCs()
    {
        var res = await _dbService.GetAllPCsAsync();
        return Ok(res);
    }

    [Route("{id}/components")]
    [HttpGet]
    public async Task<IActionResult> GetPCComponentsById(int id)
    {
        try
        {
            var res = await _dbService.GetPCComponentsAsync(id);
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPC(PCPostDto pc)
    {
        await _dbService.AddPCAsync(pc);
        return Created();   
    }
    
    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpdatePC(int id, PCPutDto pc)
    {
        try
        {
            await _dbService.UpdatePCAsync(id, pc);
            return Ok();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        } 
    }

    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> RemovePC(int id)
    {
        try
        {
            await _dbService.RemovePCByIdAsync(id);
            return NoContent();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}