using MinhaApi.Models;

namespace MinhaApi.Services
{
    public class ProdutoService
    {
        private readonly List<Produto> _produtos = new()
        {
            new Produto { Id = 1, Nome = "Mouse", Preco = 50 },
            new Produto { Id = 2, Nome = "Teclado", Preco = 100 },
            new Produto { Id = 3, Nome = "Monitor", Preco = 900 }
        };

        public List<Produto> GetAll() => _produtos;

        public Produto? GetById(int id) =>
            _produtos.FirstOrDefault(p => p.Id == id);

        public Produto Add(Produto produto)
        {
            produto.Id = _produtos.Max(p => p.Id) + 1;
            _produtos.Add(produto);
            return produto;
        }

        public bool Delete(int id)
        {
            var produto = GetById(id);
            if (produto is null) return false;
            _produtos.Remove(produto);
            return true;
        }
    }
}
