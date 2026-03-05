using Microsoft.EntityFrameworkCore;
using SGA.Domain.Entitys;
using SGA.Domain.Repository;
using SGA.Persistence.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGA.Persistence.Repository
{
    public class ParametroSistemaRepository
        : BaseRepository<ParametroSistema>, IParametroSistemaRepository
    {
        public ParametroSistemaRepository(AppDbContext context)
            : base(context)
        {
        }

        public async Task<ParametroSistema?> GetByClaveAsync(string clave)
        {
            return await _context.Set<ParametroSistema>()
                .FirstOrDefaultAsync(p => p.Clave == clave);
        }
    }
}
