using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Repositories
{
    public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
    {
        private readonly AppDbContex _context;

        public CategoriaRepository(AppDbContex context) : base(context)
        {
        }

        public async Task<PagedList<Categoria>> GetCategoriaFiltroNomeAsync(CategoriasFiltroNome parameters)
        {
            var categorias = await GetAllAsync();

            var categoriasQueryable = categorias.AsQueryable();

            if (!string.IsNullOrEmpty(parameters.Nome))
            {
                categoriasQueryable = categoriasQueryable.Where(c => c.Nome.Contains(parameters.Nome));
            }

            var categoriasOrdenados = PagedList<Categoria>.ToPagedList(categoriasQueryable, parameters.PageNumber, parameters.PageSize);

            return categoriasOrdenados;
        }

        public async Task<PagedList<Categoria>> GetCategoriasAsync(CategoriaParameters parameters)
        {
            var categorias = await GetAllAsync();

            var categoriasQueryable = categorias.OrderBy(categorias => categorias.CategoriaId).AsQueryable();

            var categoriasOrdenadas = PagedList<Categoria>.ToPagedList(categoriasQueryable, parameters.PageNumber, parameters.PageSize);

            return categoriasOrdenadas;
        }
    }
}
