using CodeFirst.Data;
using CodeFirst.DTOs;
using CodeFirst.Entities;
using CodeFirst.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace CodeFirst.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PCGetDto>> GetAllPCsAsync()
    {
        return await _dbContext.PCs
            .Select(p => new PCGetDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            }).ToListAsync();
    }

    public async Task<IEnumerable<ComponentWithQuantityDto>> GetPCComponentsAsync(int id)
    {
        var pcExists = await _dbContext.PCs.AnyAsync(e => e.Id == id);
        
        if (!pcExists)
        {
            throw new NotFoundException();
        }

        return await _dbContext.PCComponents
            .Where(pcc => pcc.PCId == id)
            .Select(pcc => new ComponentWithQuantityDto
            {
                Code = pcc.ComponentCode,
                Name = pcc.Component.Name,
                Description = pcc.Component.Description,
                Amount = pcc.Amount
            }).ToListAsync();
    }

    public async Task<PCGetDto> AddPCAsync(PCPostDto pcDto)
    {
        var pc = new PC()
        {
            Name = pcDto.Name,
            Weight = pcDto.Weight,
            Warranty = pcDto.Warranty,
            CreatedAt = pcDto.CreatedAt,
            Stock = pcDto.Stock
        };
        
        await _dbContext.PCs.AddAsync(pc);
        await _dbContext.SaveChangesAsync();

        return new PCGetDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePCAsync(int id, PCPutDto pcDto)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException();
        }
        
        pc.Name = pcDto.Name;
        pc.Weight = pcDto.Weight;
        pc.Warranty = pcDto.Warranty;
        pc.CreatedAt = pcDto.CreatedAt;
        pc.Stock = pcDto.Stock;
        
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePCByIdAsync(int id)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException();
        }
        
        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();

        return;
        
        var pcWithId = new PC() { Id = id };
        _dbContext.PCs.Attach(pcWithId);
        _dbContext.PCs.Remove(pcWithId);
        var affectedRows = await _dbContext.SaveChangesAsync();
        if (affectedRows == 0)
        {
            throw new NotFoundException();
        }
        
        var affectedRows2 = await _dbContext.PCs.Where(e => e.Id == id).ExecuteDeleteAsync();
        if (affectedRows2 == 0)
        {
            throw new NotFoundException();
        }
    }
}