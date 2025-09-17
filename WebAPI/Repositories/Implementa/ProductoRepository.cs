using WebAPI.Repositories.Contrato;
using SuperChinozShared.Models;
using WebAPI.Models;

namespace WebAPI.Repositories.Implementa
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly DbpruebaContext _dbpruebaContext;
        private readonly ILogger<ProductoRepository> _logger;
        public ProductoRepository(DbpruebaContext _context, ILogger<ProductoRepository> logger) 
        {
            _dbpruebaContext = _context;
            _logger = logger;
        }

        public Task AddProductoAsync(Producto producto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductoAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Producto> GetProductoByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Producto>> GetProductosAsync()
        {
            throw new NotImplementedException();
        }

        public Task UpdateProductoAsync(Producto producto)
        {
            throw new NotImplementedException();
        }
    }
}
