using System;
using System.Collections.Generic;
using System.Linq;

public class Doente
{
    public string Nome { get; set; }
    public int NumeroUtente { get; set; }
    public string Zona { get; set; }
    public DateTime DataAdmissao { get; set; }
    public string Tipologia { get; set; }
    public string UnidadeDestino { get; set; }

    public void ImprimirInformacoes()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Número de Utente: {NumeroUtente}");
        Console.WriteLine($"Zona: {Zona}");
        Console.WriteLine($"Data de Admissão: {DataAdmissao:dd/MM/yyyy HH:mm:ss}");
        Console.WriteLine($"Tipologia: {Tipologia}");
        Console.WriteLine($"Unidade Destino: {(UnidadeDestino ?? "Aguardo de admissão")}");
        Console.WriteLine("\n");
    }
}

public class UnidadeSaude
{
    public string Nome { get; set; }
    public string Zona { get; set; }
    public int CamasDisponiveis { get; set; }

}

public class Program
{
    private static List<Doente> filaDeEspera = new List<Doente>();
    private static List<Doente> doentesAdmitidos = new List<Doente>();
    private static List<UnidadeSaude> unidadesSaude = new List<UnidadeSaude>
    {
        new UnidadeSaude { Nome = "Unidade Norte", Zona = "Norte", CamasDisponiveis = 2 },
        new UnidadeSaude { Nome = "Unidade Centro", Zona = "Centro", CamasDisponiveis = 1 },
        new UnidadeSaude { Nome = "Unidade Sul", Zona = "Sul", CamasDisponiveis = 2 }
    };

    public static void Main(string[] args)
    {
        // Menu Principal
        int opcao;
        do
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Inserir Doente na Fila de Espera");
            Console.WriteLine("2. Processar Fila de Espera");
            Console.WriteLine("3. Consultar Fila de Espera");
            Console.WriteLine("4. Consultar Doentes Admitidos");
            Console.WriteLine("5. Atualizar Dados de Doentes Admitidos");
            Console.WriteLine("6. Registrar Alta de Doente");
            Console.WriteLine("7. Consultar Número de Camas Disponíveis");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opcao Invalida!!");
            }

