namespace Atividades;

public class Musica
{
    public Musica(string nomeMusica)
    {
        if (string.IsNullOrWhiteSpace(nomeMusica))
        {
            throw new ArgumentException("O nome da música não pode ser nulo ou vazio", nameof(nomeMusica));
        }

        NomeMusica = nomeMusica;
    }

    public string NomeMusica { get; set; }
    public int Id { get; init; }

    public string? Artista
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value)
            ? "Artista desconhecido"
            : value.Trim();
    }

    public int? AnoLancamento
    {
        get;
        set => field = value <= 0 ? null : value;
    }

    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome: {NomeMusica}");
    }

    public override string ToString()
    {
        return @$"Id: {Id} Nome: {NomeMusica}";
    }
}