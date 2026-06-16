// Importa o namespace System, que contém as classes básicas do C# (como o Console)
using System;

// No C#, assim como no Java, tudo fica dentro de Classes
class EnqueteSistemas
{
    // Método principal, ponto de entrada do programa. 'Main' sempre com letra maiúscula no C#.
    static void Main()
    {
        // Criação de um array de strings
        string[] sistemas = {
            "", "Windows Server", "Unix", "Linux", "Netware", "Mac OS", "Outro"
        };

        // Cria um array de inteiros. O 'new int[7]' já inicializa todas as posições com 0 automaticamente
        int[] votos = new int[7];
        int voto_atual, total_votos = 0;

        // Console.WriteLine imprime a mensagem na tela e pula uma linha
        Console.WriteLine("--- ENQUETE: MELHOR SISTEMA OPERACIONAL PARA SERVIDORES ---");
        Console.WriteLine("1- Windows Server | 2- Unix | 3- Linux | 4- Netware | 5- Mac OS | 6- Outro");
        Console.WriteLine("Digite 0 para encerrar a votação.\n");

        // Estrutura do-while exatamente idêntica à do C
        do
        {
            // Console.Write imprime sem pular linha
            Console.Write("Digite o número do seu voto: ");
            
            // Console.ReadLine() lê o teclado. O 'int.TryParse' tenta converter o texto em número inteiro.
            // Se conseguir, ele salva na variável 'voto_atual'. Isso evita que o programa trave se o usuário digitar uma letra.
            string entrada = Console.ReadLine();
            if (!int.TryParse(entrada, out voto_atual))
            {
                voto_atual = -1; // Se falhar, força um valor inválido para cair na mensagem de erro
            }

            // Validação das regras de negócio
            if (voto_atual >= 1 && voto_atual <= 6)
            {
                votos[voto_atual]++;
                total_votos++;
            }
            else if (voto_atual != 0)
            {
                Console.WriteLine("ERRO: Valor inválido! Digite um número entre 1 e 6 (ou 0 para sair).");
            }

        } while (voto_atual != 0);

        Console.WriteLine("\n--- RESULTADO FINAL DA ENQUETE ---");

        if (total_votos > 0)
        {
            // O C# possui formatação direta interpolada. O ,-20 significa "ocupe 20 espaços alinhado à esquerda"
            Console.WriteLine($"{"Sistema Operacional",-20} | {"Votos",-7} | Percentual");
            Console.WriteLine(new string('-', 49)); // Desenha 49 traços seguidos

            for (int i = 1; i <= 6; i++)
            {
                // Faz o cast para (double) para gerar as casas decimais corretas na divisão
                double percentual = ((double)votos[i] / total_votos) * 100.0;
                
                // O ':F2' formata o percentual como Float de 2 casas decimais
                Console.WriteLine($"{sistemas[i],-20} | {votos[i],-7} | {percentual:F2} %");
            }

            Console.WriteLine(new string('-', 49));
            Console.WriteLine($"Total de votos computados: {total_votos}");
        }
        else
        {
            Console.WriteLine("A enquete foi encerrada sem nenhum voto registrado.");
        }
    }
}