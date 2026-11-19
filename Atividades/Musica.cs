namespace Atividades;

public class Musica
{
    public Musica(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException(nameof(nome), "O nome da música não pode ser nulo ou vazio");
        }

        Nome = nome;
    }

    public string Nome { get; set; }
    public int Id { get; init; }
    public string Artista { get; set; } = string.Empty;

    public void ExibirFichaTecnica()
    {
        Console.WriteLine($"Nome: {Nome}");
    }

    public override string ToString()
    {
        return @$"Id: {Id} Nome: {Nome}";
    }
}