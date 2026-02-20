using parque_de_diversao_poo.models;

public class Carrossel : Atracao
{
    public string Tema { get; private set; }

    public Carrossel(string nome, double alturaMinima, string statusFuncionamento, string tema) : base(nome, alturaMinima, statusFuncionamento)
    {
        Tema = tema;
    }

    public override string Funcionar()
    {
        return $"O {Nome} está girando suavemente com o tema de {Tema}";
    }

}
