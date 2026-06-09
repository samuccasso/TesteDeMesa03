using System;

class Tabela01
{
    static void Main()
    {
        Problema6();
    }

    static void Problema6()
    {
        double[] valores = { 1000, 5500, 12000 };
        double[] taxas = { 0.03, 0.0248, 0.02 };

        double periodo = 8 + (10.0 / 30.0);

        int i = 0;

        while (i < valores.Length)
        {
            double rendimento;

            rendimento = valores[i] * Math.Pow(1 + taxas[i], periodo);

            Console.WriteLine("---------------------");
            Console.WriteLine("Valor Investido: R$ " + valores[i]);
            Console.WriteLine("Taxa: " + (taxas[i] * 100) + "%");
            Console.WriteLine("Valor Futuro: R$ " + rendimento.ToString("F2"));

            i++;
        }
    }
}