            switch (opcao)
            {
                case 1:
                    InserirDoenteNaFila();
                    break;
                case 2:
                    ProcessarFilaDeEspera();
                    break;
                case 3:
                    ConsultarFilaDeEspera();
                    break;
                case 4:
                    ConsultarDoentesAdmitidos();
                    break;
                case 5:
                    AtualizarDadosDoenteAdmitido();
                    break;
                case 6:
                    RegistrarAltaDoente();
                    break;
                case 7:
                    ConsultarCamasDisponiveis();
                    break;
                case 0:
                    Console.WriteLine("A Sair...");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    private static void InserirDoenteNaFila()
    {
        Console.Clear();
        Doente doente = new Doente();

        Console.Write("Nome: ");
        doente.Nome = Console.ReadLine();

        // Garantir número de utente único
        bool numeroExistente = true;
        while (numeroExistente)
        {
            Console.Write("Número de Utente: ");
            doente.NumeroUtente = int.Parse(Console.ReadLine());

            numeroExistente = filaDeEspera.Any(d => d.NumeroUtente == doente.NumeroUtente) ||
                              doentesAdmitidos.Any(d => d.NumeroUtente == doente.NumeroUtente);

            if (numeroExistente)
            {
                Console.WriteLine("Erro: Este número de utente já existe no sistema. Tente outro.");
            }
        }

        // Escolher a zona
        bool zonaValida = false;
        while (!zonaValida)
        {
            Console.WriteLine("Zona:");
            Console.WriteLine("1. Norte");
            Console.WriteLine("2. Centro");
            Console.WriteLine("3. Sul");
            Console.Write("Escolha uma opção: ");
            int opcaoZona = int.Parse(Console.ReadLine());

            switch (opcaoZona)
            {
                case 1:
                    doente.Zona = "Norte";
                    zonaValida = true;
                    break;
                case 2:
                    doente.Zona = "Centro";
                    zonaValida = true;
                    break;
                case 3:
                    doente.Zona = "Sul";
                    zonaValida = true;
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }

        // Escolher a tipologia
        bool tipologiaValida = false;
        while (!tipologiaValida)
        {
            Console.WriteLine("Selecione a Tipologia:");
            Console.WriteLine("1. Unidades de Convalescença");
            Console.WriteLine("2. Unidades de Média Duração e Reabilitação");
            Console.WriteLine("3. Unidades de Longa Duração e Manutenção");
            Console.WriteLine("4. Equipas de Cuidados Continuados Integrados");
            Console.Write("Escolha uma opção: ");
            int opcaoTipologia = int.Parse(Console.ReadLine());

            switch (opcaoTipologia)
            {
                case 1:
                    doente.Tipologia = "Unidades de Convalescença";
                    tipologiaValida = true;
                    break;
                case 2:
                    doente.Tipologia = "Unidades de Média Duração e Reabilitação";
                    tipologiaValida = true;
                    break;
                case 3:
                    doente.Tipologia = "Unidades de Longa Duração e Manutenção";
                    tipologiaValida = true;
                    break;
                case 4:
                    doente.Tipologia = "Equipas de Cuidados Continuados Integrados";
                    tipologiaValida = true;
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente Novamente.");
                    break;
            }

            doente.DataAdmissao = DateTime.Now;
            filaDeEspera.Add(doente);
            Console.Clear();
            Console.WriteLine($"Doente {doente.Nome} adicionado à fila de espera com sucesso!");
        }
    }

    //Metodo para Processar a fila de espera
    private static void ProcessarFilaDeEspera()
    {
        Console.Clear();
        if (filaDeEspera.Count == 0)
        {
            Console.WriteLine("A fila de espera está vazia.");
            return;
        }

        foreach (var doente in filaDeEspera.ToList())
        {
            var unidadeDestino = unidadesSaude
                .Where(u => u.Zona == doente.Zona && u.CamasDisponiveis > 0)
                .FirstOrDefault();

            if (unidadeDestino != null)
            {
                doente.UnidadeDestino = unidadeDestino.Nome;
                doentesAdmitidos.Add(doente);
                filaDeEspera.Remove(doente);

                unidadeDestino.CamasDisponiveis--;
                Console.WriteLine($"Doente {doente.Nome} admitido na {unidadeDestino.Nome}");
            }
            else
            {
                Console.WriteLine($"Não há camas disponíveis para o doente {doente.Nome}. Ele permanecerá na fila de espera.");
            }
        }
    }


    //Metodo para atualizar dados de um doente ja admitido
    private static void AtualizarDadosDoenteAdmitido()
    {
        Console.Clear();
        if (doentesAdmitidos.Count == 0)
        {
            Console.WriteLine("Não há doentes admitidos.");
            return;
        }

        foreach (var doente in doentesAdmitidos)
        {
            Console.WriteLine($"Número de Utente: {doente.NumeroUtente} - Nome: {doente.Nome}");
        }

        Console.Write("Insira o numero do Utente que deseja alterar os dados: ");
        int numeroUtente = int.Parse(Console.ReadLine());

        var doenteParaAtualizar = doentesAdmitidos.FirstOrDefault(d => d.NumeroUtente == numeroUtente);

        if (doenteParaAtualizar == null)
        {
            Console.WriteLine("Doente não encontrado.");
            return;
        }

        Console.WriteLine($"Atualizacao dados do doente {doenteParaAtualizar.Nome}.");

        int opcao;
        do
        {
            Console.WriteLine("O que deseja atualizar?");
            Console.WriteLine("1. Atualizar Unidade de Destino");
            Console.WriteLine("2. Atualizar Tipologia");
            Console.WriteLine("0. Voltar ao Menu Principal");
            Console.Write("Escolha a opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida.");
            }

            switch (opcao)
            {
                case 1:
                    AtualizarUnidadeDestino(doenteParaAtualizar);
                    break;
                case 2:
                    AtualizarTipologia(doenteParaAtualizar);
                    break;
                case 0:
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("Opção inválida. Atualização não realizada.");
                    break;
            }
        } while (opcao != 0);
    }

    //Metodo para atualizar a unidade de Destino
    private static void AtualizarUnidadeDestino(Doente doente)
    {
        Console.WriteLine("Selecione uma nova unidade de destino:");
        for (int i = 0; i < unidadesSaude.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {unidadesSaude[i].Nome} (Camas Disponiveis: {unidadesSaude[i].CamasDisponiveis})");
        }

        int opcaoUnidade = int.Parse(Console.ReadLine());
        var novaUnidade = unidadesSaude[opcaoUnidade - 1];

        if (novaUnidade.CamasDisponiveis > 0)
        {
            var unidadeAntiga = unidadesSaude.FirstOrDefault(u => u.Nome == doente.UnidadeDestino);

            if (unidadeAntiga != null)
            {
                unidadeAntiga.CamasDisponiveis++;
            }

            novaUnidade.CamasDisponiveis--;
            doente.UnidadeDestino = novaUnidade.Nome;

            Console.WriteLine($"Unidade de destino atualizada para {novaUnidade.Nome}. Camas disponíveis na nova unidade: {novaUnidade.CamasDisponiveis}");
        }
        else
        {
            Console.WriteLine($"A unidade {novaUnidade.Nome} não possui camas disponíveis. Atualização não realizada.");
        }
    }

    //Metodo para atualizar a tipologia
    private static void AtualizarTipologia(Doente doente)
    {
        Console.WriteLine("Escolha uma nova tipologia:");
        Console.WriteLine("1. Unidades de Convalescença");
        Console.WriteLine("2. Unidades de Média Duração e Reabilitação");
        Console.WriteLine("3. Unidades de Longa Duração e Manutenção");
        Console.WriteLine("4. Equipas de Cuidados Continuados Integrados – Domiciliárias");
        Console.Write("Escolha uma opção: ");
        int opcaoTipologia = int.Parse(Console.ReadLine());

        switch (opcaoTipologia)
        {
            case 1:
                doente.Tipologia = "Unidades de Convalescença";
                break;
            case 2:
                doente.Tipologia = "Unidades de Média Duração e Reabilitação";
                break;
            case 3:
                doente.Tipologia = "Unidades de Longa Duração e Manutenção";
                break;
            case 4:
                doente.Tipologia = "Equipas de Cuidados Continuados Integrados";
                break;
            default:
                Console.WriteLine("Opção inválida. Tipologia não alterada.");
                break;
        }
    }

    //Metodo para Dar alta ao doente(Remover da Lista de doentes admitidos)
    private static void RegistrarAltaDoente()
    {
        Console.Clear();
        if (doentesAdmitidos.Count == 0)
        {
            Console.WriteLine("Não há doentes admitidos.");
            return;
        }

        foreach (var doente in doentesAdmitidos)
        {
            Console.WriteLine($"Número de Utente: {doente.NumeroUtente} - Nome: {doente.Nome}");
        }

        Console.Write("Selecione o número do utente para registrar a alta: ");

        int numeroUtente = int.Parse(Console.ReadLine());
        var doenteParaAlta = doentesAdmitidos.FirstOrDefault(d => d.NumeroUtente == numeroUtente);

        if (doenteParaAlta == null)
        {
            Console.WriteLine("Doente não encontrado.");
            return;
        }

        var unidadeAntiga = unidadesSaude.FirstOrDefault(u => u.Nome == doenteParaAlta.UnidadeDestino);
        if (unidadeAntiga != null)
        {
            unidadeAntiga.CamasDisponiveis++;
        }

        doentesAdmitidos.Remove(doenteParaAlta);
        Console.WriteLine($"Alta registrada para o doente {doenteParaAlta.Nome}.");
    }

    //Metodo para consultar a fila de espera
    private static void ConsultarFilaDeEspera()
    {
        Console.Clear();
        if (filaDeEspera.Count == 0)
        {
            Console.WriteLine("Não há doentes na fila de espera.");
            return;
        }

        Console.WriteLine("Doentes na fila de espera:");
        foreach (var doente in filaDeEspera)
        {
            doente.ImprimirInformacoes();
        }
    }

    //Metodo para consultar os doentes admitidos
    private static void ConsultarDoentesAdmitidos()
    {
        Console.Clear();
        if (doentesAdmitidos.Count == 0)
        {
            Console.WriteLine("Não há doentes admitidos.");
            return;
        }

        int opcao;
        do
        {
            Console.WriteLine("Consultar Doentes Admitidos:");
            Console.WriteLine("1. Por Unidade de Destino");
            Console.WriteLine("2. Por Tipologia");
            Console.WriteLine("3. Todos os Doentes Admitidos");
            Console.WriteLine("0. Voltar ao Menu Principal");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    ConsultarPorUnidadeDestino();
                    break;
                case 2:
                    ConsultarPorTipologia();
                    break;
                case 3:
                    ConsultarTodosDoentesAdmitidos();
                    break;
                case 0:
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    // Metodo para consultar os doentes admitidos por unidade
    private static void ConsultarPorUnidadeDestino()
    {
        Console.Clear();
        Console.WriteLine("Selecione uma Unidade:");
        Console.WriteLine("1. Unidade Norte");
        Console.WriteLine("2. Unidade Centro");
        Console.WriteLine("3. Unidade Sul");
        Console.Write("Escolha uma opção: ");

        int opcaoUnidade = int.Parse(Console.ReadLine());

        switch (opcaoUnidade)
        {
            case 1:
                ExibirDoentesPorUnidade("Unidade Norte");
                break;
            case 2:
                ExibirDoentesPorUnidade("Unidade Centro");
                break;
            case 3:
                ExibirDoentesPorUnidade("Unidade Sul");
                break;
            default:
                Console.WriteLine("Opção inválida. Tente Novamente.");
                break;
        }
    }

    // Metodo para exibir os doentes admitidos por unidade
    private static void ExibirDoentesPorUnidade(string unidadeSelecionada)
    {
        var unidade = unidadesSaude.FirstOrDefault(u => u.Nome == unidadeSelecionada);
        if (unidade != null)
        {
            Console.WriteLine($"Unidade: {unidade.Nome} (Camas disponíveis: {unidade.CamasDisponiveis})");
        }

        var doentesFiltrados = doentesAdmitidos.Where(d => d.UnidadeDestino == unidadeSelecionada).ToList();

        if (doentesFiltrados.Count > 0)
        {
            foreach (var doente in doentesFiltrados)
            {
                doente.ImprimirInformacoes();
            }
        }
        else
        {
            Console.WriteLine("Não há doentes admitidos nesta Unidade.");
        }
    }


    // Metodo para consultar os doentes admitidos por tipologia
    private static void ConsultarPorTipologia()
    {
        Console.Clear();
        Console.WriteLine("Selecione uma Tipologia:");
        Console.WriteLine("1. Unidades de Convalescença");
        Console.WriteLine("2. Unidades de Média Duração e Reabilitação");
        Console.WriteLine("3. Unidades de Longa Duração e Manutenção");
        Console.WriteLine("4. Equipas de Cuidados Continuados Integrados");
        Console.Write("Escolha uma opção: ");

        int opcaoTipologia = int.Parse(Console.ReadLine());

        switch (opcaoTipologia)
        {
            case 1:
                ExibirDoentesPorTipologia("Unidades de Convalescença");
                break;
            case 2:
                ExibirDoentesPorTipologia("Unidades de Média Duração e Reabilitação");
                break;
            case 3:
                ExibirDoentesPorTipologia("Unidades de Longa Duração e Manutenção");
                break;
            case 4:
                ExibirDoentesPorTipologia("Equipas de Cuidados Continuados Integrados");
                break;
            default:
                Console.WriteLine("Opção inválida. Tente Novamente.");
                break;
        }
    }

    // Metodo para exibir os doentes admitidos por tipologia
    private static void ExibirDoentesPorTipologia(string tipologiaSelecionada)
    {
        Console.WriteLine($"Doentes admitidos na tipologia {tipologiaSelecionada}:");

        var doentesFiltrados = doentesAdmitidos.Where(d => d.Tipologia == tipologiaSelecionada).ToList();

        if (doentesFiltrados.Count > 0)
        {
            foreach (var doente in doentesFiltrados)
            {
                doente.ImprimirInformacoes();
            }
        }
        else
        {
            Console.WriteLine("Não há doentes admitidos nesta tipologia.");
        }
    }

    // Metodo para consultar os todos os doentes admitidos
    private static void ConsultarTodosDoentesAdmitidos()
    {
        Console.Clear();
        Console.WriteLine("Todos os Doentes Admitidos:");
        foreach (var doente in doentesAdmitidos)
        {
            doente.ImprimirInformacoes();
        }
    }

    //Metodo para Consultar Camas Disponiveis
    private static void ConsultarCamasDisponiveis()
    {
        Console.Clear();
        Console.WriteLine("Número de Camas Disponíveis nas Unidades de Saúde:");
        foreach (var unidade in unidadesSaude)
        {
            Console.WriteLine($"Unidade: {unidade.Nome} | Camas Disponíveis: {unidade.CamasDisponiveis}");
        }
    }
}