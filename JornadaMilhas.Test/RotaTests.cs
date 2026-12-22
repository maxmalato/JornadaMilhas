using JornadaMilhasV1.Modelos;

namespace JornadaMilhas.Test;

public class RotaTests
{
    [Fact(DisplayName = "Construtor: quando origem e destino são preenchidos e deve retornar sucesso")]
    public void Construtor_QuandoOrigemEDestinoPreenchidos_DeveRetornarSucesso()
    {
        // Arrange
        var origem = "São Luís";
        var destino = "São Paulo";

        // Act
        var rota = new Rota(origem, destino);

        // Assert
        Assert.Equal(origem, rota.Origem);
        Assert.Equal(destino, rota.Destino);
        Assert.True(rota.EhValido);
    }
}