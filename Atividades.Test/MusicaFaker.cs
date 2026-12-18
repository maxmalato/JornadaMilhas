using Bogus;

namespace Atividades.Test;

public sealed class MusicaFaker : Faker<Musica>
{
    public MusicaFaker() : base("pt_BR")
    {
        // Musica não tem construtor sem parâmetros: o Bogus precisa saber como instanciá-la.
        CustomInstantiator(f => new Musica(f.Lorem.Sentence(3).TrimEnd('.')));
        RuleFor(m => m.Id, f => f.Random.Int(1));
        RuleFor(m => m.Artista, f => f.Name.FullName());
        RuleFor(m => m.AnoLancamento, f => f.Random.Int(1900, DateTime.Today.Year));
    }
}
