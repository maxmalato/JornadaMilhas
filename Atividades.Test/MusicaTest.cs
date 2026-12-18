using Bogus;

namespace Atividades.Test;

public class MusicaTest
{
    // O xUnit cria uma nova instância desta classe para cada teste,
    // então os campos abaixo não são compartilhados entre testes.
    private readonly Faker _faker = new("pt_BR");
    private readonly MusicaFaker _musicaFaker = new();

    [Fact(DisplayName = "Retorna nome válido quando a música é criada")]
    public void RetornaNomeValidoQuandoMusicaECriada()
    {
        // Arrange
        var nomeMusica = _faker.Lorem.Sentence(3).TrimEnd('.');

        // Act
        var musica = new Musica(nomeMusica);

        // Assert
        Assert.Equal(nomeMusica, musica.NomeMusica);
    }

    [Theory(DisplayName = "Retorna uma exceção quando o nome da música for nulo, vazio ou espaço em branco")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void RetornaExcecaoQuandoNomeMusicaForNuloOuVazioOuEspacoEmBranco(string? nomeInvalido)
    {
        // Act
        var acao = () => new Musica(nomeInvalido!);

        // Assert
        var excecao = Assert.Throws<ArgumentException>(acao);
        Assert.StartsWith("O nome da música não pode ser nulo ou vazio", excecao.Message);
    }

    [Fact(DisplayName = "Retorna o identificador informado na criação da música")]
    public void Id_ValorInformadoNaCriacao_RetornaMesmoValor()
    {
        // Arrange
        var nomeMusica = _faker.Lorem.Sentence(3).TrimEnd('.');
        var idEsperado = _faker.Random.Int();

        // Act
        var musica = new Musica(nomeMusica) { Id = idEsperado };

        // Assert
        Assert.Equal(idEsperado, musica.Id);
    }

    [Theory(DisplayName = "Retorna nulo o ano do lançamento quando for menor ou igual a zero")]
    [InlineData(0)]
    [InlineData(-2)]
    public void RetornaNuloAnoLancamentoQuandoMenorOuIgualZero(int anoLancamentoInvalido)
    {
        // Arrange
        var musica = _musicaFaker.Generate();

        // Act
        musica.AnoLancamento = anoLancamentoInvalido;

        // Assert
        Assert.Null(musica.AnoLancamento);
    }

    [Fact(DisplayName = "Retorna ano do lançamento quando for maior do que zero")]
    public void RetornaAnoLancamentoQuandoForMaiorZero()
    {
        // Arrange
        var musica = _musicaFaker.Generate();
        var anoLancamento = _faker.Random.Int(1900, DateTime.Today.Year);

        // Act
        musica.AnoLancamento = anoLancamento;

        // Assert
        Assert.Equal(anoLancamento, musica.AnoLancamento);
    }

    [Fact(DisplayName = "Retorna o texto formatado com identificador e nome da música")]
    public void ToString_MusicaComIdENome_RetornaTextoFormatado()
    {
        // Arrange
        var musica = _musicaFaker.Generate();
        var textoEsperado = $"Id: {musica.Id} Nome: {musica.NomeMusica}";

        // Act
        var resultado = musica.ToString();

        // Assert
        Assert.Equal(textoEsperado, resultado);
    }

    [Theory(DisplayName = "Retorna 'Artista desconhecido' quando artista for nulo ou vazio")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void RetornaArtistaDesconhecidoQuandoArtistaForNuloOuVazio(string? artistaInvalido)
    {
        // Arrange
        var musica = _musicaFaker.Generate();

        // Act
        musica.Artista = artistaInvalido;

        // Assert
        Assert.Equal("Artista desconhecido", musica.Artista);
    }

    [Fact(DisplayName = "Retorna o nome do artista sem espaços nas extremidades quando for válido")]
    public void RetornaNomeArtistaQuandoForValido()
    {
        // Arrange
        var musica = _musicaFaker.Generate();
        var artista = _faker.Name.FullName();

        // Act
        musica.Artista = $" {artista} ";

        // Assert
        Assert.Equal(artista, musica.Artista);
    }
}
