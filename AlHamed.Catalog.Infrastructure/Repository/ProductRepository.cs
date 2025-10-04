using AlHamed.Catalog.Domain.Entity;
using AlHamed.Catalog.Infrastructure.IRepository;
using AlHamed.SharedKernel.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlHamed.Catalog.Infrastructure.Repository
{
    public class ProductRepository : GenericRepository<CatalogDbContext ,Product>, IProductRepository
    {
        public ProductRepository(CatalogDbContext context):base(context) { }
    }
}
