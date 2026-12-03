namespace Atividades;

public class Musica
{
    private int? _anoLancamento;
    private string _artista = "Artista desconhecido";

    public Musica(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome da música não pode ser nulo ou vazio", nameof(nome));
        }

        Nome = nome;
    }

    public string Nome { get; set; }
    public int Id { get; init; }

    public string Artista
    {
        get => _artista;
        init => _artista = string.IsNullOrWhiteSpace(value)
            ? "Artista desconhecido"
            : value;
    }

    public int? AnoLancamento
    {
        get => _anoLancamento;
        set => _anoLancamento = value <= 0 ? null : value;
    }

    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome: {Nome}");
    }

    public override string ToString()
    {
        return @$"Id: {Id} Nome: {Nome}";
    }
}