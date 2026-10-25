using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Implementation;

    public class RepuestoRepository : IRepuestoRepository
{
    private readonly AppDbContext _context;

    public RepuestoRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Repuesto>> GetAllAsync(
        bool soloStockBajo = false)
    {
        IQueryable<Repuesto> query =
            _context.Repuesto
                .AsNoTracking()
                .Include(r => r.RepuestoProveedores);

        if (soloStockBajo)
        {
            query = query.Where(r =>
                r.Activo &&
                r.StockActual < r.StockMinimo);
        }

        return query
            .OrderBy(r => r.Nombre)
            .ToListAsync();
    }

    public Task<Repuesto?> GetByIdAsync(int id)
    {
        return _context.Repuesto
            .AsNoTracking()
            .Include(r => r.RepuestoProveedores)
                .ThenInclude(rp => rp.Proveedor)
            .FirstOrDefaultAsync(r => r.IdRepuesto == id);
    }

    public Task<Repuesto?> GetForUpdateAsync(int id)
    {
        return _context.Repuesto
            .Include(r => r.RepuestoProveedores)
            .FirstOrDefaultAsync(r => r.IdRepuesto == id);
    }

    public Task<bool> ExisteCodigoAsync(
        string codigo, int? excluirId = null)
    {
        string normalizado =
            codigo.Trim().ToUpperInvariant();

        return _context.Repuesto.AnyAsync(r =>
            r.Codigo.ToUpper() == normalizado &&
            (!excluirId.HasValue ||
             r.IdRepuesto != excluirId.Value));
    }

    public Task<List<int>> GetProveedoresActivosAsync(
        IEnumerable<int> ids)
    {
        var idsSolicitados = ids.Distinct().ToArray();

        return _context.Proveedor
            .Where(p =>
                idsSolicitados.Contains(p.IdProveedor) &&
                p.Activo)
            .Select(p => p.IdProveedor)
            .ToListAsync();
    }

    public async Task AddAsync(Repuesto repuesto)
    {
        var ultimoId = await _context.Repuesto
            .MaxAsync(r => (int?)r.IdRepuesto) ?? 0;

        repuesto.IdRepuesto = ultimoId + 1;

        _context.Repuesto.Add(repuesto);
        await _context.SaveChangesAsync();
    }

    public void RemoveLinks(
        IEnumerable<RepuestoProveedor> links)
    {
        _context.RepuestoProveedor.RemoveRange(links);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    }
