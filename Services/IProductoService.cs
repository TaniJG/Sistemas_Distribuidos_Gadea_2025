using WebApiSD_UTN_FRCU.Models;

namespace WebApiSD_UTN_FRCU.Services
{
    public interface IProductoService
    {
        IEnumerable<Producto> GetAll();
        Producto? GetById(Guid id);
        void Create(Producto producto);
        bool Update(Producto producto);
        bool Delete(Guid id);
    }
}
