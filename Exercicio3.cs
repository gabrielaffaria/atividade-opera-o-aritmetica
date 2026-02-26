public static class Exercicio3

{
public static void Executar()
{
        Console.Write("Distância total da viagem (km) ");
        double distanciaKm = double.Parse(Console.ReadLine());

        Console.Write("Consumo do veículo (km/L): ");
        double consumoKmPorLitro = double.Parse(Console.ReadLine());

        Console.Write("Preço do combustível (R$/L): ");
        double precoLitro = double.Parse(Console.ReadLine());

        // Cálculos corretos
   

        Console.WriteLine("\n=== Resumo da Viagem ===");
        Console.WriteLine($"Litros necessários: {precoLitro} L");
        Console.WriteLine($"Custo total: R$ {consumoKmPorLitro }");
        Console.WriteLine($"Custo por km: R$ {distanciaKm}");
    }
}
