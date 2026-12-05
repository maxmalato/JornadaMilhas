using JornadaMilhasV1.Modelos;

namespace JornadaMilhas.Test;

public class OfertaViagemConstrutorTest
{
    // Padrão de nomenclatura da Microsoft (Metodo_Cenario_ResultadoEsperado):
    // - Nome do método
    // - Cenário que vai ser testado
    // - Comportamento esperado

    // Outro tipo de nomenclatura
    // - Retorno esperado
    // - Qual situação está sendo esperado esse retorno

    // Em vez de criar vários métodos testando algo específico como uma rota nula, período divergente ou preço menor que zero, existe algo chamado como "Theory" no xUnit que retorna a mesma ação (Mensagem erro, por exemplo), mas mudando apenas o cenário.

    [Theory(DisplayName = "Retorna se a oferta é válida de acordo com os dados de entrada")]
    [InlineData("", null, "2024-01-01", "2024-01-02", 0, false)]
    [InlineData("OrigemTeste", "DestinoTeste", "2024-02-01", "2024-02-05", 100, true)]
    [InlineData(null, "São Paulo", "2024-01-01", "2024-01-02", -1, false)]
    [InlineData("Vitória", "São Paulo", "2024-01-01", "2024-01-01", 0, false)]
    [InlineData("Rio de Janeiro", "São Paulo", "2024-01-01", "2024-01-02", -500, false)]
    public void Construtor_DadosDeEntrada_RetornaEhValidoEsperado(string? origem, string? destino, string dataInicio,
        string dataFim, double preco, bool ehValidoEsperado)
    {
        // Arrange (Cenário)
        var rota = new Rota(origem!, destino!);
        var periodo = new Periodo(DateTime.Parse(dataInicio), DateTime.Parse(dataFim));

        // Act (Ação)
        var ofertaViagem = new OfertaViagem(rota, periodo, preco);

        // Assert (Validação)
        Assert.Equal(ehValidoEsperado, ofertaViagem.EhValido);
    }

    [Fact(DisplayName = "Retorna mensagem de erro quando a rota for nula")]
    public void Construtor_RotaNula_RetornaMensagemDeErro()
    {
        // Arrange
        Rota? rota = null;
        var periodo = new Periodo(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));
        var preco = 123.45;

        // Act
        var ofertaViagem = new OfertaViagem(rota!, periodo, preco);

        // Assert
        Assert.Contains("A oferta de viagem não possui rota ou período válidos.", ofertaViagem.Erros.Sumario);
        Assert.False(ofertaViagem.EhValido);
    }

    [Fact(DisplayName = "Retorna mensagem de erro quando a data inicial for maior que a data final")]
    public void Construtor_DataInicialMaiorQueDataFinal_RetornaMensagemDeErro()
    {
        // Arrange
        var rota = new Rota("OrigemTeste", "DestinoTeste");
        var periodo = new Periodo(new DateTime(2026, 12, 02), new DateTime(2026, 12, 01));
        var preco = 123.4;

        // Act
        var ofertaViagem = new OfertaViagem(rota, periodo, preco);

        // Assert
        Assert.Contains("Erro: Data de ida não pode ser maior que a data de volta.", ofertaViagem.Erros.Sumario);
        Assert.False(ofertaViagem.EhValido);
    }

    [Theory(DisplayName = "Retorna mensagem de erro quando o preço for menor ou igual a zero")]
    [InlineData(0)]
    [InlineData(-12)]
    public void Construtor_PrecoMenorOuIgualAZero_RetornaMensagemDeErro(double precoInvalido)
    {
        // Arrange
        var rota = new Rota("OrigemTeste", "DestinoTeste");
        var periodo = new Periodo(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));

        // Act
        var ofertaViagem = new OfertaViagem(rota, periodo, precoInvalido);

        // Assert
        Assert.Contains("O preço da oferta de viagem deve ser maior que zero.", ofertaViagem.Erros.Sumario);
    }

    [Fact(DisplayName = "Retorna 3 erros quando período, rota e preço for inválido")]
    public void RetornaTresErrosQuandoPeriodoRotaEPrecoForInvalido()
    {
        // Arrange
        var quantidadeEsperada = 3;
        Rota rota = null;
        var periodo = new Periodo(new DateTime(2026, 12, 03), new DateTime(2026, 12, 02));
        var preco = -100.00;
        
        // Act
        OfertaViagem ofertaViagem = new(rota, periodo, preco);
        
        // Assert
        Assert.Equal(quantidadeEsperada, ofertaViagem.Erros.Count());
        
        

    }
}
