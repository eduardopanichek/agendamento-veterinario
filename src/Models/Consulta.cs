namespace AgendamentoVeterinario.Models;

public class Consulta
{
    public const int DuracaoPadraoMinutos = 30; // RN01

    public int Id { get; private set; }
    public DateTime DataHoraInicio { get; private set; }
    public int DuracaoMinutos { get; private set; }
    public SituacaoConsulta Situacao { get; private set; }
    public string Observacoes { get; private set; }
    public Animal Animal { get; private set; }
    public Veterinario Veterinario { get; private set; }

    public Consulta(int id, DateTime dataHoraInicio, Animal animal, Veterinario veterinario)
    {
        if (id <= 0)
            throw new ArgumentException("O ID da consulta deve ser maior que zero.", nameof(id));

        Id = id;
        DataHoraInicio = dataHoraInicio;
        DuracaoMinutos = DuracaoPadraoMinutos;
        Situacao = SituacaoConsulta.Agendada;
        Observacoes = string.Empty;
        Animal = animal ?? throw new ArgumentNullException(nameof(animal));
        Veterinario = veterinario ?? throw new ArgumentNullException(nameof(veterinario));
    }

    public DateTime ObterDataHoraFim()
    {
        return DataHoraInicio.AddMinutes(DuracaoMinutos);
    }

    public void Cancelar()
    {
        // RN04: só pode cancelar se ainda estiver agendada
        if (Situacao != SituacaoConsulta.Agendada)
            throw new InvalidOperationException($"Não é possível cancelar uma consulta com situação '{Situacao}'.");

        Situacao = SituacaoConsulta.Cancelada;
    }

    public void MarcarComoRealizada(Veterinario vet, string observacoes)
    {
        if (vet is null)
            throw new ArgumentNullException(nameof(vet));

        // RN10: apenas o veterinário responsável pela consulta
        if (vet.Id != Veterinario.Id)
            throw new UnauthorizedAccessException("Apenas o veterinário responsável pode concluir esta consulta.");

        // RN10: somente consultas agendadas podem ser marcadas como realizadas
        if (Situacao != SituacaoConsulta.Agendada)
            throw new InvalidOperationException($"Não é possível realizar uma consulta com situação '{Situacao}'.");

        // RN11: o veterinário deve registrar observações
        if (string.IsNullOrWhiteSpace(observacoes))
            throw new ArgumentException("É obrigatório registrar observações sobre a consulta.", nameof(observacoes));

        Observacoes = observacoes.Trim();
        Situacao = SituacaoConsulta.Realizada;
    }
}