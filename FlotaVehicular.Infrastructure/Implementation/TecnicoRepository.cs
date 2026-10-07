using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Data;
using FlotaVehicular.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Infrastructure.Implementation
{
    public class TecnicoRepository : ITecnicoRepository
    {
        private readonly AppDbContext _context;

        public TecnicoRepository(AppDbContext context)
        {
            _context = context;
        }
        //create 
        public async Task<Tecnico?> AddAsync(Tecnico tecnico)
        {
            _context.Tecnico.Add(tecnico);
            await _context.SaveChangesAsync();
            return tecnico;
        }

        //get all
        public async Task<IEnumerable<Tecnico>> GetAllAsync()
        {
            return await _context.Tecnico.ToListAsync();
        }

        //get by id
        public async Task<Tecnico?> GetByIdAsync(int id)
        {
            return await _context.Tecnico.AsNoTracking().FirstOrDefaultAsync(t => t.IdTecnico == id);
        }

        //update 
        public void Update(Tecnico tecnico)
        {
            _context.Tecnico.Update(tecnico);
            _context.SaveChanges();
        }

        //delete
        public void Delete(int id)
        {
            _context.Tecnico.Where(t => t.IdTecnico == id).ExecuteDelete();
        }
    }
}
