namespace parque_de_diversao_poo.models;

public class Atracao
{
    private string _nome;
    private double _alturaMinima;
    public string StatusFuncionamento { get; set; }
    public bool Funcionamento { get; set; }

    public string Nome
    {
        get { return _nome; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("O Nome da atração deve ser preenchida!");

            _nome = value;
        }
    }

    public double AlturaMinima
    {
        get { return _alturaMinima; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("A altura da atração deve ser maior que zero!");

            _alturaMinima = value;
        }
    }

    public Atracao(string nome, double alturaMinima, string statusFuncionamento)
    {
        Nome = nome;
        AlturaMinima = alturaMinima;
        StatusFuncionamento = statusFuncionamento.ToLower().Trim();
    }

    public bool ValidacaoStatusFuncionamento()
    {
        if (StatusFuncionamento.Equals("sim"))
            return Funcionamento = true;

        if (StatusFuncionamento.Equals("nao"))
            return Funcionamento = false;

        throw new ArgumentException("Preencha o campo com o status de funcionamento");
    }

    public virtual string Funcionar()
    {
        return $"A altração {Nome} está funcionando";
    }
}
