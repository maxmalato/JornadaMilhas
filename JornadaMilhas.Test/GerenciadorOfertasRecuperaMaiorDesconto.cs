using Bogus;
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

    [Fact(DisplayName = "Retorna oferta específica quando o destino for São Paulo com desconto de 40")]
    public void RetornarOfertaEspecificaQuandoDestinoSaoPauloComDescontoDe40()
    {
        // Uma biblioteca que gera dados fakes: Bogus

        // Arrange
        var fakerPeriodo = new Faker<Periodo>()
            .CustomInstantiator(f =>
            {
                var dataInicio = f.Date.Soon();

                return new Periodo(dataInicio, dataInicio.AddDays(30));
            });
        var rota = new Rota("São Luís", "São Paulo");
        var fakerOferta = new Faker<OfertaViagem>()
            .CustomInstantiator(f => new OfertaViagem(
                rota,
                fakerPeriodo.Generate(),
                100 * f.Random.Int(1, 100)
            ))
            .RuleFor(o => o.Desconto, f => 40)
            .RuleFor(o => o.Ativa, f => true);

        var ofertaEscolhida = new OfertaViagem(rota, fakerPeriodo.Generate(), 80)
        {
            Desconto = 40,
            Ativa = true
        };

        var ofertaInativa = new OfertaViagem(rota, fakerPeriodo.Generate(), 70)
        {
            Desconto = 40,
            Ativa = false
        };

        var lista = fakerOferta.Generate(200);
        lista.Add(ofertaEscolhida);
        lista.Add(ofertaInativa);

        var gerenciador = new GerenciadorDeOfertas(lista);
        Func<OfertaViagem, bool> filtro = o => o.Rota.Destino.Equals("São Paulo");
        var precoEsperado = 40;

        // Act
        var oferta = gerenciador.RecuperaMaiorDesconto(filtro);

        // Assert
        Assert.NotNull(oferta);
        Assert.Equal(precoEsperado, oferta.Preco, 0.0001);
    }
}