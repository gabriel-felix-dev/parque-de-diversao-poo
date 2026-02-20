using parque_de_diversao_poo.models;

public class Visitante
{
    public string Nome { get; private set; }
    public double Altura { get; private set; }

    public Visitante(string nome, double altura)
    {
        Nome = nome;
        Altura = altura;
    }

    public string BrincarNaAtracao(Atracao atracao)
    {
        if (Altura < atracao.AlturaMinima)
            return $"{Nome} não pode brincar porque tem a altura abaixo do mínimo";

        return $"Liberado para brincar na atração {atracao} - {atracao.Nome}";
    }

}
