namespace Atividades.Test;

public class MusicaTest
{
    // Metodo_Cenario_ResultadoEsperado

    [Theory(DisplayName = "Cria a música quando o nome for válido")]
    [InlineData("Música de teste")]
    [InlineData("Música de teste 2")]
    public void Construtor_NomeValido_CriaMusicaComNomeInformado(string nomeEsperado)
    {
        // Act
        var musica = new Musica(nomeEsperado);

        // Assert
        Assert.Equal(nomeEsperado, musica.Nome);
    }

    [Theory(DisplayName = "Lança exceção quando o nome da música for nulo, vazio ou espaço em branco")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Construtor_NomeNuloVazioOuEspacoEmBranco_LancaArgumentException(string? nomeInvalido)
    {
        // Act
        var acao = () => new Musica(nomeInvalido!);

        // Assert
        var excecao = Assert.Throws<ArgumentException>(acao);
        Assert.Equal("nome", excecao.ParamName);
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

    [Theory(DisplayName = "Retorna nulo quando o ano de lançamento for menor ou igual a zero")]
    [InlineData(0)]
    [InlineData(-2)]
    public void AnoLancamento_ValorMenorOuIgualAZero_RetornaNulo(int anoLancamentoInvalido)
    {
        // Arrange
        var musica = new Musica("Nome da música de teste");

        // Act
        musica.AnoLancamento = anoLancamentoInvalido;

        // Assert
        Assert.Null(musica.AnoLancamento);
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
    public void RetornaArtistaDesconhecidoQuandoArtistaForNuloOuVazio(string artistaInvalido)
    {
        // Arrange
        var musica = new Musica("Música de Teste")
        {
            AnoLancamento = 2026,
            Artista = artistaInvalido,
            Id = 13
        };
        
        // Act
        var resultado = musica.Artista;

        // Assert
        Assert.Equal("Artista desconhecido", resultado);
    }
}