using System;
using System.Collections.Generic;
using System.Text;

namespace Ex01
{
    internal class Cofrinho
    {
        List<Moeda> Moedas;
        double totValorEmReais;
        double totValorEmDolar;

        public Cofrinho()
        {
            Moedas = new List<Moeda>();
        }

        public void inserirMoeda(Moeda moeda)
        {
            Moedas.Add(moeda);
        }

        public int quantidadeMoedas()
        {
            return Moedas.Count;
        }

        public int quantidadeMoedasUmReal()
        {
            int qnt = 0;
            foreach (Moeda moeda in Moedas)
            {
                if (moeda.getValor() == 1)
                {
                    qnt++;
                }
            }
            return qnt;
        }

        public double valorTotalReais()
        {
            double totalReais = 0;
            foreach (Moeda moeda in Moedas)
            {
                totalReais += moeda.getValor();
            }
            return totalReais;
        }

        public double valorTotalDolar(double valorDolar)
        {
            double totalReais = 0;
            foreach (Moeda moeda in Moedas)
            {
                totalReais += moeda.getValor();
            }
            return totalReais / valorDolar;
        }

        public void imprimirRelatorio()
        {
            int qntMoedasDeUmReal = 0;
            int qntMoedasDeCinquentaCentavos = 0;
            int qntMoedasDeVinte_E_CincoCentavos = 0;
            int qntMoedasDeDezCentavos = 0;
            int qntMoedasDeCincoCentavos = 0;
            int qntMoedasDeUmCentavo = 0;

            foreach (Moeda moeda in Moedas)
            {
                switch (moeda.getValor())
                {
                    case 0.01:
                        qntMoedasDeUmCentavo++;
                        break;
                    case 0.05:
                        qntMoedasDeCincoCentavos++;
                        break;
                    case 0.10:
                        qntMoedasDeDezCentavos++;
                        break;
                    case 0.25:
                        qntMoedasDeVinte_E_CincoCentavos++;
                        break;
                    case 0.50:
                        qntMoedasDeCinquentaCentavos++;
                        break;
                    case 1:
                        qntMoedasDeUmReal++;
                        break;
                    default:
                        break;
                }
            }

            Console.WriteLine(" -- Relatório do Cofrinho --");

            Console.WriteLine("\nQuantidade de cada Moeda");
            Console.WriteLine("\tR$1,00: " + qntMoedasDeUmReal.ToString());
            Console.WriteLine("\tR$0,50: " + qntMoedasDeCinquentaCentavos.ToString());
            Console.WriteLine("\tR$0,25: " + qntMoedasDeVinte_E_CincoCentavos.ToString());
            Console.WriteLine("\tR$0,10: " + qntMoedasDeDezCentavos.ToString());
            Console.WriteLine("\tR$0,05: " + qntMoedasDeCincoCentavos.ToString());
            Console.WriteLine("\tR$0,01: " + qntMoedasDeUmCentavo.ToString());

            //Console.WriteLine("\nQuantidade total de moedas: " + Moedas.Count().ToString());


            //double totalReais = 0;
            //foreach (Moeda moeda in Moedas)
            //{
            //    totalReais += moeda.getValor();
            //}
            //Console.WriteLine("\nValor total: " + totalReais.ToString("C2"));
            //Console.WriteLine("Valor total em Dolar: USD " + (totalReais / 5).ToString("F2"));
            
            
            Console.WriteLine("\nQuantidade total de moedas: " + quantidadeMoedas().ToString());
            Console.WriteLine("\nValor total: " + valorTotalReais().ToString("C2"));
            Console.WriteLine("Valor total em Dolar: USD " + valorTotalDolar(5).ToString("F2"));




        }
    }
}
