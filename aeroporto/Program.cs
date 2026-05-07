using aeroporto.Enum;
using aeroporto.Models;

List<CompanhiaAerea> companhiaAereas = [];
List<Passageiro> passageiros = [];
List<Voo> voos = [];
List<Embarque> embarques = [];

while (true)
{
    Console.Clear();
    Console.WriteLine("===== MENU AEROPORTO =====");
    Console.WriteLine("1 - Menu Passageiros");
    Console.WriteLine("2 - Menu Companhia Aérea");
    Console.WriteLine("3 - Menu Voo");
    Console.WriteLine("4 - Menu Embarque");
    Console.WriteLine("5 - Ranking ocupação por Voo");
    Console.WriteLine("6 - Histórico voo por passageiro");
    Console.WriteLine("7 - Filtrar passageiros por classe");
    Console.WriteLine("0 - Sair");

    Console.Write("Escolha a opção: ");
    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            MenuPassageiro();
            break;

        case "2":
            MenuCompanhia();
            break;

        case "3":
            MenuVoo();
            break;

        case "4":
            MenuEmbarque();
            break;

        case "5":
            RankingPorVoo();
            break;
        
        case "6":
            HistoricoVoosPorPassageiro();
            break;
        
        case "7":
            FiltrarPassageirosPorClasseNoVoo();
            break;

        case "0":
            Console.WriteLine("Saindo...");
            return;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }

    Console.WriteLine("Pressione qualquer tecla: ");
    Console.ReadKey();
}

void MenuPassageiro()
{
    while (true)
    {
        Console.WriteLine("===== MENU PASSAGEIROS =====");
        Console.WriteLine("1 - Cadastrar Passageiro");
        Console.WriteLine("2 - Editar Passageiro");
        Console.WriteLine("3 - Excluir Passageiro");
        Console.WriteLine("4 - Listar Passageiros");
        Console.WriteLine("5 - Buscar Passageiro Pelo Nome");
        Console.WriteLine("0 - Retornar ao Menu Aeroporto");


        Console.Write("Escolha a opção: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                CadastrarPassageiro();
                break;

            case "2":
                EditarPassageiro();
                break;

            case "3":
                ExcluirPassageiro();
                break;

            case "4":
                ListarPassageiros();
                break;

            case "5":
                BuscaPorNome();
                break;

            case "0":
                Console.WriteLine("Saindo...");
                return;

            default:
                Console.WriteLine("Opção inválida");
                break;
        }
    }
}

void CadastrarPassageiro()
{

    Console.Write("Digite o nome do Passageiro: ");
    string nome = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(nome))
    {
        Console.WriteLine("Nome não pode ser vazio");
        nome = Console.ReadLine();
    }

    Console.Write("\nDigite a data de nascimento (dd-MM-yyyy): ");
    DateTime dataNascimento;

    while (!DateTime.TryParse(Console.ReadLine(), out dataNascimento) || dataNascimento > DateTime.Now)
        Console.WriteLine("Data de nascimento inválida");

    Console.Write("\nDigite o CPF: ");
    string cpf = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(cpf) || cpf.Length != 11)
    {
        Console.WriteLine("cpf não pode ser vazio e deve conter 11 digitos");
        cpf = Console.ReadLine();
    }

    Console.Write("\nDigite o Número do passaporte: ");
    string passaporte = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(passaporte) || passaporte.Length != 8)
    {
        Console.WriteLine("passaporte não pode ser vazio e deve conter 8 digitos");
        passaporte = Console.ReadLine();
    }

    var temCpf = passageiros.FirstOrDefault(p => p.CPF == cpf);

    if (temCpf != null)
    {
        Console.WriteLine("CPF já cadastrado");
        return;
    }

    var temPassaporte = passageiros.FirstOrDefault(p => p.NumeroPassaporte == passaporte);

    if (temPassaporte != null)
    {
        Console.WriteLine("Passaporte já cadastrado");
        return;
    }

    Passageiro passageiro = new Passageiro(nome, dataNascimento, cpf, passaporte);
    passageiros.Add(passageiro);

    Console.WriteLine($"{passageiro} Cadastrado com sucesso!");
}

