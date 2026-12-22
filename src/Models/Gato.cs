namespace AgendamentoVeterinario.Models;

public class Gato : Animal
{
    public string Raca { get; private set; }
    public bool AcessoRua { get; private set; }

    public Gato(int id, string nome, int idade, double peso, Tutor tutor, string raca, bool acessoRua)
        : base(id, nome, idade, peso, tutor)
    {
        if (string.IsNullOrWhiteSpace(raca))
            throw new ArgumentException("A raça do gato é obrigatória.", nameof(raca));

        Raca = raca.Trim();
        AcessoRua = acessoRua;
    }

    public override string ObterResumoClinico()
    {
        string rua = AcessoRua ? "Sim" : "Não";
        return $"Gato | Nome: {Nome} | Raça: {Raca} | Acesso à rua: {rua} | Idade: {Idade} ano(s) | Peso: {Peso:F1} kg | Tutor: {Tutor.Nome}";
    }
}