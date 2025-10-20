using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exemplo_Dia_da_Semana
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1º Passo - Declarar as variaveis
            int diadasemana

= 0;        //2º Passo - Entradas
            Console.Write("Digite um número de 1 a 7: ");
            diadasemana = int.Parse( Console.ReadLine() );

            //3º Passo - Saída
            switch (diadasemana)
            {
                case 1:
                    Console.Write("Hoje é domingo");
                    break;

                case 2:
                    Console.Write("Hoje é segunda");
                    break;

                case 3:
                    Console.Write("Hoje é terça");
                    break;

                case 4:
                    Console.Write("Hoje é quarta");
                    break;

                case 5:
                    Console.Write("Hoje é Quinta");
                    break;

                case 6:
                    Console.Write("Hoje é Sexta");
                    break;

                case 7:
                    Console.Write("Hoje é Sábado");
                    break;
           
                default:
                    Console.Write("Você deve digitar um número de 1 a 7"); ;
                    break;
            }
        }
    }
}