void EditarPassageiro()
{

    if (passageiros.Count == 0)
    {
        Console.WriteLine("Nenhum Passageiro cadastrado");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.Write("\nDigite o CPF do Passageiro: ");
    string cpf = Console.ReadLine();

    var passageiro = passageiros.FirstOrDefault(p => p.CPF == cpf);

    if (passageiro == null)
    {
        Console.WriteLine("Passageiro não encontrado");
        return;
    }

    Console.Write("Digite o nome do Passageiro: ");
    string novoNome = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(novoNome))
    {
        Console.WriteLine("Nome não pode ser vazio");
        novoNome = Console.ReadLine();
    }

    Console.Write("\nDigite a data de nascimento (dd-MM-yyyy): ");
    DateTime novaDataNascimento;

    while (!DateTime.TryParse(Console.ReadLine(), out novaDataNascimento) || novaDataNascimento > DateTime.Now)
        Console.WriteLine("Data de nascimento inválida");

    passageiro.AlterarCadastro(novoNome, novaDataNascimento);

    Console.WriteLine($"Dados do passageiro alterados com sucesso");
}

void ExcluirPassageiro()
{

    if (passageiros.Count == 0)
    {
        Console.WriteLine("Nenhum Passageiro cadastrado");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.Write("\nDigite o CPF do Passageiro: ");
    string cpf = Console.ReadLine();

    var passageiro = passageiros.FirstOrDefault(p => p.CPF == cpf);

    if (passageiro == null)
    {
        Console.WriteLine("Passageiro não encontrado");
        return;  
    }

    passageiros.Remove(passageiro);
    Console.WriteLine($"{passageiro.NomeCompleto} removido com sucesso");
}

void ListarPassageiros()
{
    if (passageiros.Count == 0)
    {
        Console.WriteLine("Nenhum Passageiro cadastrado");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p.ToString()));
}

void BuscaPorNome()
{
    if (passageiros.Count == 0)
    {
        Console.WriteLine("Nenhum Passageiro cadastrado");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.WriteLine("Digite parte do nome");
    string nome = Console.ReadLine();

    var resultado = passageiros.Where(p => p.NomeCompleto.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();

    if (resultado.Count == 0)
        Console.WriteLine("Nenhum passageiro encontrado com esse nome");

    resultado.ForEach(p => Console.WriteLine(p));

}

void MenuCompanhia()
{
    while (true)
    {
        Console.WriteLine("===== MENU COMPANHIA =====");
        Console.WriteLine("1 - Cadastrar Companhia");
        Console.WriteLine("2 - Editar Companhia");
        Console.WriteLine("3 - Excluir Companhia");
        Console.WriteLine("4 - Listar Companhias");
        Console.WriteLine("0 - Retornar ao Menu Aeroporto");


        Console.Write("Escolha a opção: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                CadastrarCompanhia();
                break;

            case "2":
                EditarCompanhia();
                break;

            case "3":
                ExcluirCompanhia();
                break;

            case "4":
                ListarCompanhias();
                break;

            case "0":
                Console.WriteLine("Saindo...");
                return;

            default:
                Console.WriteLine("Opção inválida");
                break;
        }
    }
}

void CadastrarCompanhia()
{
    Console.Write("Digite o Código IATA (2 dígitos): ");
    string codigo = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(codigo) || codigo.Length != 2)
    {
        Console.WriteLine("Código não pode ser vazio e deve conter apenas 2 digitos");
        codigo = Console.ReadLine();
    }

    Console.Write("Digite o nome da companhia: ");
    string nome = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(nome))
    {
        Console.WriteLine("Nome não pode ser vazio");
        nome = Console.ReadLine();
    }

    Console.Write("Digite o país de origem da companhia: ");
    string pais = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(pais))
    {
        Console.WriteLine("País não pode ser vazio");
        pais = Console.ReadLine();
    }

    var temIata = companhiaAereas.FirstOrDefault(c => c.CodigoIata == codigo);

    if (temIata != null)
    {
        Console.WriteLine("Essa companhia já foi cadastrada");
        return;
    }

    CompanhiaAerea companhia = new CompanhiaAerea(codigo, nome, pais);
    companhiaAereas.Add(companhia);
    Console.WriteLine($"{companhia} cadastrada com sucesso! ");
}

