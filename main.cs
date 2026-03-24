using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static List<string> listaNomes = new List<string>();
    static List<string> listaGrupos = new List<string>();
    static List<double> listaCargas = new List<double>();
    static List<int> listaReps = new List<int>();

    static void Main()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            MostrarMenu();
            opcao = LerInteiro("Escolha uma opção: ");

            switch (opcao)
            {
                case 1:
                    AdicionarExercicio();
                    break;
                case 2:
                    ListarExercicios();
                    break;
                case 3:
                    BuscarExercicio();
                    break;
                case 4:
                    FiltrarGrupo();
                    break;
                case 5:
                    CalcularCargaTotal();
                    break;
                case 6:
                    ExibirMaisPesado();
                    break;
                case 7:
                    RemoverExercicio();
                    break;
                case 0:
                    Console.WriteLine("Encerrando o sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("\n===== MENU =====");
        Console.WriteLine("1 - Adicionar exercício");
        Console.WriteLine("2 - Listar exercícios");
        Console.WriteLine("3 - Buscar por nome");
        Console.WriteLine("4 - Filtrar por grupo muscular");
        Console.WriteLine("5 - Carga total do treino");
        Console.WriteLine("6 - Exercício mais pesado");
        Console.WriteLine("7 - Remover exercício");
        Console.WriteLine("0 - Sair");
    }

    static int LerInteiro(string mensagem)
    {
        int valor;
        Console.Write(mensagem);

        while (!int.TryParse(Console.ReadLine(), out valor))
        {
            Console.Write("Entrada inválida. Digite novamente: ");
        }

        return valor;
    }

    static double LerDouble(string mensagem)
    {
        double valor;
        Console.Write(mensagem);

        while (!double.TryParse(Console.ReadLine(), out valor) || valor < 0)
        {
            Console.Write("Valor inválido. Digite novamente: ");
        }

        return valor;
    }

    static void AdicionarExercicio()
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome não pode ser vazio.");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga = LerDouble("Carga (kg): ");
        int reps = LerInteiro("Repetições: ");

        if (reps < 1)
        {
            Console.WriteLine("Repetições devem ser no mínimo 1.");
            return;
        }

        listaNomes.Add(nome);
        listaGrupos.Add(grupo);
        listaCargas.Add(carga);
        listaReps.Add(reps);

        Console.WriteLine("Exercício cadastrado com sucesso.");
    }

    static void ListarExercicios()
    {
        if (listaNomes.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        Console.WriteLine("\n--- Lista de Exercícios ---");

        for (int i = 0; i < listaNomes.Count; i++)
        {
            Console.WriteLine($"{listaNomes[i]} - {listaGrupos[i]} - {listaCargas[i]}kg - {listaReps[i]} reps");
        }
    }

    static void BuscarExercicio()
    {
        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        int indice = listaNomes.FindIndex(n => n.Equals(nome, StringComparison.OrdinalIgnoreCase));

        if (indice == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        Console.WriteLine($"{listaNomes[indice]} - {listaGrupos[indice]} - {listaCargas[indice]}kg - {listaReps[indice]} reps");
    }

    static void FiltrarGrupo()
    {
        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        var filtrados = listaNomes
            .Select((nome, i) => new { Nome = nome, Grupo = listaGrupos[i] })
            .Where(x => x.Grupo.Equals(grupo, StringComparison.OrdinalIgnoreCase));

        if (!filtrados.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        Console.WriteLine("\nExercícios encontrados:");
        foreach (var item in filtrados)
        {
            Console.WriteLine(item.Nome);
        }
    }

    static void CalcularCargaTotal()
    {
        if (!listaCargas.Any())
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double total = listaCargas.Sum();
        Console.WriteLine($"Carga total do treino: {total} kg");
    }

    static void ExibirMaisPesado()
    {
        if (!listaCargas.Any())
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        double maior = listaCargas.Max();
        int indice = listaCargas.IndexOf(maior);

        Console.WriteLine($"Exercício mais pesado: {listaNomes[indice]} - {maior} kg");
    }

    static void RemoverExercicio()
    {
        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        int indice = listaNomes.FindIndex(n => n.Equals(nome, StringComparison.OrdinalIgnoreCase));

        if (indice == -1)
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        listaNomes.RemoveAt(indice);
        listaGrupos.RemoveAt(indice);
        listaCargas.RemoveAt(indice);
        listaReps.RemoveAt(indice);

        Console.WriteLine("Exercício removido com sucesso.");
    }
}