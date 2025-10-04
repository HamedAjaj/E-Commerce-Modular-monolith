using AlHamed.Catalog.Domain.Entity;
using AlHamed.SharedKernel.Interfaces;
using AlHamed_CommerceAPP.SharedKernel.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Catalog.Infrastructure.IRepository
{
    public interface IProductRepository : IRepository<Product>, IRepositoryMarker
    {
    }
}
