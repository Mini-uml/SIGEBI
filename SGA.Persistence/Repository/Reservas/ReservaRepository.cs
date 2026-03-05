using Microsoft.EntityFrameworkCore;
using SGA.Domain.Enums;
using SGA.Persistence.Base;
using SGA.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SGA.Domain.Entitys;
using SGA.Domain.Repository;

namespace SGA.Persistence.Repository.Reservas
{
    public class ReservaRepository
       : BaseRepository<Reserva>, IReservaRepository
    {
        public ReservaRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<Reserva>> GetReservasActivasAsync()
        {
            return await _context.Set<Reserva>()
                .Where(r => r.Estado == EstadoReserva.Pendiente)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByEstudianteIdAsync(int estudianteId)
        {
            return await _context.Set<Reserva>()
                .Where(r => r.EstudianteId == estudianteId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reserva>> GetByLibroIdAsync(int libroId)
        {
            return await _context.Set<Reserva>()
                .Where(r => r.LibroId == libroId)
                .ToListAsync();
        }
    }
}
