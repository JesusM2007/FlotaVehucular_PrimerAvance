using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Implementation
{
    public class RepuestoRepository : IRepuestoRepository
    {
        private readonly AppDbContext _context;

        public RepuestoRepository(AppDbContext context)
        {
            _context = context;
        }

        //Create
        public async Task<Repuesto?> AddAsync(Repuesto repuesto)
        {
            _context.Repuesto.Add(repuesto);
            await _context.SaveChangesAsync();
            return repuesto;
        }

        //GetAll
        public async Task<IEnumerable<Repuesto?>> GetAllAsync()
        {
            return await _context.Repuesto.ToListAsync();
        }
        
        //GetById
        public async Task<Repuesto?> GetByIdAsync(int id)
        {
            return await _context.Repuesto.AsNoTracking().FirstOrDefaultAsync(r => r.IdRepuesto == id);
            //AsNoTracking, just read
            
        }

        //Update
        public void Update(Repuesto repuesto)
        {
            _context.Repuesto.Update(repuesto);
            _context.SaveChanges ();
        }

        //delete
        public void Delete(int id)
        {
            _context.Repuesto.Where(r => r.IdRepuesto == id).ExecuteDelete();
        }
    }
}
