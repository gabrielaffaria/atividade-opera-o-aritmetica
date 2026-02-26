public static class Exercicio4

 
{
    public static void Executar()
    {
        // Declarando as variáveis
        int x, y;

        // Lendo valores do teclado
        Console.Write("Digite o valor de x: ");
        x = int.Parse(Console.ReadLine());

        Console.Write("Digite o valor de y: ");
        y = int.Parse(Console.ReadLine());

        // Exibindo antes da troca
        Console.WriteLine("\nAntes da troca:");
        Console.WriteLine("x = " + x);
        Console.WriteLine("y = " + y);

        // Variável auxiliar para realizar a troca
        int temp;

        temp = x;  // Guarda o valor de x
        x = y;     // x recebe y
        y = temp;  // y recebe o valor original de x

        // Exibindo depois da troca
        Console.WriteLine("\nDepois da troca:");
        Console.WriteLine("x = " + x);
        Console.WriteLine("y = " + y);
    }
}