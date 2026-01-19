namespace Calculadora.Teste
{
    public class CalculatorTest
    {
        //Teste unitario para o metodo Sum da classe Calculator
        //Usando o framework xUnit

        //O atributo [Fact] indica que este é um metodo de teste unitário.
        [Fact(DisplayName ="Dadaos numero validos, quando ha soma, retorna sucesso")]

        //Metodo covencional GWT (Given, When, Then)
        //G= Given : Dado / Entregue
        //W= When : Quando / Ação
        //T= Then : Então / Resultado esperado
        public void DadosValidosQuandoSoma_RetornaSucesso()
        {
            //Arrange : Configuração dos dados de entrada e do resultado esperado
            int primeiroNumero = 5;
            int segundoNumero = 10;
            int resultadoEsperado = 15;

            //Act : Ação, Chamada do método que está sendo testado.
            int resultadoAtual = Calculator.Sum(primeiroNumero, segundoNumero);

            //Assert : Verificação se o resultado atual é igual ao resultado esperado.
            Assert.Equal(resultadoEsperado, resultadoAtual);
        }
    }
}
