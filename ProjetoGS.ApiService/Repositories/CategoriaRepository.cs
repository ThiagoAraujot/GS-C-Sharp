using Microsoft.EntityFrameworkCore;
using ProjetoGS.ApiService.Data;
using ProjetoGS.ApiService.Models;
using ProjetoGS.ApiService.Repositories.Interfaces;

namespace ProjetoGS.ApiService.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AppDbContext _context;

    public CategoriaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoriaImpacto>> GetAllAsync()
    {
        return await _context.CategoriasImpacto.ToListAsync();
    }

    public async Task<CategoriaImpacto?> GetByIdAsync(int id)
    {
        return await _context.CategoriasImpacto.FindAsync(id);
    }

    public async Task<CategoriaImpacto> AddAsync(CategoriaImpacto entity)
    {
        _context.CategoriasImpacto.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<CategoriaImpacto?> UpdateAsync(CategoriaImpacto entity)
    {
        var exists = await _context.CategoriasImpacto.AnyAsync(c => c.Id == entity.Id);
        if (!exists)
        {
            return null;
        }

        _context.CategoriasImpacto.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _context.CategoriasImpacto.FindAsync(id);
        if (entity is null)
        {
            return false;
        }

        _context.CategoriasImpacto.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsInUseAsync(int categoriaId)
    {
        return await _context.Tecnologias.AnyAsync(t => t.CategoriaImpactoId == categoriaId);
    }
}
