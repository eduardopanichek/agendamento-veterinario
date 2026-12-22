namespace AgendamentoVeterinario.Models;

public class AgendaClinica
{
    private readonly List<Tutor> _tutores = new();
    private readonly List<Animal> _animais = new();
    private readonly List<Veterinario> _veterinarios = new();
    private readonly List<Consulta> _consultas = new();
    private int _proximoIdConsulta = 1;

    public IReadOnlyList<Tutor> Tutores => _tutores.AsReadOnly();
    public IReadOnlyList<Animal> Animais => _animais.AsReadOnly();
    public IReadOnlyList<Veterinario> Veterinarios => _veterinarios.AsReadOnly();

    public void CadastrarTutor(Tutor tutor)
    {
        if (tutor is null)
            throw new ArgumentNullException(nameof(tutor));

        if (_tutores.Any(t => t.Id == tutor.Id || t.Cpf == tutor.Cpf))
            throw new InvalidOperationException("Já existe um tutor cadastrado com este ID ou CPF.");

        _tutores.Add(tutor);
    }

    public void CadastrarAnimal(Animal animal)
    {
        if (animal is null)
            throw new ArgumentNullException(nameof(animal));

        if (!_tutores.Any(t => t.Id == animal.Tutor.Id))
            throw new InvalidOperationException("O tutor informado não está cadastrado na clínica.");

        if (_animais.Any(a => a.Id == animal.Id))
            throw new InvalidOperationException("Já existe um animal cadastrado com este ID.");

        _animais.Add(animal);
        animal.Tutor.AdicionarAnimal(animal);
    }

    public void CadastrarVeterinario(Veterinario vet)
    {
        if (vet is null)
            throw new ArgumentNullException(nameof(vet));

        if (_veterinarios.Any(v => v.Id == vet.Id || v.Crmv == vet.Crmv))
            throw new InvalidOperationException("Já existe um veterinário cadastrado com este ID ou CRMV.");

        _veterinarios.Add(vet);
    }

    public Consulta AgendarConsulta(Animal animal, Veterinario vet, DateTime dataHora)
    {
        if (animal is null)
            throw new ArgumentNullException(nameof(animal));
        if (vet is null)
            throw new ArgumentNullException(nameof(vet));

        // RN09: não permitir datas passadas
        if (dataHora <= DateTime.Now)
            throw new InvalidOperationException("Não é possível agendar consultas para datas ou horários que já passaram.");

        // RN02 e RN13: segunda a sexta, 08:00–11:30 e 13:30–17:30
        if (!ValidarHorarioFuncionamento(dataHora))
            throw new InvalidOperationException("Horário fora do expediente. Agendamentos permitidos de segunda a sexta, das 08h00 às 11h30 e das 13h30 às 17h30.");

        // RN05: não sobrepor horários do mesmo veterinário
        if (ExisteConflitoHorario(vet, dataHora))
            throw new InvalidOperationException($"O veterinário {vet.Nome} já possui uma consulta nesse horário.");

        var consulta = new Consulta(_proximoIdConsulta++, dataHora, animal, vet);
        _consultas.Add(consulta);
        return consulta;
    }

    public void CancelarConsulta(int consultaId)
    {
        var consulta = _consultas.FirstOrDefault(c => c.Id == consultaId)
            ?? throw new KeyNotFoundException($"Consulta com ID {consultaId} não encontrada.");

        consulta.Cancelar();
    }

    public List<Consulta> ConsultarAgendaDoDia(DateTime data)
    {
        // RN12: recepcionista consulta todas as agendas do dia
        return _consultas
            .Where(c => c.DataHoraInicio.Date == data.Date)
            .OrderBy(c => c.DataHoraInicio)
            .ToList();
    }

    public List<Consulta> ConsultarAgendaVeterinario(Veterinario vet, DateTime data)
    {
        if (vet is null)
            throw new ArgumentNullException(nameof(vet));

        // RN08: veterinário consulta apenas a própria agenda do dia
        return _consultas
            .Where(c => c.Veterinario.Id == vet.Id && c.DataHoraInicio.Date == data.Date)
            .OrderBy(c => c.DataHoraInicio)
            .ToList();
    }

    private bool ValidarHorarioFuncionamento(DateTime dataHora)
    {
        if (dataHora.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return false;

        TimeSpan horario = dataHora.TimeOfDay;

        bool periodoMatutino = horario >= new TimeSpan(8, 0, 0) && horario <= new TimeSpan(11, 30, 0);
        bool periodoVespertino = horario >= new TimeSpan(13, 30, 0) && horario <= new TimeSpan(17, 30, 0);

        return periodoMatutino || periodoVespertino;
    }

    private bool ExisteConflitoHorario(Veterinario vet, DateTime dataHoraInicio)
    {
        DateTime novoFim = dataHoraInicio.AddMinutes(Consulta.DuracaoPadraoMinutos);

        return _consultas.Any(c =>
            c.Veterinario.Id == vet.Id &&
            c.Situacao != SituacaoConsulta.Cancelada &&
            dataHoraInicio < c.ObterDataHoraFim() &&
            novoFim > c.DataHoraInicio);
    }
}