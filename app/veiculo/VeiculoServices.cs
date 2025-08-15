using MinimalApi.Infra.Database;

namespace MinimalApi.Veiculo;

interface IVeiculoServices
{
    List<Veiculo> Todos(int paginacao, int pagina=1, string? filtro = null);
    Veiculo? BuscaPorId(int id);
    Veiculo Incluir(Veiculo veiculo);
    Veiculo Atualizar(Veiculo veiculo);
    bool Excluir(Veiculo veiculo);
}
class VeiculoServices : IVeiculoServices
{
    private readonly DatabaseContext _db;

    public VeiculoServices(DatabaseContext db)
    {
        _db = db;
    }
    public Veiculo Atualizar(Veiculo veiculo)
    {
        var veiculoExistente = _db.Veiculos.Find(veiculo.Id)
                                ?? throw new KeyNotFoundException($"Veículo com ID {veiculo.Id} não encontrado.");
        veiculoExistente.Nome = veiculo.Nome;
        veiculoExistente.Marca = veiculo.Marca;
        veiculoExistente.Ano = veiculo.Ano;
        _db.Veiculos.Update(veiculoExistente);
        if (_db.SaveChanges() > 0)
        {
            return veiculoExistente;
        }
        throw new Exception("Erro ao atualizar o veículo.");
    }

    public Veiculo? BuscaPorId(int id)
    {
        return _db.Veiculos.Find(id);
    }

    public bool Excluir(Veiculo veiculo)
    {
        _db.Veiculos.Remove(veiculo);
        return _db.SaveChanges() > 0;
    }

    public Veiculo Incluir(Veiculo veiculo)
    {
        _db.Veiculos.Add(veiculo);
        if (_db.SaveChanges() > 0)
        {
            return veiculo;
        }
        throw new Exception("Erro ao incluir o veículo.");
    }

    public List<Veiculo> Todos(int paginacao = 10, int  pagina = 1, string? filtro = null)
    {
        var query = _db.Veiculos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro))
        {
            query = query.Where(v =>
                       v.Nome.ToLower().Contains(filtro.ToLower())
                    || v.Marca.ToLower().Contains(filtro.ToLower())
            );
        }

        return [.. query
            .Skip((pagina - 1) * paginacao)
            .Take(paginacao)];
    }
}