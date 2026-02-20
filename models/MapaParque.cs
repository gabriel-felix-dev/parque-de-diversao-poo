using parque_de_diversao_poo.models;

public class MapaParque
{
    public List<Atracao> Atracoes { get; set; }

    public void ArmazenarNoMapa(Atracao atracao)
    {
        Atracoes.Add(atracao);
    }

    public void ImprimeMapaParque()
    {
        Console.WriteLine($"\nMapa do parque: \n");
        foreach (Atracao atracao in Atracoes)
        {
            if (atracao is Carrossel carrossel)
                Console.WriteLine($"Nome da atração: {carrossel.Nome} | Altura mínima: {carrossel.AlturaMinima} | Atração funcionando? {(carrossel.ValidacaoStatusFuncionamento() ? "Sim" : "Nao")}");

            if (atracao is MontanhaRussa montanhaRussa)
                Console.WriteLine($"Nome da atração: {montanhaRussa.Nome} | Altura mínima: {montanhaRussa.AlturaMinima} | Atração funcionando? {(montanhaRussa.ValidacaoStatusFuncionamento() ? "Sim" : "Nao")}");
        }
    }

}
