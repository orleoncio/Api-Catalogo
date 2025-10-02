using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Repositories
{
    public class ProdutoRepository : Repository<Produto>, IProdutoRepository
    {
        private readonly AppDbContex _context;

        public ProdutoRepository(AppDbContex context) : base(context)
        {
        }

        public async Task<PagedList<Produto>> GetProdutosAsync(ProdutosParameters parameters)
        {
            var produtos = await GetAllAsync();

            var produtosQueryable = produtos.OrderBy(p => p.ProdutoId).AsQueryable();

            var produtosOrdenados = PagedList<Produto>.ToPagedList(produtosQueryable, parameters.PageNumber, parameters.PageSize);

            return produtosOrdenados;
        }

        public async Task<PagedList<Produto>> GetProdutosFiltroPrecoAsync(ProdutosFiltroPreco parameters)
        {
            var produtos = await GetAllAsync();

            if(parameters.Preco.HasValue && !string.IsNullOrEmpty(parameters.PrecoCriterio))
            {
                if(parameters.PrecoCriterio.Equals("maior", StringComparison.OrdinalIgnoreCase))
                {
                    produtos = produtos.Where(p => p.Preco > parameters.Preco.Value).OrderBy(p => p.Preco);
                }
                if (parameters.PrecoCriterio.Equals("igual", StringComparison.OrdinalIgnoreCase))
                {
                    produtos = produtos.Where(p => p.Preco == parameters.Preco.Value).OrderBy(p => p.Preco);
                }
                if (parameters.PrecoCriterio.Equals("menor", StringComparison.OrdinalIgnoreCase))
                {
                    produtos = produtos.Where(p => p.Preco < parameters.Preco.Value).OrderBy(p => p.Preco);
                }
            }

            var produtosOrdenados = PagedList<Produto>.ToPagedList(produtos.AsQueryable(), parameters.PageNumber, parameters.PageSize);

            return produtosOrdenados;
        }

        public async Task<IEnumerable<Produto>> GetProdutosPorCategoriaAsync(int id)
        {
            var produtos = await GetAllAsync();
            
            return produtos.Where(p => p.CategoriaId == id);
        }
    }
}