void EditarCompanhia()
{
    if (companhiaAereas.Count == 0)
    {
        Console.WriteLine("Não existem companhias cadastradas");
        return;
    }

    companhiaAereas.ForEach(c => Console.WriteLine(c));

    Console.WriteLine("Digite o código IATA da Companhia: ");
    string codigo = Console.ReadLine();

    var companhia = companhiaAereas.FirstOrDefault(c => c.CodigoIata == codigo);

    if (companhia == null)
    {
        Console.WriteLine("Companhia não encontrada");
        return;
    }

    Console.Write("Digite o novo nome da Companhia: ");
    string novoNome = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(novoNome))
    {
        Console.WriteLine("Nome não pode ser vazio");
        novoNome = Console.ReadLine();
    }

    companhia.EditarCadastro(novoNome);

    Console.WriteLine($"Nome da Companhia Aérea alterado com sucesso!");
}

void ExcluirCompanhia()
{
    if (companhiaAereas.Count == 0)
    {
        Console.WriteLine("Não existem companhias cadastradas");
        return;
    }

    companhiaAereas.ForEach(c => Console.WriteLine(c));

    Console.WriteLine("Digite o código IATA da Companhia: ");
    string codigo = Console.ReadLine();

    var companhia = companhiaAereas.FirstOrDefault(c => c.CodigoIata == codigo);

    if (companhia == null)
    {
        Console.WriteLine("Companhia não encontrada");
        return;
    }

    companhiaAereas.Remove(companhia);
    Console.WriteLine($"Companhia {companhia.Nome} Removida com sucesso!");
}

void ListarCompanhias()
{
    if (companhiaAereas.Count == 0)
    {
        Console.WriteLine("Não existem companhias cadastradas");
        return;
    }

    companhiaAereas.ForEach(c => Console.WriteLine(c));
}

void MenuVoo()
{
    while (true)
    {
        Console.WriteLine("===== MENU VOO =====");
        Console.WriteLine("1 - Cadastrar Voo");
        Console.WriteLine("2 - Alterar Status Voo");
        Console.WriteLine("3 - Alterar Dados Voo");
        Console.WriteLine("4 - Excluir Voo");
        Console.WriteLine("5 - Listar Voos");
        Console.WriteLine("0 - Retornar ao Menu Aeroporto");


        Console.Write("Escolha a opção: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                CadastrarVoo();
                break;

            case "2":
                AlterarStatusVoo();
                break;

            case "3":
                AlterarDadosVoo();
                break;

            case "4":
                ExcluirVoo();
                break;

            case "5":
                ListarVoos();
                break;

            case "0":
                Console.WriteLine("Saindo...");
                return;

            default:
                Console.WriteLine("Opção inválida");
                break;
        }
    }
}

void CadastrarVoo()
{
    if (companhiaAereas.Count == 0)
    {
        Console.WriteLine("Cadastre primeiro uma companhia aérea!");
        return;
    }

    Console.Write("Digite o Código do Voo: ");
    string codigo = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine("Código não pode ser vazio");
        codigo = Console.ReadLine();
    }

    var ValidarCodigo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (ValidarCodigo != null)
    {
        Console.WriteLine("Voo já criado");
        return;
    }

    companhiaAereas.ForEach(c => Console.WriteLine(c));

    Console.WriteLine("Digite a IATA da Companhia: ");
    var companhia = Console.ReadLine();

    var validarCompanhia = companhiaAereas.FirstOrDefault(c => c.CodigoIata == companhia);

    if (validarCompanhia == null)
    {
        Console.WriteLine("Companhia não encontrada!");
        return;
    }

    Console.Write("Digite o Aeroporto de origem do Voo: ");
    string aeroportoOrigem = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(aeroportoOrigem))
    {
        Console.WriteLine("Aeroporto não pode ser vazio");
        aeroportoOrigem = Console.ReadLine();
    }

    Console.Write("Digite o Aeroporto de destino do Voo: ");
    string aeroportoDestino = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(aeroportoDestino) || aeroportoDestino == aeroportoOrigem)
    {
        Console.WriteLine("Aeroporto não pode ser vazio e não pode ser igual ao de origem");
        aeroportoDestino = Console.ReadLine();
    }

    Console.Write("\nDigite a data e hora do voo (dd-MM-yyyy hh:mm): ");
    DateTime dataHoraVoo;

    while (!DateTime.TryParse(Console.ReadLine(), out dataHoraVoo))
        Console.WriteLine("Data e hora do voo inválidos");

    Console.Write("\nDigite a duração do voo em minutos: ");
    int duracaoVoo;

    while (!int.TryParse(Console.ReadLine(), out duracaoVoo))
        Console.WriteLine("ERRO! Digite novamente");

    StatusVooEnum status = StatusVooEnum.NoHorario;
    while (true)
    {
        Console.WriteLine("=== STATUS VOO ===");
        Console.WriteLine("1 - No horário");
        Console.WriteLine("2 - Atrasado");
        Console.WriteLine("3 - Cancelado");

        Console.Write("Escolha um status para o voo: ");
        if (!int.TryParse(Console.ReadLine(), out int statusEscolhido))
        {
            Console.WriteLine("Opção inválida");
            continue;
        }

        switch (statusEscolhido)
        {
            case 1: status = StatusVooEnum.NoHorario; break;
            case 2: status = StatusVooEnum.Atrasado; break;
            case 3: status = StatusVooEnum.Cancelado; break;
            default:
                Console.WriteLine("Opção inválida");
                continue;
        }

        break;
    }

    Voo voo = new Voo(codigo, validarCompanhia, aeroportoOrigem, aeroportoDestino, dataHoraVoo, duracaoVoo, status);
    voos.Add(voo);

    Console.WriteLine($"{voo} | registrado com sucesso");
}

