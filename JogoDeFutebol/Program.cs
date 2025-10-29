using System;
using System.Threading;

namespace SimuladorFutebolConsole
{
    class Program
    {
        static void Main()
        {
            Bola bola = new Bola();

            Atacante atacante1 = new Atacante("Kaio Jorge");
            Goleiro goleiro1 = new Goleiro("Cássio");
            Tecnico tecnico1 = new Tecnico("Leo Jardim");
            Time time1 = new Time("Cruzeiro Cabuloso", atacante1, goleiro1, tecnico1);

            Atacante atacante2 = new Atacante("Neymar");
            Goleiro goleiro2 = new Goleiro("Brazão");
            Tecnico tecnico2 = new Tecnico("Juan Pablo");
            Time time2 = new Time("Santos", atacante2, goleiro2, tecnico2);

            Juiz juiz = new Juiz("Anderson Daronco");

            int golsTime1 = 0;
            int golsTime2 = 0;

            Console.WriteLine(juiz.ApitarInicio(time1, time2));
            Thread.Sleep(1200);

            Console.WriteLine(tecnico1.OrientarTime());
            Thread.Sleep(1200);
            Console.WriteLine(tecnico2.OrientarTime()); 
            Thread.Sleep(1200);

            Console.WriteLine("\n--- Primeiro Lance ---");
            Thread.Sleep(1000);
            Console.WriteLine(atacante2.Chutar(bola));
            Thread.Sleep(1500);
            Console.WriteLine(goleiro1.Defender(bola));
            Thread.Sleep(1500);

            Console.WriteLine("\n--- Segundo Lance ---");
            Thread.Sleep(1000);
            Console.WriteLine(atacante1.Chutar(bola));
            Thread.Sleep(1500);

            bool gol = true; 
            if (gol)
            {
                golsTime1++;
                bola.Parar();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\nGOOOOOOL!!! {atacante1.Nome} marca para o {time1.Nome}!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine(goleiro2.Defender(bola));
            }

            Thread.Sleep(2000);

            Console.WriteLine("\n--- Placar Parcial ---");
            Console.WriteLine($"{time1.Nome}: {golsTime1}  |  {time2.Nome}: {golsTime2}");
            Thread.Sleep(1500);

            Console.WriteLine("\n" + juiz.ApitarFim());
            Console.WriteLine("\nJogo Encerrado!");
            Console.WriteLine($"Placar Final: {time1.Nome} {golsTime1} x {golsTime2} {time2.Nome}");
            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
