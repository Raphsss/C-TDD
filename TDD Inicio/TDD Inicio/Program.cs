using TDD_Inicio;

public class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente();
        cliente.EstadoUF = "SE";
        cliente.Nome = "Rodrigo";

        ContaBancaria conta = new ContaBancaria();
        conta.Depositar(1000);
        conta.Titular = cliente;

        AnalisadorCredito analisador = new AnalisadorCredito();
        Console.WriteLine(analisador.Calcular(conta));

    }
}