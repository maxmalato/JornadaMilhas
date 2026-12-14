using JornadaMilhasV1.Gerencidor;
using JornadaMilhasV1.Modelos;

namespace JornadaMilhas.Test;

public class GerenciadorOfertasRecuperaMaiorDesconto
{
    [Fact(DisplayName = "Retorna oferta nula quando a lista for vazia")]
    public void RetornarOfertaNulaQuandoListaForVazia()
    {
        // Arrange
        var listaOfertas = new List<OfertaViagem>();
        var gerenciador = new GerenciadorDeOfertas(listaOfertas);
        Func<OfertaViagem, bool> filtro = o => o.Rota.Destino.Equals("São Paulo");

        // Act
        var oferta = gerenciador.RecuperaMaiorDesconto(filtro);

        // Assert
        Assert.Null(oferta);
    }

    [Fact(DisplayName = "Retorna específica quando o destino for São Paulo com desconto de 40")]
    public void RetornarOfertaEspecificaQuandoDestinoSaoPauloComDescontoDe40()
    {
        // Arrange
        var listaOfertas = new List<OfertaViagem>();
        var gerenciador = new GerenciadorDeOfertas(listaOfertas);
        Func<OfertaViagem, bool> filtro = o => o.Rota.Destino.Equals("São Paulo");
        var precoEsperado = 40;

        // Act
        var oferta = gerenciador.RecuperaMaiorDesconto(filtro);

        // Assert
        Assert.NotNull(oferta);
        Assert.Equal(precoEsperado, oferta.Preco, 0.0001);
    }
}