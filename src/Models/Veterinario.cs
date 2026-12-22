namespace AgendamentoVeterinario.Models;

public class Veterinario
{
    public int Id { get; private set; }
    public string Nome { get; private set; }
    public string Crmv { get; private set; }
    public string Especialidade { get; private set; }

    public Veterinario(int id, string nome, string crmv, string especialidade)
    {
        if (id <= 0)
            throw new ArgumentException("O ID do veterinário deve ser maior que zero.", nameof(id));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do veterinário é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(crmv))
            throw new ArgumentException("O CRMV é obrigatório.", nameof(crmv));
        if (string.IsNullOrWhiteSpace(especialidade))
            throw new ArgumentException("A especialidade é obrigatória.", nameof(especialidade));

        Id = id;
        Nome = nome.Trim();
        Crmv = crmv.Trim();
        Especialidade = especialidade.Trim();
    }

    public void RealizarAtendimento(Consulta consulta, string observacoes)
    {
        if (consulta is null)
            throw new ArgumentNullException(nameof(consulta));

        consulta.MarcarComoRealizada(this, observacoes);
    }
}