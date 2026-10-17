using FlotaVehicular.Infrastructure.Interfaces;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace FlotaVehicular.Infrastructure.Implementation
{
    public class ProveedorRepository : IProveedorRepository
    {
        //conexion con db
        private readonly AppDbContext _context;

        public ProveedorRepository(AppDbContext context)
        {
            _context = context;
        }

        //Create
        public async Task<Proveedor?> AddAsync(Proveedor proveedor)
        {
            _context.Proveedor.Add(proveedor);
            await _context.SaveChangesAsync();
            return proveedor;
        }

        //obtener proveedores
        public async Task<IEnumerable<Proveedor>> GetAllAsync()
        {
            return await _context.Proveedor.ToListAsync();
        }

        //obtener por id
        public async Task <Proveedor?> GetByIdAsync(int id)
        {
            return await _context.Proveedor.AsNoTracking().FirstOrDefaultAsync(p => p.IdProveedor == id);
        }

        public void Update (Proveedor proveedor)
        {
            _context.Proveedor.Update(proveedor);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            _context.Proveedor.Where(p => p.IdProveedor == id).ExecuteDelete();
        }

    }
}
