Visitante visitante = new Visitante("Miguel", 1.8);

MontanhaRussa montanhaRussa = new MontanhaRussa("Sminorf", 1.5, "Sim", 50);
Carrossel carrossel = new Carrossel("Roda-Viva", 1.8, "Nao", "Carro");

MapaParque mapaParque = new MapaParque
{
    Atracoes = [],
};

Console.WriteLine(visitante.BrincarNaAtracao(carrossel));
Console.WriteLine(carrossel.Funcionar());

Console.WriteLine();

Console.WriteLine(visitante.BrincarNaAtracao(montanhaRussa));
Console.WriteLine(montanhaRussa.Funcionar());

mapaParque.ArmazenarNoMapa(montanhaRussa);
mapaParque.ArmazenarNoMapa(carrossel);

mapaParque.ImprimeMapaParque();
