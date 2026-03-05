using SGA.Domain.Entitys;
using SGA.Persistence.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SGA.Domain.Repository
{
    public interface IParametroSistemaRepository
        : IBaseRepository<ParametroSistema>
    {
        Task<ParametroSistema?> GetByClaveAsync(string clave);
    }
}
