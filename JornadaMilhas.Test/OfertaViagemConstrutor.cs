using System.Globalization;
using JornadaMilhasV1.Modelos;

namespace JornadaMilhas.Test;

public class OfertaViagemConstrutor
{
// Padrão de nomenclatura da Microsoft:
// - Nome do método
// - Cenário que vai ser testado
// - Comportamento esperado

// Outro tipo de nomenclatura
// - Retorno esperado
// - Qual situação está sendo esperado esse retorno

// Em vez de criar vários métodos testando algo específico como uma rota nula, período divergente ou preço menor que zero, existe algo chamado como "Theory" no xUnit que retorna a mesma ação (Mensagem erro, por exemplo), mas mudando apenas o cenário.

    [Theory(DisplayName = "Retorna válido com base nos dados de entrada")]
    [InlineData("", null, "2024-01-01", "2024-01-02", 0, false)]
    [InlineData("OrigemTeste", "DestinoTeste", "2024-02-01", "2024-02-05", 100, true)]
    [InlineData(null, "São Paulo", "2024-01-01", "2024-01-02", -1, false)]
    [InlineData("Vitória", "São Paulo", "2024-01-01", "2024-01-01", 0, false)]
    [InlineData("Rio de Janeiro", "São Paulo", "2024-01-01", "2024-01-02", -500, false)]
    public void RetornaEhValidoDeAcordoDadosEntrada(string origem, string destino, string dataInicio, string dataFim,
        double valor, bool validacao)
    {
        // arrange (Cenário)
        var rota = new Rota(origem, destino);
        var periodo = new Periodo(DateTime.Parse(dataInicio), DateTime.Parse(dataFim));

        // act (Ação)
        OfertaViagem ofertaViagem = new OfertaViagem(rota, periodo, valor);

        // asserts (Validação)
        Assert.Equal(validacao, ofertaViagem.EhValido);
    }

    [Fact(DisplayName = "Retorna mensagem de erro quando a rota for nula")]
    public void RetornaMensagemErroQuandoRotaNula()
    {
        // arrange
        Rota rota = null;
        Periodo periodo = new Periodo(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));
        var preco = 123.45;

        // act
        OfertaViagem ofertaViagem = new OfertaViagem(rota, periodo, preco);

        //asserts
        Assert.Contains("A oferta de viagem não possui rota ou período válidos.", ofertaViagem.Erros.Sumario);
        Assert.False(ofertaViagem.EhValido);
    }

    [Fact(DisplayName = "Retorna mensagem de erro quando a data final for maior que a data inicial")]
    public void RetornaMensagemErroQuandoDataFinalMaiorQueDataInicial()
    {
        // arrange
        Rota rota = new Rota("OrigemTeste", "DestinoTeste");
        Periodo periodo = new Periodo(new DateTime(2026, 12, 02), new DateTime(2026, 12, 01));
        var preco = 123.4;

        // act
        OfertaViagem ofertaViagem = new OfertaViagem(rota, periodo, preco);

        // assert
        Assert.Contains("Erro: Data de ida não pode ser maior que a data de volta.", ofertaViagem.Erros.Sumario);
        Assert.False(ofertaViagem.EhValido);
    }

    [Theory(DisplayName = "Retorna mensagem de erro quando o preço for menor ou igual a zero")]
    [InlineData(0)]
    [InlineData(-12)]
    public void RetornaMensagemErroQuandoPrecoMenorOuIgualZero(double preco)
    {
        // arrange
        Rota rota = new Rota("OrigemTeste", "DestinoTeste");
        Periodo periodo = new Periodo(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));

        // act
        OfertaViagem ofertaViagem = new OfertaViagem(rota, periodo, preco);

        // assert
        Assert.Contains("O preço da oferta de viagem deve ser maior que zero.", ofertaViagem.Erros.Sumario);
    }
}