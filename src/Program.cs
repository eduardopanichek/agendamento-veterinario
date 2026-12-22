using System.Globalization;
using AgendamentoVeterinario.Models;

namespace AgendamentoVeterinario;

public class Program
{
    private static readonly AgendaClinica _agenda = new();
    private static int _proximoIdTutor = 1;
    private static int _proximoIdAnimal = 1;
    private static int _proximoIdVeterinario = 1;

    public static void Main(string[] args)
    {
        int perfil;

        do
        {
            perfil = OpcaoCargo();

            switch (perfil)
            {
                case 0:
                    Console.WriteLine("Aplicativo finalizado!");
                    break;
                case 1:
                    ExecutarFluxoRecepcionista();
                    break;
                case 2:
                    ExecutarFluxoVeterinario();
                    break;
            }
        } while (perfil != 0);
    }

    private static void ExecutarFluxoRecepcionista()
    {
        int opcao;

        do
        {
            opcao = MenuRecepcionista();

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Retornando à seleção de perfil...");
                    break;
                case 1:
                    CadastrarTutor();
                    break;
                case 2:
                    CadastrarAnimal();
                    break;
                case 3:
                    CadastrarVeterinario();
                    break;
                case 4:
                    ExecutarSubmenuAgendamentos();
                    break;
            }
        } while (opcao != 0);
    }

    private static void ExecutarSubmenuAgendamentos()
    {
        int opcao;

        do
        {
            opcao = MenuAgendamentosRecepcionista();

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Retornando para o menu da recepção...");
                    break;
                case 1:
                    AgendarConsulta();
                    break;
                case 2:
                    CancelarConsulta();
                    break;
                case 3:
                    ConsultarAgendasRecepcionista();
                    break;
            }
        } while (opcao != 0);
    }

    private static void ExecutarFluxoVeterinario()
    {
        Veterinario? vetLogado = SelecionarVeterinario();
        if (vetLogado is null)
            return;

        Console.WriteLine($"\nAcesso autenticado: Dr(a). {vetLogado.Nome} (CRMV: {vetLogado.Crmv})");

        int opcao;

        do
        {
            opcao = MenuVeterinario();

            switch (opcao)
            {
                case 0:
                    Console.WriteLine("Retornando à seleção de perfil...");
                    break;
                case 1:
                    ConsultarAgendaVeterinario(vetLogado);
                    break;
                case 2:
                    RealizarAtendimento(vetLogado);
                    break;
            }
        } while (opcao != 0);
    }

    private static void CadastrarTutor()
    {
        try
        {
            Console.WriteLine("\n--- Cadastrar Tutor ---");
            string nome = LerTexto("Nome: ");
            string cpf = LerTexto("CPF: ");
            string telefone = LerTexto("Telefone: ");

            var tutor = new Tutor(_proximoIdTutor, nome, cpf, telefone);
            _agenda.CadastrarTutor(tutor);
            _proximoIdTutor++;

            Console.WriteLine($"Tutor '{tutor.Nome}' cadastrado com sucesso! (ID: {tutor.Id})");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"Erro ao cadastrar tutor: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static void CadastrarAnimal()
    {
        try
        {
            Console.WriteLine("\n--- Cadastrar Animal ---");

            if (_agenda.Tutores.Count == 0)
            {
                Console.WriteLine("Cadastre ao menos um tutor antes de cadastrar um animal.");
                return;
            }

            Tutor? tutor = SelecionarTutor();
            if (tutor is null)
                return;

            Console.WriteLine("Tipo de animal: 1 = Cão | 2 = Gato");
            int tipo = LerInteiro("Escolha o tipo: ");

            string nome = LerTexto("Nome do animal: ");
            int idade = LerInteiro("Idade (anos): ");
            double peso = LerDouble("Peso (kg): ");
            string raca = LerTexto("Raça: ");

            Animal animal;

            if (tipo == 1)
            {
                string porte = LerTexto("Porte (Pequeno/Médio/Grande): ");
                animal = new Cao(_proximoIdAnimal, nome, idade, peso, tutor, raca, porte);
            }
            else if (tipo == 2)
            {
                string respostaRua = LerTexto("Possui acesso à rua? (S/N): ");
                bool acessoRua = respostaRua.Equals("S", StringComparison.OrdinalIgnoreCase);
                animal = new Gato(_proximoIdAnimal, nome, idade, peso, tutor, raca, acessoRua);
            }
            else
            {
                Console.WriteLine("Tipo de animal inválido.");
                return;
            }

            _agenda.CadastrarAnimal(animal);
            _proximoIdAnimal++;

            Console.WriteLine($"Animal cadastrado com sucesso! (ID: {animal.Id})");
            Console.WriteLine($"Resumo: {animal.ObterResumoClinico()}");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException)
        {
            Console.WriteLine($"Erro ao cadastrar animal: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static void CadastrarVeterinario()
    {
        try
        {
            Console.WriteLine("\n--- Cadastrar Veterinário ---");
            string nome = LerTexto("Nome: ");
            string crmv = LerTexto("CRMV: ");
            string especialidade = LerTexto("Especialidade: ");

            var vet = new Veterinario(_proximoIdVeterinario, nome, crmv, especialidade);
            _agenda.CadastrarVeterinario(vet);
            _proximoIdVeterinario++;

            Console.WriteLine($"Veterinário '{vet.Nome}' cadastrado com sucesso! (ID: {vet.Id})");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            Console.WriteLine($"Erro ao cadastrar veterinário: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static void AgendarConsulta()
    {
        try
        {
            Console.WriteLine("\n--- Agendar Consulta ---");

            if (_agenda.Animais.Count == 0 || _agenda.Veterinarios.Count == 0)
            {
                Console.WriteLine("É necessário ter ao menos um animal e um veterinário cadastrados.");
                return;
            }

            Animal? animal = SelecionarAnimal();
            if (animal is null)
                return;

            Veterinario? vet = SelecionarVeterinario();
            if (vet is null)
                return;

            DateTime dataHora = LerDataHora("Data e hora (dd/MM/yyyy HH:mm): ");

            Consulta consulta = _agenda.AgendarConsulta(animal, vet, dataHora);

            Console.WriteLine($"\nConsulta agendada com sucesso!");
            Console.WriteLine($"ID: {consulta.Id} | Início: {consulta.DataHoraInicio:dd/MM/yyyy HH:mm} | Término: {consulta.ObterDataHoraFim():HH:mm}");
            Console.WriteLine($"Paciente: {consulta.Animal.ObterResumoClinico()}");
            Console.WriteLine($"Veterinário: {consulta.Veterinario.Nome} | Situação: {consulta.Situacao}");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException)
        {
            Console.WriteLine($"Não foi possível agendar a consulta: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static void CancelarConsulta()
    {
        try
        {
            Console.WriteLine("\n--- Cancelar Consulta ---");
            int consultaId = LerInteiro("Digite o ID da consulta a cancelar: ");

            _agenda.CancelarConsulta(consultaId);
            Console.WriteLine($"Consulta #{consultaId} cancelada com sucesso.");
        }
        catch (Exception ex) when (ex is KeyNotFoundException or InvalidOperationException or FormatException)
        {
            Console.WriteLine($"Não foi possível cancelar a consulta: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static void ConsultarAgendasRecepcionista()
    {
        try
        {
            Console.WriteLine("\n--- Consultar Agendas do Dia ---");
            DateTime data = LerDataOuHoje("Data (dd/MM/yyyy) ou Enter para hoje: ");

            List<Consulta> consultas = _agenda.ConsultarAgendaDoDia(data);
            ExibirConsultas(consultas, $"Agenda Geral - {data:dd/MM/yyyy}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Data inválida: {ex.Message}");
        }
    }

    private static void ConsultarAgendaVeterinario(Veterinario vetLogado)
    {
        try
        {
            Console.WriteLine("\n--- Minha Agenda do Dia ---");
            DateTime data = LerDataOuHoje("Data (dd/MM/yyyy) ou Enter para hoje: ");

            List<Consulta> consultas = _agenda.ConsultarAgendaVeterinario(vetLogado, data);
            ExibirConsultas(consultas, $"Agenda de Dr(a). {vetLogado.Nome} - {data:dd/MM/yyyy}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Data inválida: {ex.Message}");
        }
    }

    private static void RealizarAtendimento(Veterinario vetLogado)
    {
        try
        {
            Console.WriteLine("\n--- Realizar Atendimento ---");
            DateTime data = LerDataOuHoje("Data da consulta (dd/MM/yyyy) ou Enter para hoje: ");

            List<Consulta> agendadas = _agenda
                .ConsultarAgendaVeterinario(vetLogado, data)
                .Where(c => c.Situacao == SituacaoConsulta.Agendada)
                .ToList();

            if (agendadas.Count == 0)
            {
                Console.WriteLine("Nenhuma consulta agendada encontrada para esta data.");
                return;
            }

            ExibirConsultas(agendadas, "Consultas Agendadas Disponíveis");

            int consultaId = LerInteiro("Digite o ID da consulta a concluir: ");
            Consulta? consulta = agendadas.FirstOrDefault(c => c.Id == consultaId);

            if (consulta is null)
            {
                Console.WriteLine("Consulta não encontrada na sua lista de agendamentos desta data.");
                return;
            }

            string observacoes = LerTexto("Registre as observações do atendimento: ");
            vetLogado.RealizarAtendimento(consulta, observacoes);

            Console.WriteLine($"Consulta #{consulta.Id} marcada como '{consulta.Situacao}' com sucesso!");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException or FormatException)
        {
            Console.WriteLine($"Não foi possível concluir o atendimento: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }

    private static Tutor? SelecionarTutor()
    {
        Console.WriteLine("\nTutores cadastrados:");
        foreach (Tutor t in _agenda.Tutores)
            Console.WriteLine($"  [{t.Id}] {t.Nome} (CPF: {t.Cpf})");

        int id = LerInteiro("Digite o ID do tutor: ");
        Tutor? tutor = _agenda.Tutores.FirstOrDefault(t => t.Id == id);

        if (tutor is null)
            Console.WriteLine("Tutor não encontrado.");

        return tutor;
    }

    private static Animal? SelecionarAnimal()
    {
        Console.WriteLine("\nAnimais cadastrados:");
        foreach (Animal a in _agenda.Animais)
            Console.WriteLine($"  [{a.Id}] {a.ObterResumoClinico()}");

        int id = LerInteiro("Digite o ID do animal: ");
        Animal? animal = _agenda.Animais.FirstOrDefault(a => a.Id == id);

        if (animal is null)
            Console.WriteLine("Animal não encontrado.");

        return animal;
    }

    private static Veterinario? SelecionarVeterinario()
    {
        if (_agenda.Veterinarios.Count == 0)
        {
            Console.WriteLine("Nenhum veterinário cadastrado no sistema.");
            return null;
        }

        Console.WriteLine("\nVeterinários cadastrados:");
        foreach (Veterinario v in _agenda.Veterinarios)
            Console.WriteLine($"  [{v.Id}] {v.Nome} | CRMV: {v.Crmv} | {v.Especialidade}");

        int id = LerInteiro("Digite o ID do veterinário: ");
        Veterinario? vet = _agenda.Veterinarios.FirstOrDefault(v => v.Id == id);

        if (vet is null)
            Console.WriteLine("Veterinário não encontrado.");

        return vet;
    }

    private static void ExibirConsultas(List<Consulta> consultas, string titulo)
    {
        Console.WriteLine($"\n==== {titulo} ====");

        if (consultas.Count == 0)
        {
            Console.WriteLine("Nenhuma consulta encontrada.");
            return;
        }

        foreach (Consulta c in consultas)
        {
            Console.WriteLine($"ID: {c.Id} | {c.DataHoraInicio:HH:mm} - {c.ObterDataHoraFim():HH:mm} | Situação: {c.Situacao}");
            Console.WriteLine($"  Veterinário: {c.Veterinario.Nome}");
            Console.WriteLine($"  Paciente: {c.Animal.ObterResumoClinico()}");
            if (!string.IsNullOrWhiteSpace(c.Observacoes))
                Console.WriteLine($"  Observações: {c.Observacoes}");
            Console.WriteLine(new string('-', 50));
        }
    }

    private static string LerTexto(string rotulo)
    {
        Console.Write(rotulo);
        return Console.ReadLine() ?? string.Empty;
    }

    private static int LerInteiro(string rotulo)
    {
        Console.Write(rotulo);
        string entrada = Console.ReadLine() ?? string.Empty;
        if (!int.TryParse(entrada, out int valor))
            throw new FormatException("Digite um número inteiro válido.");
        return valor;
    }

    private static double LerDouble(string rotulo)
    {
        Console.Write(rotulo);
        string entrada = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
        if (!double.TryParse(entrada, NumberStyles.Any, CultureInfo.InvariantCulture, out double valor))
            throw new FormatException("Digite um número decimal válido.");
        return valor;
    }

    private static DateTime LerDataHora(string rotulo)
    {
        Console.Write(rotulo);
        string entrada = Console.ReadLine() ?? string.Empty;
        if (!DateTime.TryParseExact(entrada, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dataHora))
            throw new FormatException("Formato inválido. Use dd/MM/yyyy HH:mm (ex: 23/12/2026 09:30).");
        return dataHora;
    }

    private static DateTime LerDataOuHoje(string rotulo)
    {
        Console.Write(rotulo);
        string entrada = (Console.ReadLine() ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(entrada))
            return DateTime.Today;

        if (!DateTime.TryParseExact(entrada, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
            throw new FormatException("Formato inválido. Use dd/MM/yyyy.");
        return data;
    }

    private static int OpcaoCargo()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n==== SISTEMA CLÍNICA VETERINÁRIA ====");
            Console.WriteLine("0 = Sair");
            Console.WriteLine("1 = Recepcionista");
            Console.WriteLine("2 = Veterinário");
            Console.Write("Digite uma opção: ");

            string entrada = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("Entrada inválida! Digite um número.");
                opcao = -1;
            }
            else if (opcao < 0 || opcao > 2)
            {
                Console.WriteLine("Opção inexistente! Tente novamente.");
            }
        } while (opcao < 0 || opcao > 2);

        return opcao;
    }

    private static int MenuRecepcionista()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n==== MENU RECEPCIONISTA ====");
            Console.WriteLine("0 = Voltar");
            Console.WriteLine("1 = Cadastrar Tutor");
            Console.WriteLine("2 = Cadastrar Animal");
            Console.WriteLine("3 = Cadastrar Veterinário");
            Console.WriteLine("4 = Menu de Agendamentos");
            Console.Write("Escolha uma opção: ");

            string entrada = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("Entrada inválida! Digite um número.");
                opcao = -1;
            }
            else if (opcao < 0 || opcao > 4)
            {
                Console.WriteLine("Opção inexistente! Tente novamente.");
            }
        } while (opcao < 0 || opcao > 4);

        return opcao;
    }

    private static int MenuAgendamentosRecepcionista()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n==== MENU DE AGENDAMENTOS ====");
            Console.WriteLine("0 = Voltar");
            Console.WriteLine("1 = Agendar consulta");
            Console.WriteLine("2 = Cancelar consulta");
            Console.WriteLine("3 = Consultar agendas");
            Console.Write("Digite uma opção: ");

            string entrada = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("Entrada inválida! Digite um número.");
                opcao = -1;
            }
            else if (opcao < 0 || opcao > 3)
            {
                Console.WriteLine("Opção inexistente! Tente novamente.");
            }
        } while (opcao < 0 || opcao > 3);

        return opcao;
    }

    private static int MenuVeterinario()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n==== MENU VETERINÁRIO ====");
            Console.WriteLine("0 = Voltar");
            Console.WriteLine("1 = Consultar agenda do dia");
            Console.WriteLine("2 = Realizar atendimento");
            Console.Write("Digite uma opção: ");

            string entrada = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(entrada, out opcao))
            {
                Console.WriteLine("Entrada inválida! Digite um número.");
                opcao = -1;
            }
            else if (opcao < 0 || opcao > 2)
            {
                Console.WriteLine("Opção inexistente! Tente novamente.");
            }
        } while (opcao < 0 || opcao > 2);

        return opcao;
    }
}
