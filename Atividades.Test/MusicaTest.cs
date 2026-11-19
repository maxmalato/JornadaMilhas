namespace Atividades.Test;

public class MusicaTest
{
    [Theory(DisplayName = "Deve criar a música quando nome for válido")]
    [InlineData("Música de teste")]
    [InlineData("Música de teste 2")]
    public void Deve_Criar_Musica_Quando_Nome_For_Valido(string nomeMusica)
    {
        // Arrange
        var nomeEsperado = nomeMusica;

        // Act
        var musica = new Musica(nomeEsperado);

        // Assert
        Assert.NotNull(musica);
        Assert.Equal(nomeEsperado, musica.Nome);
    }

    [Theory(DisplayName = "Deve lançar exceção quando o nome da música for vazio ou nulo")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Deve_Lancar_Excecao_Quando_Nome_For_String_Vazia_Ou_Nulo(string? nomeMusicaInvalido)
    {
        // Arrange e Act
        var acao = () => new Musica(nomeMusicaInvalido!);

        // Assert
        Assert.Throws<ArgumentException>(acao);
    }

    [Fact(DisplayName = "Valida o identificador da música iniciado corretamente")]
    public void Musica_Identificador_Valido()
    {
        // arrange
        var nomeMusica = "Nome da música para teste";
        var identificadorMusica = -1;

        // act
        var musica = new Musica(nomeMusica) { Id = identificadorMusica };

        // assert
        Assert.Equal(identificadorMusica, musica.Id);
    }

    [Fact(DisplayName = "Valida a saída do método ToString")]
    public void Musica_ToString_Valido()
    {
        // arrange
        var nomeMusica = "Nome da música com método ToString";
        var identificadorMusica = 13;

        var musica = new Musica(nomeMusica)
        {
            Id = identificadorMusica
        };

        var toStringEsperado = $@"Id: {identificadorMusica} Nome: {nomeMusica}";

        // act
        var resultado = musica.ToString();

        // assert
        Assert.Equal(toStringEsperado, resultado);
    }
}