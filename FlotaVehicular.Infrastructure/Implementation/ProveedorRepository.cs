using FlotaVehicular.Infrastructure.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace FlotaVehicular.Infrastructure.Implementation;

    public class ProveedorRepository : IProveedorRepository
    {
        private readonly AppDbContext _context;

        public ProveedorRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<Proveedor>> GetAllAsync()
        {
            return _context.Proveedor
                .AsNoTracking()
                .OrderBy(p => p.IdProveedor)
                .ToListAsync();
        }

        public Task<Proveedor?> GetByIdAsync(int id)
        {
            return _context.Proveedor
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.IdProveedor == id);
        }

        public async Task AddAsync(Proveedor proveedor)
        {
            var ultimoId = await _context.Proveedor
                .MaxAsync(p => (int?)p.IdProveedor) ?? 0;

            proveedor.IdProveedor = ultimoId + 1;

            _context.Proveedor.Add(proveedor);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Proveedor proveedor)
        {
            _context.Proveedor.Update(proveedor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _context.Proveedor
                .Where(p => p.IdProveedor == id)
                .ExecuteDeleteAsync();
        }

        public Task<bool> TieneRepuestosAsync(int id)
        {
            return _context.RepuestoProveedor
                .AnyAsync(rp => rp.IdProveedor == id);
        }
    }