namespace atividade_imc_xunit;

public class UnitTest1
{
    // Teste do cálculo do IMC (mantém o cenário original da atividade)
    [Fact]
    public void Teste_Calculo_IMC()
    {
        double imc_previsto = 31.25;
        IMC i = new IMC();
        i.peso = 80;
        i.altura = 1.60;
        i.Calcular_IMC();
        Assert.Equal(imc_previsto, i.imc);
    }

    // Teste de classificação do IMC
    // Cada linha de InlineData representa um cenário (peso, altura, categoria esperada),
    // garantindo que cada uma das 6 categorias da tabela da Abeso seja realmente exercitada.
    [Theory]
    [InlineData(50, 1.70, "Abaixo do peso")]   // imc = 17.30
    [InlineData(65, 1.70, "Peso normal")]      // imc = 22.49
    [InlineData(75, 1.70, "Sobrepeso")]        // imc = 25.95
    [InlineData(90, 1.70, "Obesidade Grau I")] // imc = 31.14
    [InlineData(105, 1.70, "Obesidade Grau II")] // imc = 36.33
    [InlineData(120, 1.70, "Obesidade Grau III")] // imc = 41.52
    public void Teste_Categoria_IMC(double peso, double altura, string categoriaEsperada)
    {
        IMC i = new IMC();
        i.peso = peso;
        i.altura = altura;
        i.Calcular_IMC();
        i.Classificar_IMC();
        Assert.Equal(categoriaEsperada, i.categoria);
    }
}
