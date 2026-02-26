public static class Exercicio5

{
    public static void Executar()
    {
        // Entrada de dados
        Console.Write("Digite o valor da venda: ");
        double valorVenda = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a quantidade vendida: ");
        int quantidade = Convert.ToInt32(Console.ReadLine());

        Console.Write("Digite o percentual de comissão (%): ");
        double percentualComissao = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite o salário fixo: ");
        double salarioFixo = Convert.ToDouble(Console.ReadLine());

        // Cálculos corrigidos
        double totalVendido = valorVenda * quantidade;
        double comissao = totalVendido * (percentualComissao / 100);
        double totalReceber = salarioFixo + comissao;

        // Saída formatada com 2 casas decimais
        Console.WriteLine("\n--- Resultado ---");
        Console.WriteLine($"Total vendido: R$ {totalVendido:F2}");
        Console.WriteLine($"Comissão: R$ {comissao:F2}");
        Console.WriteLine($"Total a receber: R$ {totalReceber:F2}");
    }
}
