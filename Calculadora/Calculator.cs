namespace Calculadora
{
    public class Calculator
    {
        // metodo para efetuar a soma de dois numeros inteiros
        public static int Sum(int primeiroNumero, int segundoNumero)
        {
            //condicao para verificar se os numeros sao positivos
            if (primeiroNumero < 0 || segundoNumero < 0)
            {
                return -1;
            }
            //Retorna a soma de ambos os valores inteiros
            return primeiroNumero + segundoNumero;
        }
    }
}
     