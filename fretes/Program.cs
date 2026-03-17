class program
{
    static void Main()
    {
        Console.WriteLine("Digite o nome do remetente: ");
        string remetente = Console.ReadLine();

        Console.WriteLine("Digite o peso do pacote em gramas: ");
        double peso = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Digite a distância em KM: ");
        double distancia = Convert.ToDouble(Console.ReadLine());

        expresso entrega = new expresso(
            remetente,
            DateTime.Now,
            peso,
            distancia
        );

        Console.WriteLine("Código: " + entrega.GerarCodigo());
        Console.WriteLine("Preço: " + entrega.CalcularPreco());
    }
}