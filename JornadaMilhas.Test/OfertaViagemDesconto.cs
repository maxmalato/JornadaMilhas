using JornadaMilhasV1.Modelos;

namespace JornadaMilhas.Test;

public class OfertaViagemDesconto
{
    // TDD: Desenvolvimento Orientado a Testes, ou seja, implementar nos testes com a validação esperada e depois inserir no projeto.
    // É uma abordagem de desenvolvimento de software que enfatiza a criação de testes automatizados antes da implementação do código de produção. O processo TDD segue um ciclo iterativo e incremental, composto por três etapas principais: Red, Green, e Refactor.

    /* 
     * Red (Vermelho): Nesta fase, você escreve um teste automatizado que captura uma pequena parte do comportamento desejado do sistema. No entanto, o código de produção ainda não foi implementado, então o teste deve falhar (ficar "vermelho").
     * Green (Verde): Agora, o objetivo é fazer com que o teste escrito na fase anterior passe. Você implementa apenas o código necessário para que o teste automatizado tenha êxito. O foco é escrever o código mínimo necessário para atender aos requisitos do teste.
     * Refactor (Refatorar): Com o teste passando, você pode refatorar o código para melhorar sua qualidade, eficiência e legibilidade. O objetivo é garantir que o código continue atendendo aos requisitos, mas agora de uma maneira mais clara e eficiente.
     * O ciclo Red-Green-Refactor é repetido várias vezes ao longo do desenvolvimento do software. Cada iteração adiciona pequenos incrementos de funcionalidade ao sistema (conhecidos como baby steps e garante que as alterações não quebrem o que já foi implementado. Isso ajuda a manter o código sempre em um estado funcional e facilita a detecção rápida de erros.
     */

    [Fact(DisplayName = "Retorna preço atualizado com desconto")]
    public void RetornaPrecoAtualizadoComDesconto()
    {
        // Arrange
        Rota rota = new("OrigemTeste", "DestinoTeste");
        Periodo periodo = new(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));
        double precoOriginal = 100.00;
        double desconto = 10.00;
        double precoComDesconto = precoOriginal - desconto;

        // Act
        OfertaViagem oferta = new(rota, periodo, precoOriginal);
        oferta.Desconto = desconto;

        // Assert
        Assert.Equal(precoComDesconto, oferta.Preco);
    }
    
    [Fact(DisplayName = "Retorna desconto máximo quando desconto for maior que o preço")]
    public void RetornaDescontoMaximoQuandoDescontoMaiorPreco()
    {
        // Arrange
        Rota rota = new("OrigemTeste", "DestinoTeste");
        Periodo periodo = new(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));
        double precoOriginal = 100.00;
        double desconto = 120.00;
        double precoComDesconto = 30.00;

        // Act
        OfertaViagem oferta = new(rota, periodo, precoOriginal);
        oferta.Desconto = desconto;

        // Assert
        Assert.Equal(precoComDesconto, oferta.Preco, 0.001);
    }
    
    [Fact(DisplayName = "Retorna preço atual quando desconto for negativo")]
    public void RetornaPrecoAtualQuandoDescontoNegativo()
    {
        // Arrange
        Rota rota = new("OrigemTeste", "DestinoTeste");
        Periodo periodo = new(new DateTime(2026, 12, 01), new DateTime(2026, 12, 02));
        double precoOriginal = 100.00;
        double desconto = -27.00;
        double precoComDesconto = precoOriginal;

        // Act
        OfertaViagem oferta = new(rota, periodo, precoOriginal);
        oferta.Desconto = desconto;

        // Assert
        Assert.Equal(precoComDesconto, oferta.Preco);
    }

}