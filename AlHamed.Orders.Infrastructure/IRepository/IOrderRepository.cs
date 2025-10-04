using AlHamed.Orders.Domain.Entity;
using AlHamed.SharedKernel.Interfaces;
using AlHamed_CommerceAPP.SharedKernel.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Orders.Infrastructure.IRepository
{
    public interface IOrderRepository : IRepository<Order> , IRepositoryMarker
    {
    }
}
