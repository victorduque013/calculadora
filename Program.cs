string opcao;
int calculosRealizados = 0;
const int limiteCalculos = 3;

do
{
    Console.Clear();
    Console.WriteLine($"Calculadora (Cálculos restantes: {limiteCalculos - calculosRealizados})");
    Console.WriteLine("1 - Adição");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção: ");
    opcao = Console.ReadLine()!;

    switch (opcao)
    {
        case "1":
            ExecutarOperacao("Adição", Adicionar);
            calculosRealizados++;
            break;
        case "2":
            ExecutarOperacao("Subtração", Subtrair);
            calculosRealizados++;
            break;
        case "3":
            ExecutarOperacao("Multiplicação", Multiplicar);
            calculosRealizados++;
            break;
        case "4":
            if (ExecutarDivisao())
            {
                calculosRealizados++;
            }
            break;
        case "0":
            Console.WriteLine("\nEncerrando a calculadora...");
            break;
        default:
            Console.WriteLine("\nOpção inválida! Pressione qualquer tecla para tentar novamente.");
            Console.ReadKey();
            break;
    }

    // Verifica se atingiu o limite de 3 cálculos
    if (calculosRealizados >= limiteCalculos && opcao != "0")
    {
        Console.WriteLine("\nLimite de 3 cálculos atingido. Auto-destruição ativada! Encerrando programa...");
        break;
    }

} while (opcao != "0");

// --- Sub-rotinas das Operações Básicas ---

double Adicionar(double a, double b)
{
    return a + b;
}

double Subtrair(double a, double b)
{
    return a - b;
}

double Multiplicar(double a, double b)
{
    return a * b;
}

double Dividir(double dividendo, double divisor)
{
    return dividendo / divisor;
}

// --- Sub-rotinas Auxiliares ---

void ExecutarOperacao(string nomeOperacao, Func<double, double, double> operacao)
{
    Console.WriteLine($"\n--- {nomeOperacao} ---");
    double n1 = LerNumero("Digite o primeiro número: ");
    double n2 = LerNumero("Digite o segundo número: ");

    double resultado = operacao(n1, n2);
    Console.WriteLine($"Resultado: {resultado}");

    Pausar();
}

bool ExecutarDivisao()
{
    Console.WriteLine("\n--- Divisão ---");
    double n1 = LerNumero("Digite o dividendo: ");
    double n2 = LerNumero("Digite o divisor: ");

    if (n2 == 0)
    {
        Console.WriteLine("Erro: Não é possível dividir por zero.");
        Pausar();
        return false; // Não conta como cálculo válido
    }

    double resultado = Dividir(n1, n2);
    Console.WriteLine($"Resultado: {resultado}");
    Pausar();
    return true; // Conta como cálculo válido
}

double LerNumero(string mensagem)
{
    double numero;
    Console.Write(mensagem);
    while (!double.TryParse(Console.ReadLine(), out numero))
    {
        Console.Write("Valor inválido. Digite um número válido: ");
    }
    return numero;
}

void Pausar()
{
    Console.WriteLine("\nPressione qualquer tecla para continuar...");
    Console.ReadKey();
}

