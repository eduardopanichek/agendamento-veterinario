namespace AgendamentoVeterinario.Models;

public class Cao : Animal
{
    public string Raca { get; private set; }
    public string Porte { get; private set; }

    public Cao(int id, string nome, int idade, double peso, Tutor tutor, string raca, string porte)
        : base(id, nome, idade, peso, tutor)
    {
        if (string.IsNullOrWhiteSpace(raca))
            throw new ArgumentException("A raça do cão é obrigatória.", nameof(raca));
        if (string.IsNullOrWhiteSpace(porte))
            throw new ArgumentException("O porte do cão é obrigatório.", nameof(porte));

        Raca = raca.Trim();
        Porte = porte.Trim();
    }

    public override string ObterResumoClinico()
    {
        return $"Cão | Nome: {Nome} | Raça: {Raca} | Porte: {Porte} | Idade: {Idade} ano(s) | Peso: {Peso:F1} kg | Tutor: {Tutor.Nome}";
    }
}