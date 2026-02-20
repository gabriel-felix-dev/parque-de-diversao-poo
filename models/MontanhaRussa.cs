using parque_de_diversao_poo.models;

public class MontanhaRussa : Atracao
{
    public double VelocidadeMaxima { get; private set; }

    public MontanhaRussa(string nome, double alturaMinima, string statusFuncionamento, double velocidadeMaxima) : base(nome, alturaMinima, statusFuncionamento)
    {
        VelocidadeMaxima = velocidadeMaxima;
    }

    public override string Funcionar()
    {
        return $"{Nome} subindo e descendo a {VelocidadeMaxima} km/h!";
    }
}
