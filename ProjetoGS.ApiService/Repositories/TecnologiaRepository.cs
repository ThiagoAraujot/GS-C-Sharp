using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories.Interfaces;

namespace ProjetoGS.ApiService.Repositories;

public class TecnologiaRepository : ITecnologiaRepository
{
    private readonly AppDbContext _context;

    public TecnologiaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Tecnologia>> GetAllAsync()
    {
        return await _context.Tecnologias.ToListAsync();
    }

    public async Task<Tecnologia?> GetByIdAsync(int id)
    {
        return await _context.Tecnologias.FindAsync(id);
    }

    public async Task<Tecnologia> AddAsync(Tecnologia entity)
    {
        _context.Tecnologias.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<Tecnologia?> UpdateAsync(Tecnologia entity)
    {
        var exists = await _context.Tecnologias.AnyAsync(t => t.Id == entity.Id);
        if (!exists)
        {
            return null;
        }

        _context.Tecnologias.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.Tecnologias.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _context.Tecnologias.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<Tecnologia>> GetAllWithRelationsAsync()
    {
        return await _context.Tecnologias
            .Include(t => t.CategoriaImpacto)
            .Include(t => t.CriadoPorUsuario)
            .ToListAsync();
    }
}
