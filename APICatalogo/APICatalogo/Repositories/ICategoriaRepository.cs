using APICatalogo.Models;
using APICatalogo.Pagination;

namespace APICatalogo.Repositories
{
    public interface ICategoriaRepository : IRepository<Categoria>
    {
        Task<PagedList<Categoria>> GetCategoriasAsync(CategoriaParameters parameters);

        Task<PagedList<Categoria>> GetCategoriaFiltroNomeAsync(CategoriasFiltroNome parameters);
    }
}
