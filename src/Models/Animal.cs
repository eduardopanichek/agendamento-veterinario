namespace AgendamentoVeterinario.Models;

public abstract class Animal
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public int Idade { get; private set; }
    public double Peso { get; private set; }
    public Tutor Tutor { get; private set; }

    protected Animal(int id, string nome, int idade, double peso, Tutor tutor)
    {
        if (id <= 0)
            throw new ArgumentException("O ID do animal deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do animal é obrigatório.", nameof(nome));
        if (idade < 0)
            throw new ArgumentOutOfRangeException(nameof(idade), "A idade não pode ser negativa.");
        if (peso <= 0)
            throw new ArgumentOutOfRangeException(nameof(peso), "O peso deve ser maior que zero.");

        Id = id;
        Nome = nome.Trim();
        Idade = idade;
        Peso = peso;
        Tutor = tutor ?? throw new ArgumentNullException(nameof(tutor), "O animal deve possuir um tutor.");
    }

    public abstract string ObterResumoClinico();
}