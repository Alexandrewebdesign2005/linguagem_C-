using System;

class Jogo {
    static void Main() {
        string[] opcoes = { "", "Pedra", "Papel", "Tesoura" };
        Random rng = new Random();

        Console.Write("Escolha (1-Pedra, 2-Papel, 3-Tesoura): ");
        int user = int.Parse(Console.ReadLine());
        int pc = rng.Next(1, 4); // Gera de 1 a 3

        Console.WriteLine($"PC escolheu: {opcoes[pc]}");

        if (user == pc) Console.WriteLine("Empate!");
        else if ((user == 1 && pc == 3) || (user == 2 && pc == 1) || (user == 3 && pc == 2))
            Console.WriteLine("Voce venceu!");
        else Console.WriteLine("PC venceu!");
    }
}