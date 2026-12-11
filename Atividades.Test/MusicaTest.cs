namespace Atividades.Test;

public class MusicaTest
{


    [Theory(DisplayName = "Retorna nome válido quando a música é criada")]
    [InlineData("Música de teste")]
    [InlineData("Musica de teste 2")]
    public void RetornaNomeValidoQuandoMusicaECriada(string nomeEsperado)
    {
        // Act
        var musica = new Musica(nomeEsperado);

        // Assert
        Assert.Equal(nomeEsperado, musica.NomeMusica);
    }

    [Theory(DisplayName = "Retorna uma exceção quando o nome da música for nulo, vazio ou espaço em branco")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void RetornaExececaoQuandoNomeMusicaForNuloOuVazioOuEspacoEmBranco(string nomeInvalido)
    {
        // Act
        var acao = () => new Musica(nomeInvalido);

        // Assert
        var excecao = Assert.Throws<ArgumentException>(acao);
        Assert.StartsWith("O nome da música não pode ser nulo ou vazio", excecao.Message);
    }

    [Fact(DisplayName = "Retorna o identificador informado na criação da música")]
    public void Id_ValorInformadoNaCriacao_RetornaMesmoValor()
    {
        // Arrange
        var nome = "Nome da música para teste";
        var idEsperado = 1;

        // Act
        var musica = new Musica(nome) { Id = idEsperado };

        // Assert
        Assert.Equal(idEsperado, musica.Id);
    }

    [Theory(DisplayName = "Retorna nulo o ano do lançamento quando for menor ou igual a zero")]
    [InlineData(0)]
    [InlineData(-2)]
    public void RetornaNuloAnoLancamentoQuandoMenorOuIgualZero(int anoLancamentoInvalido)
    {
        // Arrange
        var musica = new Musica("Nome da música de teste");

        // Act
        musica.AnoLancamento = anoLancamentoInvalido;

        // Assert
        Assert.Null(musica.AnoLancamento);
    }

    [Fact(DisplayName = "Retorna ano do lançamento quando o for maior do que zero")]
    public void RetornaAnoLancamentoQuandoForMaiorZero()
    {
        // Arrange
        const int anoLancamentoEsperado = 2026;
        var musica = new Musica("nome da música teste")
        {
            // Act
            AnoLancamento = anoLancamentoEsperado
        };

        // Assert
        Assert.Equal(anoLancamentoEsperado, musica.AnoLancamento);
    }

    [Fact(DisplayName = "Retorna o texto formatado com identificador e nome da música")]
    public void ToString_MusicaComIdENome_RetornaTextoFormatado()
    {
        // Arrange
        var nome = "Nome da música com método ToString";
        var id = 13;
        var musica = new Musica(nome) { Id = id };
        var textoEsperado = $"Id: {id} Nome: {nome}";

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
        var musica = new Musica("Música de Teste")
        {
            // Act
            Artista = artistaInvalido
        };

        // Assert
        Assert.Equal("Artista desconhecido", musica.Artista);
    }

    [Fact(DisplayName = "Retorna o nome do artista quando for válido")]
    public void RetornaNomeArtistaQuandoForValido()
    {
        // Arrange
        const string nomeArtistaEsperado = "Artista de teste 2";
        var musica = new Musica("Música de teste 2")
        {
            AnoLancamento = 2026,
            Id = 14,
            Artista = $" {nomeArtistaEsperado} "
        };

        // Act
        var resultado = musica.Artista;

        // Assert
        Assert.Equal(nomeArtistaEsperado, resultado);
    }
}