void AlterarStatusVoo()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o código do voo: ");
    string codigo = Console.ReadLine();

    var voo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (voo == null)
    {
        Console.WriteLine("Voo não encontrado");
        return;
    }

    StatusVooEnum novoStatus = StatusVooEnum.NoHorario;
    while (true)
    {
        Console.WriteLine("=== STATUS VOO ===");
        Console.WriteLine("1 - No horário");
        Console.WriteLine("2 - Atrasado");
        Console.WriteLine("3 - Cancelado");

        Console.Write("Escolha um  novo status para o voo: ");
        if (!int.TryParse(Console.ReadLine(), out int statusEscolhido))
        {
            Console.WriteLine("Opção inválida");
            continue;
        }

        switch (statusEscolhido)
        {
            case 1: novoStatus = StatusVooEnum.NoHorario; break;
            case 2: novoStatus = StatusVooEnum.Atrasado; break;
            case 3: novoStatus = StatusVooEnum.Cancelado; break;
            default:
                Console.WriteLine("Opção inválida");
                continue;
        }

        break;
    }

    voo.AlterarStatusVoo(novoStatus);
    Console.WriteLine("Status do voo alterado com sucesso!");
}

void AlterarDadosVoo()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o código do voo: ");
    string codigo = Console.ReadLine();

    var voo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (voo == null)
    {
        Console.WriteLine("Voo não encontrada");
        return;
    }

    Console.Write("Digite o Aeroporto de origem do Voo: ");
    string aeroportoOrigem = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(aeroportoOrigem))
    {
        Console.WriteLine("Aeroporto não pode ser vazio");
        aeroportoOrigem = Console.ReadLine();
    }

    Console.Write("Digite o Aeroporto de destino do Voo: ");
    string aeroportoDestino = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(aeroportoDestino) || aeroportoDestino == aeroportoOrigem)
    {
        Console.WriteLine("Aeroporto não pode ser vazio e não pode ser igual ao de origem");
        aeroportoDestino = Console.ReadLine();
    }

    Console.Write("\nDigite a data e hora do voo (dd-MM-yyyy hh:mm): ");
    DateTime dataHoraVoo;

    while (!DateTime.TryParse(Console.ReadLine(), out dataHoraVoo))
        Console.WriteLine("Data e hora do voo inválidos");

    Console.Write("\nDigite a duração do voo em minutos: ");
    int duracaoVoo;

    while (!int.TryParse(Console.ReadLine(), out duracaoVoo))
        Console.WriteLine("ERRO! Digite novamente");

    voo.AlterarDadosVoo(aeroportoOrigem, aeroportoDestino, dataHoraVoo, duracaoVoo);
    Console.WriteLine("Dados do Voo alterados com sucesso!");
}

