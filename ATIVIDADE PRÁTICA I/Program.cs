using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        // listas paralelas
        List<string> nomes = new List<string>();
        List<string> grupos = new List<string>();
        List<double> cargas = new List<double>();
        List<int> repeticoes = new List<int>();

        int opcao;

        do
        {
            ExibirMenu();
            opcao = LerOpcaoMenu();

            switch (opcao)
            {
                case 1:
                    
                    AdicionarExercicio(nomes, grupos, cargas, repeticoes);
                    break;

                case 2:
                 
                    ListarExercicios(nomes, grupos, cargas, repeticoes);
                    break;

                case 3:
                   
                    BuscarExercicioPorNome(nomes, grupos, cargas, repeticoes);
                    break;

                case 4:
             
                    FiltrarPorGrupoMuscular(nomes, grupos);
                    break;

                case 5:
                  
                    CalcularCargaTotal(cargas);
                    break;

                case 6:
                    
                    ExibirExercicioMaisPesado(nomes, cargas);
                    break;

                case 7:
                 
                    RemoverExercicio(nomes, grupos, cargas, repeticoes);
                    break;

                case 0:
                    
                    Console.WriteLine("Saindo do sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    // 1  MENU
    static void ExibirMenu()
    {
        Console.WriteLine("\nMENU");
        Console.WriteLine("1 - Adicionar exercício");
        Console.WriteLine("2 - Listar exercícios");
        Console.WriteLine("3 - Buscar exercício por nome");
        Console.WriteLine("4 - Filtrar por grupo muscular");
        Console.WriteLine("5 - Calcular carga total do treino");
        Console.WriteLine("6 - Exibir exercício mais pesado");
        Console.WriteLine("7 - Remover exercício");
        Console.WriteLine("0 - Sair");
    }

    // 2 LER OPÇAO ESCOLHIDA
    static int LerOpcaoMenu()
    {
        int opcao;
        Console.Write("Escolha uma opçAo: ");

        while (!int.TryParse(Console.ReadLine(), out opcao))
        {
            Console.Write("Entrada invalida. Digite um numero do menu: ");
        }

        return opcao;
    }

    // 3 ADICIONAR EXERCICIO
    static void AdicionarExercicio(List<string> nomes, List<string> grupos, List<double> cargas, List<int> repeticoes)
    {
        string nome;
        string grupo;
        double carga;
        int repeticao;

        do
        {
            Console.Write("Digite o nome do exercIcio: ");
            nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Console.WriteLine("o nome nAo pode ser vazio");
            }

        } while (string.IsNullOrWhiteSpace(nome));

        do
        {
            Console.Write("Digite o grupo muscular: ");
            grupo = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(grupo))
            {
                Console.WriteLine(" o grupo muscular não pode ser vazio.");
            }

        } while (string.IsNullOrWhiteSpace(grupo));

        Console.Write("Digite a carga (kg): ");
        while (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
        {
            Console.Write("Valor invalido. Digite uma carga numerica maior ou igual a 0: ");
        }

        Console.Write("Digite a quantidade de repetições: ");
        while (!int.TryParse(Console.ReadLine(), out repeticao) || repeticao < 1)
        {
            Console.Write("Valor invalido. Digite um numero inteiro maior ou igual a 1: ");
        }

        nomes.Add(nome);
        grupos.Add(grupo);
        cargas.Add(carga);
        repeticoes.Add(repeticao);

        Console.WriteLine("Exercicio cadastrado");
    }

    // 4 LISTAR EXERCICIOS
    static void ListarExercicios(List<string> nomes, List<string> grupos, List<double> cargas, List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.WriteLine("\nLISTA DE EXERCÍCIOS");
        for (int i = 0; i < nomes.Count; i++)
        {
            Console.WriteLine($"{nomes[i]} - {grupos[i]} - {cargas[i]} kg - {repeticoes[i]} repetições");
        }
    }

    // 5 BUSCAR EXERCICIO POR NOME
    static void BuscarExercicioPorNome(List<string> nomes, List<string> grupos, List<double> cargas, List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio cadastrado");
            return;
        }

        Console.Write("Digite o nome do exercicio que deseja buscar: ");
        string nomeBusca = Console.ReadLine();

        int indice = Enumerable.Range(0, nomes.Count)
            .FirstOrDefault(i => nomes[i].Equals(nomeBusca, StringComparison.OrdinalIgnoreCase));

        bool encontrado = nomes.Any(n => n.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase));

        if (!encontrado)
        {
            Console.WriteLine("Exercicio não encontrado.");
            return;
        }

        Console.WriteLine("\nExercicio encontrado:");
        Console.WriteLine($"Nome: {nomes[indice]}");
        Console.WriteLine($"Grupo muscular: {grupos[indice]}");
        Console.WriteLine($"Carga: {cargas[indice]} kg");
        Console.WriteLine($"Repetições: {repeticoes[indice]}");
    }

    // 6 FILTRAR EXERCICIOS POR GRUPO MUSCULAR
    static void FiltrarPorGrupoMuscular(List<string> nomes, List<string> grupos)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio cadastrado.");
            return;
        }

        Console.Write("Digite o grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var indices = Enumerable.Range(0, grupos.Count)
            .Where(i => grupos[i].Equals(grupoBusca, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (indices.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio encontrado para esse grupo muscular");
            return;
        }

        Console.WriteLine($"\nExercicios do grupo {grupoBusca}:");
        foreach (int i in indices)
        {
            Console.WriteLine(nomes[i]);
        }
    }

    // 7 CALCULAR CARGA TOTAL DO TREINO
    static void CalcularCargaTotal(List<double> cargas)
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio cadastrado");
            return;
        }

        double total = cargas.Sum();
        Console.WriteLine($"Carga total do treino: {total} kg");
    }

    // 8 EXIBIR EXERCÍCIO MAIS PESADO
    static void ExibirExercicioMaisPesado(List<string> nomes, List<double> cargas)
    {
        if (cargas.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio cadastrado.");
            return;
        }

        double maiorCarga = cargas.Max();
        int indice = cargas.IndexOf(maiorCarga);

        Console.WriteLine($"Exercicio mais pesado: {nomes[indice]} - {cargas[indice]} kg");
    }

    // 9 REMOVER EXERCÍCIO
    static void RemoverExercicio(List<string> nomes, List<string> grupos, List<double> cargas, List<int> repeticoes)
    {
        if (nomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercicio cadastrado.");
            return;
        }

        Console.Write("Digite o nome do exercicio que deseja remover: ");
        string nomeRemover = Console.ReadLine();

        int indice = nomes.FindIndex(n => n.Equals(nomeRemover, StringComparison.OrdinalIgnoreCase));

        if (indice == -1)
        {
            Console.WriteLine("Exercicio não encontrado.");
            return;
        }

        nomes.RemoveAt(indice);
        grupos.RemoveAt(indice);
        cargas.RemoveAt(indice);
        repeticoes.RemoveAt(indice);

        Console.WriteLine("Exercicio removido");
    }
}