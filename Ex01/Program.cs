namespace Ex01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cofrinho cofrinho = new Cofrinho();

            Moeda moedaUmReal00 = new Moeda();
            Moeda moedaUmReal01 = new Moeda();
            cofrinho.inserirMoeda(moedaUmReal00);
            cofrinho.inserirMoeda(moedaUmReal01);

            Moeda moedaCinquntaCentavos00 = new Moeda();
            Moeda moedaCinquntaCentavos01 = new Moeda();
            moedaCinquntaCentavos00.setValor(0.50);
            moedaCinquntaCentavos01.setValor(0.50);
            cofrinho.inserirMoeda(moedaCinquntaCentavos00);
            cofrinho.inserirMoeda(moedaCinquntaCentavos01);

            Moeda moedaVinteCincoCentavos00 = new Moeda();
            Moeda moedaVinteCincoCentavos01 = new Moeda();
            moedaVinteCincoCentavos00.setValor(0.25);
            moedaVinteCincoCentavos01.setValor(0.25);
            cofrinho.inserirMoeda(moedaVinteCincoCentavos00);
            cofrinho.inserirMoeda(moedaVinteCincoCentavos01);

            Moeda moedaDezCentavos00 = new Moeda();
            Moeda moedaDezCentavos01 = new Moeda();
            moedaDezCentavos00.setValor(0.10);
            moedaDezCentavos01.setValor(0.10);
            cofrinho.inserirMoeda(moedaDezCentavos00);
            cofrinho.inserirMoeda(moedaDezCentavos01);

            Moeda moedaCincoCentavos00 = new Moeda();
            Moeda moedaCincoCentavos01 = new Moeda();
            moedaCincoCentavos00.setValor(0.05);
            moedaCincoCentavos01.setValor(0.05);
            cofrinho.inserirMoeda(moedaCincoCentavos00);
            cofrinho.inserirMoeda(moedaCincoCentavos01);

            Moeda moedaUmCentavos00 = new Moeda();
            Moeda moedaUmCentavos01 = new Moeda();
            moedaUmCentavos00.setValor(0.01);
            moedaUmCentavos01.setValor(0.01);
            cofrinho.inserirMoeda(moedaUmCentavos00);
            cofrinho.inserirMoeda(moedaUmCentavos01);

            cofrinho.imprimirRelatorio();
        }
    }
}