void ExcluirVoo()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o código do voo: ");
    string codigo = Console.ReadLine();

    var voo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (voo == null)
    {
        Console.WriteLine("Voo não encontrado");
        return;
    }

    voos.Remove(voo);
    Console.WriteLine("Voo Removido com sucesso: ");

}

void ListarVoos()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));
}

void MenuEmbarque()
{
    while (true)
    {
        Console.WriteLine("===== MENU EMBARQUE =====");
        Console.WriteLine("1 - Cadastrar Embarque");
        Console.WriteLine("2 - Alterar Dados Embarque");
        Console.WriteLine("3 - Excluir Embarque");
        Console.WriteLine("4 - Listar Embarques");
        Console.WriteLine("0 - Retornar ao Menu Aeroporto");


        Console.Write("Escolha a opção: ");
        string opcao = Console.ReadLine();

        switch (opcao)
        {
            case "1":
                CadastrarEmbarque();
                break;

            case "2":
                AlterarDadosEmbarque();
                break;

            case "3":
                ExcluirEmbarque();
                break;

            case "4":
                ListarEmbarques();
                break;

            case "0":
                Console.WriteLine("Saindo...");
                return;

            default:
                Console.WriteLine("Opção inválida");
                break;
        }
    }
}

void CadastrarEmbarque()
{
    if (passageiros.Count == 0)
    {
        Console.WriteLine("Cadastre primeiro um passageiro!");
        return;
    }

    if (voos.Count == 0)
    {
        Console.WriteLine("Cadastre primeiro um voo!");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.WriteLine("Digite o CPF do passageiro: ");
    var cpfPassageiro = Console.ReadLine();

    var validarPassageiro = passageiros.FirstOrDefault(p => p.CPF == cpfPassageiro);

    if (validarPassageiro == null)
    {
        Console.WriteLine("Passageiro não encontrado!");
        return;
    }

    var jaEmbarcado = embarques.FirstOrDefault(e => e.Passageiro.CPF == cpfPassageiro);

    if(jaEmbarcado != null)
    {
        Console.WriteLine("Passageiro já embarcou");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o Código do voo: ");
    var codigoVoo = Console.ReadLine();

    var validarVoo = voos.FirstOrDefault(v => v.CodigoVoo == codigoVoo);

    if (validarVoo == null)
    {
        Console.WriteLine("Voo não encontrado!");
        return;
    }

    ClasseVooEnum classeVoo = ClasseVooEnum.Economica;
    while (true)
    {
        Console.WriteLine("=== CLASSE VOO ===");
        Console.WriteLine("1 - Econômica");
        Console.WriteLine("2 - Executiva");
        Console.WriteLine("3 - Primeira classe");

        Console.Write("Escolha uma classe: ");
        if (!int.TryParse(Console.ReadLine(), out int classeEscolhida))
        {
            Console.WriteLine("Opção inválida");
            continue;
        }

        switch (classeEscolhida)
        {
            case 1: classeVoo = ClasseVooEnum.Economica; break;
            case 2: classeVoo = ClasseVooEnum.Executiva; break;
            case 3: classeVoo = ClasseVooEnum.PrimeiraClasse; break;
            default:
                Console.WriteLine("Opção inválida");
                continue;
        }

        break;
    }

    Console.WriteLine("Escolha a poltrona: ");
    string poltrona = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(poltrona))
    {
        Console.WriteLine("Poltrona não pode ser vazia");
        poltrona = Console.ReadLine();
    }

    var validarPoltrona = embarques.FirstOrDefault(e => e.Poltrona == poltrona && e.Voo.CodigoVoo == codigoVoo);

    if (validarPoltrona != null)
    {
        Console.WriteLine("Assento já ocupado, escolha outro");
        return;
    }

    Console.Write("\nDigite a data da emissão do bilhete (dd-MM-yyyy): ");
    DateTime dataEmissaoBilhete;

    while (!DateTime.TryParse(Console.ReadLine(), out dataEmissaoBilhete))
        Console.WriteLine("Data inválida");

    Embarque embarque = new Embarque(validarPassageiro, validarVoo, classeVoo, poltrona, dataEmissaoBilhete);
    embarques.Add(embarque);
    Console.WriteLine($"{embarque} criado com sucesso");
}

void AlterarDadosEmbarque()
{
    if (embarques.Count == 0)
    {
        Console.WriteLine("Nenhum embarque encontrado");
        return;
    }

    embarques.ForEach(e => Console.WriteLine(e));

    Console.WriteLine("Digite o Id do embarque: ");
    Guid id;

    while (!Guid.TryParse(Console.ReadLine(), out id))
        Console.WriteLine("Id Inválido");

    var embarque = embarques.FirstOrDefault(e => e.Id == id);

    if (embarque == null)
    {
        Console.WriteLine("Voo não encontrada");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.WriteLine("Digite o CPF do passageiro: ");
    var cpfPassageiro = Console.ReadLine();

    var validarPassageiro = passageiros.FirstOrDefault(p => p.CPF == cpfPassageiro);

    if (validarPassageiro == null)
    {
        Console.WriteLine("Passageiro não encontrado!");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o Código do voo: ");
    var codigoVoo = Console.ReadLine();

    var validarVoo = voos.FirstOrDefault(v => v.CodigoVoo == codigoVoo);

    if (validarVoo == null)
    {
        Console.WriteLine("Voo não encontrado!");
        return;
    }

    ClasseVooEnum classeVoo = ClasseVooEnum.Economica;
    while (true)
    {
        Console.WriteLine("=== CLASSE VOO ===");
        Console.WriteLine("1 - Econômica");
        Console.WriteLine("2 - Executiva");
        Console.WriteLine("3 - Primeira classe");

        Console.Write("Escolha uma classe: ");
        if (!int.TryParse(Console.ReadLine(), out int classeEscolhida))
        {
            Console.WriteLine("Opção inválida");
            continue;
        }

        switch (classeEscolhida)
        {
            case 1: classeVoo = ClasseVooEnum.Economica; break;
            case 2: classeVoo = ClasseVooEnum.Executiva; break;
            case 3: classeVoo = ClasseVooEnum.PrimeiraClasse; break;
            default:
                Console.WriteLine("Opção inválida");
                continue;
        }

        break;
    }

    Console.WriteLine("Escolha a poltrona: ");
    string poltrona = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(poltrona))
    {
        Console.WriteLine("Poltrona não pode ser vazia");
        poltrona = Console.ReadLine();
    }

    var validarPoltrona = embarques.FirstOrDefault(e => e.Poltrona == poltrona);

    if (validarPoltrona != null)
    {
        Console.WriteLine("Assento já ocupado, escolha outro");
        return;
    }

    Console.Write("\nDigite a data da emissão do bilhete (dd-MM-yyyy): ");
    DateTime dataEmissaoBilhete;

    while (!DateTime.TryParse(Console.ReadLine(), out dataEmissaoBilhete))
        Console.WriteLine("Data inválida");

    embarque.AlterarEmbarque(validarPassageiro, validarVoo, classeVoo, poltrona, dataEmissaoBilhete);
    Console.WriteLine($"dados do embarque alterado com sucesso");
}

void ExcluirEmbarque()
{
    if (embarques.Count == 0)
    {
        Console.WriteLine("Nenhum embarque encontrado");
        return;
    }

    embarques.ForEach(e => Console.WriteLine(e));

    Console.WriteLine("Digite o Id do embarque: ");
    Guid id;

    while (!Guid.TryParse(Console.ReadLine(), out id))
        Console.WriteLine("Id Inválido");

    var embarque = embarques.FirstOrDefault(e => e.Id == id);

    if (embarque == null)
    {
        Console.WriteLine("Voo não encontrada");
        return;
    }

    embarques.Remove(embarque);
    Console.WriteLine($"{embarque} excluido com sucesso!");
}

void ListarEmbarques()
{
    if (embarques.Count == 0)
    {
        Console.WriteLine("Nenhum embarque encontrado");
        return;
    }

    embarques.ForEach(e => Console.WriteLine(e));
}

void RankingPorVoo()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.WriteLine("Digite o código do voo: ");
    string codigo = Console.ReadLine();

    var voo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (voo == null)
    {
        Console.WriteLine("Voo não encontrado");
        return;
    }
 
    var ranking = embarques
        .Where(e => e.Voo.CodigoVoo == codigo)
        .GroupBy(g => g.Classe)
        .Select(g => new
        {
            Classe = g.Key,
            Total = g.Count(),
            passageiro = g.Select(e => e.Passageiro.NomeCompleto).ToList()
        })
        .OrderByDescending(x => x.Total)
        .ToList();

    Console.WriteLine($"RANKING OCUPAÇÃO: {voo.CodigoVoo}");
    Console.WriteLine($"Total Passageiros no voo: {ranking.Sum(x => x.Total)}");

    foreach (var grupo in ranking)
    {
        Console.WriteLine($"{grupo.Classe} | {grupo.Total} Passageiros");
    }
}

void HistoricoVoosPorPassageiro()
{
    if (passageiros.Count == 0)
    {
        Console.WriteLine("Nenhum passageiro cadastrado.");
        return;
    }

    passageiros.ForEach(p => Console.WriteLine(p));

    Console.Write("Digite o CPF do passageiro: ");
    string cpf = Console.ReadLine();

    var passageiro = passageiros.FirstOrDefault(p => p.CPF == cpf);

    if (passageiro == null)
    {
        Console.WriteLine("Passageiro não encontrado.");
        return;
    }

    var historico = embarques
        .Where(e => e.Passageiro.CPF == cpf)
        .OrderBy(e => e.Voo.DataHoraPartida)
        .ToList();

    if (historico.Count == 0)
    {
        Console.WriteLine($"Nenhum embarque registrado para {passageiro.NomeCompleto}.");
        return;
    }

    Console.WriteLine($"\n===== HISTÓRICO DE VOOS: {passageiro.NomeCompleto} =====");

    foreach (var embarque in historico)
    {
        Console.WriteLine(
            $"Voo: {embarque.Voo.CodigoVoo} | " +
            $"Destino: {embarque.Voo.AeroportoDestino} | " +
            $"Partida: {embarque.Voo.DataHoraPartida:dd/MM/yyyy HH:mm} | " +
            $"Classe: {embarque.Classe} | " +
            $"Status: {embarque.Voo.Status}"
        );
    }
}

void FiltrarPassageirosPorClasseNoVoo()
{
    if (voos.Count == 0)
    {
        Console.WriteLine("Nenhum voo cadastrado.");
        return;
    }

    voos.ForEach(v => Console.WriteLine(v));

    Console.Write("Digite o código do voo: ");
    string codigo = Console.ReadLine();

    var voo = voos.FirstOrDefault(v => v.CodigoVoo == codigo);

    if (voo == null)
    {
        Console.WriteLine("Voo não encontrado.");
        return;
    }

    ClasseVooEnum classeFiltro;
    while (true)
    {
        Console.WriteLine("=== ESCOLHA A CLASSE ===");
        Console.WriteLine("1 - Econômica");
        Console.WriteLine("2 - Executiva");
        Console.WriteLine("3 - Primeira Classe");

        Console.Write("Escolha uma classe: ");
        if (!int.TryParse(Console.ReadLine(), out int classeEscolhida))
        {
            Console.WriteLine("Opção inválida");
            continue;
        }

        switch (classeEscolhida)
        {
            case 1: classeFiltro = ClasseVooEnum.Economica; break;
            case 2: classeFiltro = ClasseVooEnum.Executiva; break;
            case 3: classeFiltro = ClasseVooEnum.PrimeiraClasse; break;
            default:
                Console.WriteLine("Opção inválida");
                continue;
        }

        break;
    }

    var passageirosDaClasse = embarques
        .Where(e => e.Voo.CodigoVoo == codigo && e.Classe == classeFiltro)
        .OrderBy(e => e.Passageiro.NomeCompleto)
        .ToList();

    if (passageirosDaClasse.Count == 0)
    {
        Console.WriteLine($"Nenhum passageiro na classe {classeFiltro} para o voo {codigo}.");
        return;
    }

    Console.WriteLine($"\n===== PASSAGEIROS - VOO {codigo} | CLASSE: {classeFiltro} =====");

    foreach (var embarque in passageirosDaClasse)
    {
        Console.WriteLine(
            $"Nome: {embarque.Passageiro.NomeCompleto} | " +
            $"Passaporte: {embarque.Passageiro.NumeroPassaporte} | " +
            $"Poltrona: {embarque.Poltrona}"
        );
    }
}