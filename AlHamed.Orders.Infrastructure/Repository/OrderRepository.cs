using AlHamed.Orders.Domain.Entity;
using AlHamed.SharedKernel.GenericRepository;
using AlHamed.SharedKernel.Interfaces;
using AlHamed_CommerceAPP.SharedKernel.Base;
using AlHamed_CommerceAPP.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Orders.Infrastructure.Repository
{
    public class OrderRepository : GenericRepository<OrdersDbContext, Order> , IRepository<Order>, IRepositoryMarker
    {
        public OrderRepository( OrdersDbContext context) :base(context) {}        
    }
}
