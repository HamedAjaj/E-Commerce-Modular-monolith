using AlHamed.Inventory.Domain.Entity;
using AlHamed_CommerceAPP.SharedKernel.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Inventory.Domain.Interfaces.IInventoryRepository
{
    public interface IInventoryRepository : IRepository<InventoryItem>
    {
        Task<InventoryItem> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken =default);
    }
}
