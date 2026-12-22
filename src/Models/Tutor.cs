namespace AgendamentoVeterinario.Models;

public class Tutor
{
    private readonly List<Animal> _animais = new();

    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Cpf { get; private set; }
    public string Telefone { get; private set; }

    public Tutor(int id, string nome, string cpf, string telefone)
    {
        if (id <= 0)
            throw new ArgumentException("O ID do tutor deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do tutor é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("O CPF do tutor é obrigatório.", nameof(cpf));
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException("O telefone do tutor é obrigatório.", nameof(telefone));

        Id = id;
        Nome = nome.Trim();
        Cpf = cpf.Trim();
        Telefone = telefone.Trim();
    }

    public void AdicionarAnimal(Animal animal)
    {
        if (animal is null)
            throw new ArgumentNullException(nameof(animal));

        if (_animais.Any(a => a.Id == animal.Id))
            throw new InvalidOperationException("Este animal já está vinculado ao tutor.");

        _animais.Add(animal);
    }

    public List<Animal> ListarAnimais()
    {
        return new List<Animal>(_animais);
    }
}