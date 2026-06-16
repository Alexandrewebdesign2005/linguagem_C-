// Importa as bibliotecas base do sistema, permitindo usar o Console e formatações
using System;
using System.Globalization; // Necessário para forçar o uso de ponto (.) em casas decimais

// No C#, todo o código precisa estar encapsulado dentro de uma Classe
class CalculoFrete
{
    // Método principal, o ponto de partida do programa
    static void Main()
    {
        // Variáveis de entrada e cálculo (double é o padrão do C# para números decimais de alta precisão)
        double valorLitroCombustivel, distancia, taxaRastreamento;
        double valorFretePecas = 0.0, valorFreteKm, totalFrete;
        double valorBase = 0.0, desconto = 0.0, valorComDesconto;
        
        int quantidadePecas, regiao;
        char rastreamento;

        // --- ENTRADA DE DADOS ---
        
        // Console.Write imprime na tela sem quebrar a linha
        Console.Write("Digite o valor do litro de combustível (R$): ");
        // Console.ReadLine() lê o texto. double.Parse converte o texto em número decimal.
        // CultureInfo.InvariantCulture garante que o programa aceite o ponto como separador.
        valorLitroCombustivel = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.Write("Digite a distância do frete em quilômetros: ");
        distancia = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        Console.Write("Digite a quantidade de peças que serão transportadas: ");
        // int.Parse converte o texto lido em um número inteiro
        quantidadePecas = int.Parse(Console.ReadLine());

        // Console.WriteLine imprime e quebra a linha no final
        Console.WriteLine("Regiões para frete\n1 - Sul\n2 - Sudeste\n3 - Centro-oeste");
        Console.Write("Digite a região: ");
        regiao = int.Parse(Console.ReadLine());

        Console.Write("Deseja rastreamento (S-Sim e N-Não)? ");
        // Lê a resposta, converte para maiúsculo (ToUpper) e pega apenas a primeira letra ([0])
        rastreamento = Console.ReadLine().ToUpper()[0];

        // --- PROCESSAMENTO ---
        
        // Se a letra do rastreamento for 'S'
        if (rastreamento == 'S')
        {
            taxaRastreamento = 200.00;
        }
        else
        {
            taxaRastreamento = 0.00;
        }

        // Frete por km (1 km consome 1 litro)
        valorFreteKm = distancia * valorLitroCombustivel;

        // Estrutura de decisão para configurar a base e o desconto de cada região
        if (regiao == 1)
        {
            valorBase = 1.00;
            desconto = 0.10;
        }
        else if (regiao == 2)
        {
            valorBase = 1.20;
            desconto = 0.12;
        }
        else if (regiao == 3)
        {
            valorBase = 1.30;
            desconto = 0.13;
        }
        else
        {
            Console.WriteLine("Erro: Opção de região inválida!");
        }

        // Se uma região válida foi selecionada, calcula as peças
        if (valorBase > 0)
        {
            if (quantidadePecas <= 1000)
            {
                // Sem desconto para quantidades menores ou iguais a 1000
                valorFretePecas = quantidadePecas * valorBase;
            }
            else
            {
                // Calcula o preço da unidade subtraindo a porcentagem
                valorComDesconto = valorBase - (valorBase * desconto);
                
                // 1000 peças pagam o valor integral; o excedente paga o valor descontado
                valorFretePecas = (1000 * valorBase) + ((quantidadePecas - 1000) * valorComDesconto);
            }
        }

        // Soma final
        totalFrete = taxaRastreamento + valorFretePecas + valorFreteKm;

        // --- SAÍDA DE DADOS ---
        Console.WriteLine("\n");
        
        // O formato "F2" diz ao C# para arredondar e mostrar exatamente 2 casas decimais.
        // O $ no início da string permite colocar a variável diretamente entre chaves { }.
        Console.WriteLine($"Taxa do rastreamento: R$ {taxaRastreamento.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Valor do frete pelas peças: R$ {valorFretePecas.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Valor do frete por quilômetro: R$ {valorFreteKm.ToString("F2", CultureInfo.InvariantCulture)}");
        Console.WriteLine($"Total do frete: R$ {totalFrete.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}