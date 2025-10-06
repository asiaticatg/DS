using System;
using static System.Console;
using System.Linq;
using System.Collections.Generic;
using System.Threading;


//TEM Q CO9OLOCAR O BGL DE CAIXA ALTA E BAIXA

class Program
{
    static void Main(string[] args)
    {
        int vPlayer;

        do
        {
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(35, 2); Write(""); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            SetCursorPosition(35, 2); Write("Bem vindo à");
            SetCursorPosition(60, 7); Write(@"/");
            SetCursorPosition(15, 8); Write("████████╗ ██████╗ ███████╗  ███████╗ ██████╗  _");
            SetCursorPosition(15, 9); Write("███╔════╝██╔═══██╗███╔══██╗███╔════╝███╔══██╗ ");
            SetCursorPosition(15, 10); Write("███║     ██║   ██║███║  ██║███║     ███║  ██║ ");
            SetCursorPosition(15, 11); Write("██████╗  ██║   ██║███████╔╝███║     ████████║ ");
            SetCursorPosition(15, 12); Write("███╔══╝  ██║   ██║███╔══██╗███║     ███╔══██║ ");
            SetCursorPosition(15, 13); Write("███║     ██║   ██║███║  ██║███║     ███║  ██║ ");
            SetCursorPosition(15, 14); Write("███║     ╚██████╔╝███║  ██║╚███████╗███║  ██║ ");
            SetCursorPosition(15, 15); Write("╚══╝      ╚═════╝ ╚══╝  ╚═╝ ╚══════╝╚══╝  ╚═╝ ");
            SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");
            ReadKey();

            Clear();
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(35, 2); Write("Forca"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            SetCursorPosition(30, 22); Write("Digite sua opção: "); //parte de baixo
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            SetCursorPosition(20, 9); Write("Qual modo deseja jogar?");
            SetCursorPosition(20, 10); Write("[1] 1 jogador (jogador x computador)");
            SetCursorPosition(20, 11); Write("[2] 2 jogadores (jogador x jogador)");
            SetCursorPosition(48, 22);

            vPlayer = int.Parse(ReadLine());

            switch (vPlayer)
            {
                case 1:
                    singleplayer();
                    break;

                case 2:
                    multiplayer();
                    break;

                default:
                    Clear();
                    CorConsole();
                    Janela(1, 1, 78, 3, 9, 7, 'd');
                    SetCursorPosition(35, 2); Write("Forca"); // Título

                    Janela(17, 7, 61, 14, 9, 7, 's');
                    SetCursorPosition(20, 10); WriteLine("Opção inválida, pressione qualquer tecla");
                    SetCursorPosition(20, 11); WriteLine("para continuar e tente novamente.");

                    Janela(1, 21, 78, 23, 9, 7, 'd'); //parte de baixo
                    SetCursorPosition(30, 22);
                    break;
            }

            if (vPlayer != 2) ReadKey();
        } while (vPlayer != 2);

        void singleplayer()
        {
            Clear();
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(35, 2); Write("Forca"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            SetCursorPosition(30, 22); Write("Digite sua opção: "); //parte de baixo
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            // Exibir menu de seleção de tema
            SetCursorPosition(29, 8); Write("Escolha um tema: ");
            SetCursorPosition(25, 10); Write("[1] Animais");
            SetCursorPosition(25, 11); Write("[2] Comidas");
            SetCursorPosition(25, 12); Write("[3] Países");
            SetCursorPosition(25, 13); Write("[4] Profissões");
            SetCursorPosition(25, 14); Write("[5] Voltar ao menu");
            SetCursorPosition(48, 22);

            int Vopc = int.Parse(ReadLine());
            string[] palavras = EscolherTema(Vopc);

            if (palavras == null)
            {
                WriteLine("Encerrando o programa...");
                return;
            }

            Clear();
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(35, 2); Write("Forca"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            SetCursorPosition(30, 22); Write("Digite sua opção: "); //parte de baixo
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece 75x13

            Forca(0); // Inicializa a forca sem erros
            Janela2(45, 13, 76, 18, 9, 7, 'd'); // onde as letras que já foram são exibidas

            // Início do jogo 
            Random rand = new Random();
            string palavra = palavras[rand.Next(palavras.Length)];
            HashSet<char> letrasTentadas = new HashSet<char>();
            int tentativasRestantes = 6;

            while (tentativasRestantes > 0)
            {
                MostrarPalavra(palavra, letrasTentadas);
                SetCursorPosition(46, 17);
                WriteLine($"Tentativas restantes: {tentativasRestantes}");
                SetCursorPosition(46, 14);
                Write("Tentativas: ");
                SetCursorPosition(46, 15);
                Write(string.Join(", ", letrasTentadas));

                char tentativa = SolicitacaodeTentativa();
                if (letrasTentadas.Contains(tentativa))
                {
                    SetCursorPosition(5, 17);
                    WriteLine("Você já tentou essa letra!"); //27 caracteres
                    Thread.Sleep(3000);
                    LimpaLinha(5, 17, 27, 1);
                }
                else
                {
                    letrasTentadas.Add(tentativa);
                    if (!palavra.Contains(tentativa))
                    {
                        tentativasRestantes--;
                        Forca(6 - tentativasRestantes); // Atualiza a forca com base no número de erros
                    }
                }

                if (palavra.All(letra => letrasTentadas.Contains(letra)))
                {
                    Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13
                    SetCursorPosition(23, 7); WriteLine("Parabéns! A palavra era: " + palavra);
                    SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");

                    bool letreiroInterrompido2 = Parabens(); // Exibe o letreiro para o singleplayer

                    if (letreiroInterrompido2)
                    {
                        MenuOuBreak();
                        return;
                    }
                }
            }

            SetCursorPosition(5, 17); WriteLine("Você perdeu! A palavra era: " + palavra);
            SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");
            ReadKey();

            MenuOuBreak();
        }

        void multiplayer()
        {
            Clear();
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(30, 2); Write("Forca - 2 jogadores"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            SetCursorPosition(30, 7); Write("Agora é a vez de:");
            SetCursorPosition(11, 9); Write("██████╗ ██╗      █████╗ ██╗   ██╗███████╗██████╗      ██╗");
            SetCursorPosition(11, 10); Write("██╔══██╗██║     ██╔══██╗╚██╗ ██╔╝██╔════╝██╔══██╗   ████║");
            SetCursorPosition(11, 11); Write("██████╔╝██║     ███████║ ╚████╔╝ █████╗  ██████╔╝   ╚═██║");
            SetCursorPosition(11, 12); Write("██╔═══╝ ██║     ██╔══██║  ╚██╔╝  ██╔══╝  ██╔══██╗     ██║");
            SetCursorPosition(11, 13); Write("██║     ███████╗██║  ██║   ██║   ███████╗██║  ██║     ██║");
            SetCursorPosition(11, 14); Write("╚═╝     ╚══════╝╚═╝  ╚═╝   ╚═╝   ╚══════╝╚═╝  ╚═╝     ╚═╝");
            SetCursorPosition(18, 16); Write("Não deixe o jogador 2 ver a tela seguinte!!");
            SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");
            ReadKey();
            Clear();

            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(30, 2); Write("Forca - 2 jogadores"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            SetCursorPosition(5, 7); Write("Escreva a palavra que o jogador 2 tentará adivinhar: ");
            SetCursorPosition(5, 8); Write("(a palavra não pode conter - ou espaços)\n\t");
            string palavra = Console.ReadLine().ToLower();
            char[] letrasPalavra = palavra.ToCharArray();
            char[] palavraOculta = new string('_', palavra.Length).ToCharArray(); // Inicializa com traços

            SetCursorPosition(5, 11); Write("Escreva uma dica (tema, por exemplo): \n\t");
            string vdica = Console.ReadLine();

            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            SetCursorPosition(30, 7); Write("Agora é a vez de:");
            SetCursorPosition(10, 9); Write("██████╗ ██╗      █████╗ ██╗   ██╗███████╗██████╗     ██████╗ ");
            SetCursorPosition(10, 10); Write("██╔══██╗██║     ██╔══██╗╚██╗ ██╔╝██╔════╝██╔══██╗    ╚════██╗");
            SetCursorPosition(10, 11); Write("██████╔╝██║     ███████║ ╚████╔╝ █████╗  ██████╔╝     █████╔╝");
            SetCursorPosition(10, 12); Write("██╔═══╝ ██║     ██╔══██║  ╚██╔╝  ██╔══╝  ██╔══██╗    ██╔═══╝ ");
            SetCursorPosition(10, 13); Write("██║     ███████╗██║  ██║   ██║   ███████╗██║  ██║    ███████╗");
            SetCursorPosition(10, 14); Write("╚═╝     ╚══════╝╚═╝  ╚═╝   ╚═╝   ╚══════╝╚═╝  ╚═╝    ╚══════╝");
            SetCursorPosition(17, 16); Write("Pressione qualquer tecla para começar o jogo.");
            SetCursorPosition(33, 17); Write("Boa Sorte!!");
            ReadKey();

            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(30, 2); Write("Forca - 2 jogadores"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            Forca(0); // Inicializa a forca sem erros
            Janela2(45, 13, 76, 18, 9, 7, 'd'); // onde as letras que já foram são exibidas
            SetCursorPosition(30, 8); Write("a dica é: " + vdica);

            // Início do jogo 
            HashSet<char> letrasTentadas = new HashSet<char>();
            int tentativasRestantes = 6;

            while (tentativasRestantes > 0)
            {
                MostrarPalavra(palavra, letrasTentadas);
                SetCursorPosition(46, 17);
                WriteLine($"Tentativas restantes: {tentativasRestantes}");
                SetCursorPosition(46, 14);
                Write("Tentativas: ");
                SetCursorPosition(46, 15);
                Write(string.Join(", ", letrasTentadas));

                char tentativa = SolicitacaodeTentativa();
                if (letrasTentadas.Contains(tentativa))
                {
                    SetCursorPosition(5, 17);
                    WriteLine("Você já tentou essa letra!"); //27 caracteres
                    Thread.Sleep(3000);
                    LimpaLinha(5, 17, 27, 1);
                }
                else
                {
                    letrasTentadas.Add(tentativa);
                    if (!palavra.Contains(tentativa))
                    {
                        tentativasRestantes--;
                        Forca(6 - tentativasRestantes); // Atualiza a forca com base no número de erros
                    }
                }

                if (palavra.All(letra => letrasTentadas.Contains(letra)))
                {
                    Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13
                    SetCursorPosition(23, 7); WriteLine("Parabéns! A palavra era: " + palavra);
                    Console.SetCursorPosition(35, 9); Write("vitória de:");
                    SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");

                    bool letreiroInterrompido2 = LetreiroPlayer2(); // Exibe o letreiro para o Player 2

                    if (letreiroInterrompido2)
                    {
                        MenuOuBreak();
                        return;
                    }

                }
            }

            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13
            SetCursorPosition(19, 6); WriteLine("Você perdeu, jogador 2! A palavra era: " + palavra);
            Console.SetCursorPosition(35, 9); Write("vitória de:");
            SetCursorPosition(20, 22); Write("Pressione qualquer tecla para continuar...");

            bool letreiroInterrompido = LetreiroPlayer1(); // Exibe o letreiro para o Player 1

            if (letreiroInterrompido)
            {
                MenuOuBreak();
                return;
            }

            Clear();
            CorConsole();
            Janela(1, 1, 78, 3, 9, 7, 'd'); // Janela superior
            SetCursorPosition(35, 2); Write("Forca"); // Título
            Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13

            Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13
            MenuOuBreak();
            return;
        }

    }

    static string[] EscolherTema(int opcao)
    {
        switch (opcao)
        {
            case 1: return new string[] { "calopsita", "dinossauro", "cachorro", "guepardo", "baleia" };
            case 2: return new string[] { "pizza", "pastel", "parmegiana", "churrasco", "hambúrguer" };
            case 3: return new string[] { "franca", "brasil", "japao", "argentina", "australia" };
            case 4: return new string[] { "professor", "prefeito", "programador", "advogado", "bombeiro" };
            case 5: return null;
            default:
                WriteLine("Opção inválida, tente novamente.");
                return null;
        }
    }

    static bool LetreiroPlayer1()
    {
        bool interrompido = false;
        string[] mensagens = {
        "██████╗ ██╗      █████╗ ██╗   ██╗███████╗██████╗      ██╗ ",
        "██╔══██╗██║     ██╔══██╗╚██╗ ██╔╝██╔════╝██╔══██╗    ███║ ",
        "██████╔╝██║     ███████║ ╚████╔╝ █████╗  ██████╔╝    ╚██║ ",
        "██╔═══╝ ██║     ██╔══██║  ╚██╔╝  ██╔══╝  ██╔══██╗     ██║ ",
        "██║     ███████╗██║  ██║   ██║   ███████╗██║  ██║     ██║ ",
        "╚═╝     ╚══════╝╚═╝  ╚═╝   ╚═╝   ╚══════╝╚═╝  ╚═╝     ╚═╝ "
    };

        int larguraTela = 70;
        int espacoEntreColchetes = 5;
        int totalPasses = 3;

        string[] textosCompletos = mensagens.Select(mensagem =>
            new string(' ', larguraTela + espacoEntreColchetes) + mensagem + new string(' ', larguraTela + espacoEntreColchetes)
        ).ToArray();

        for (int pass = 0; pass < totalPasses; pass++)
        {
            for (int i = 0; i < textosCompletos[0].Length - larguraTela; i++)
            {
                if (Console.KeyAvailable) // Verifica se uma tecla foi pressionada
                {
                    interrompido = true;
                    Console.ReadKey(true); // Lê a tecla para limpar a fila
                    break;
                }

                int pos = i % (textosCompletos[0].Length - larguraTela);

                for (int linha = 0; linha < mensagens.Length; linha++)
                {
                    SetCursorPosition(5, 11 + linha);
                    Write(textosCompletos[linha].Substring(pos, larguraTela));
                }

                Thread.Sleep(50);
            }

            if (interrompido)
                break;
        }

        return interrompido; // Retorna true se o letreiro foi interrompido
    }

    static bool LetreiroPlayer2()
    {
        bool interrompido = false;
        string[] mensagens = {
        "██████╗ ██╗      █████╗ ██╗   ██╗███████╗██████╗     ██████╗  ",
        "██╔══██╗██║     ██╔══██╗╚██╗ ██╔╝██╔════╝██╔══██╗    ╚════██╗ ",
        "██████╔╝██║     ███████║ ╚████╔╝ █████╗  ██████╔╝     █████╔╝ ",
        "██╔═══╝ ██║     ██╔══██║  ╚██╔╝  ██╔══╝  ██╔══██╗    ██╔═══╝  ",
        "██║     ███████╗██║  ██║   ██║   ███████╗██║  ██║    ███████╗ ",
        "╚═╝     ╚══════╝╚═╝  ╚═╝   ╚═╝   ╚══════╝╚═╝  ╚═╝    ╚══════╝ "
    };

        int larguraTela = 70;
        int espacoEntreColchetes = 5;
        int totalPasses = 3;

        string[] textosCompletos = mensagens.Select(mensagem =>
            new string(' ', larguraTela + espacoEntreColchetes) + mensagem + new string(' ', larguraTela + espacoEntreColchetes)
        ).ToArray();

        for (int pass = 0; pass < totalPasses; pass++)
        {
            for (int i = 0; i < textosCompletos[0].Length - larguraTela; i++)
            {
                if (Console.KeyAvailable) // Verifica se uma tecla foi pressionada
                {
                    interrompido = true;
                    Console.ReadKey(true); // Lê a tecla para limpar a fila
                    break;
                }

                int pos = i % (textosCompletos[0].Length - larguraTela);

                for (int linha = 0; linha < mensagens.Length; linha++)
                {
                    SetCursorPosition(5, 11 + linha);
                    Write(textosCompletos[linha].Substring(pos, larguraTela));
                }

                Thread.Sleep(50);
            }

            if (interrompido)
                break;
        }

        return interrompido; // Retorna true se o letreiro foi interrompido
    }

    static bool Parabens()
    {
        bool interrompido = false;
        string[] mensagens = {
        "██████╗   █████╗  ██████═╗   █████╗  ███████═╗ ███████╗ ███╗   ██╗ ███████╗ ██╗ ",
        "██╔══██╗ ██╔══██╗ ██╔══██║  ██╔══██╗ ██    ██║ ██╔════╝ ████╗  ██║ ██╔════╝ ██║ ",
        "██████╔╝ ███████║ ██████╔╝  ███████║ ██████ ╚╗ █████╗   ██╔██╗ ██║ ███████╗ ██║ ",
        "██╔═══╝  ██╔══██║ ██╔══██═╗ ██╔══██║ ██    ██║ ██╔══╝   ██║╚██╗██║ ╚════██║ ╚═╝ ",
        "██║      ██║  ██║ ██║   ██║ ██║  ██║ ███████╔╝ ███████╗ ██║ ╚████║ ███████║ ██╗ ",
        "╚═╝      ╚═╝  ╚═╝ ╚═╝   ╚═╝ ╚═╝  ╚═╝ ╚══════╝  ╚══════╝ ╚═╝  ╚═══╝ ╚══════╝ ╚═╝ "
    };

        int larguraTela = 70;
        int espacoEntreColchetes = 5;
        int totalPasses = 3;

        string[] textosCompletos = mensagens.Select(mensagem =>
            new string(' ', larguraTela + espacoEntreColchetes) + mensagem + new string(' ', larguraTela + espacoEntreColchetes)
        ).ToArray();

        for (int pass = 0; pass < totalPasses; pass++)
        {
            for (int i = 0; i < textosCompletos[0].Length - larguraTela; i++)
            {
                if (Console.KeyAvailable) // Verifica se uma tecla foi pressionada
                {
                    interrompido = true;
                    Console.ReadKey(true); // Lê a tecla para limpar a fila
                    break;
                }

                int pos = i % (textosCompletos[0].Length - larguraTela);

                for (int linha = 0; linha < mensagens.Length; linha++)
                {
                    SetCursorPosition(5, 11 + linha);
                    Write(textosCompletos[linha].Substring(pos, larguraTela));
                }

                Thread.Sleep(50);
            }

            if (interrompido)
                break;
        }

        return interrompido; // Retorna true se o letreiro foi interrompido
    }


    static void Forca(int erros)
    {
        Console.SetCursorPosition(69, 6); Console.Write("┌-----┐");
        Console.SetCursorPosition(75, 7); Console.Write("│");
        Console.SetCursorPosition(75, 8); Console.Write("│");
        Console.SetCursorPosition(75, 9); Console.Write("│");
        Console.SetCursorPosition(75, 10); Console.Write("│");
        Console.SetCursorPosition(75, 11); Console.Write("│");
        Console.SetCursorPosition(67, 12); Console.Write("═════════");

        if (erros >= 1)
        {
            Console.SetCursorPosition(69, 7); Console.Write("O"); // Cabeça
        }

        if (erros >= 2)
        {
            Console.SetCursorPosition(69, 8); Console.Write("│"); Console.SetCursorPosition(69, 9); Console.Write("│");// Corpo
        }

        if (erros >= 3)
        {
            Console.SetCursorPosition(68, 8); Console.Write("/"); // Braço esquerdo
        }

        if (erros >= 4)
        {
            Console.SetCursorPosition(70, 8); Console.Write("\\"); // Braço direito
        }

        if (erros >= 5)
        {
            Console.SetCursorPosition(68, 10); Console.Write("/"); // Perna esquerda
        }

        if (erros >= 6)
        {
            Console.SetCursorPosition(70, 10); Console.Write("\\"); // Perna direita
        }
    }

    static void MostrarPalavra(string palavra, HashSet<char> letrasTentadas)
    {
        SetCursorPosition(5, 12);
        foreach (var letra in palavra)
        {
            if (letrasTentadas.Contains(letra))
            {
                Write(letra + " ");
            }
            else
            {
                Write("_ ");
            }
        }
    }

    static void MostrarPalavraMultiplayer(string vpalavra, HashSet<char> letrasTentadas2)
    {
        SetCursorPosition(5, 12);
        foreach (var letra in vpalavra)
        {
            if (letrasTentadas2.Contains(letra))
            {
                Write(letra + " ");
            }
            else
            {
                Write("_ ");
            }
        }
    }

    static char SolicitacaodeTentativa()
    {
        SetCursorPosition(5, 15);
        Write("Digite uma letra: ");
        string input = ReadLine();
        LimpaLinha(22, 15, 24, 1);
        return input.Length > 0 ? char.ToLower(input[0]) : ' ';

    }

    static void MenuOuBreak()
    {
        // Função para voltar ao menu ou encerrar o jogo
        Janela(2, 5, 77, 19, 9, 7, 's');  // Janela principal onde o jogo acontece //75x13
        Janela(1, 21, 78, 23, 9, 7, 'd'); // Janela inferior
        SetCursorPosition(16, 10);
        Write("Pressione 'M' para voltar ao menu ou qualquer\n\t\toutra tecla para encerrar o programa.");
        char escolha = ReadKey().KeyChar;
        if (char.ToLower(escolha) == 'm')
        {
            Main(new string[] { });
        }
        else
        {
            Environment.Exit(0);
        }
    }

    static void CorConsole()
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.Clear();
    }

    static void Janela(int c1, int l1, int c2, int l2, int corl, int corf, char borda)
    {
        Console.BackgroundColor = ConsoleColor.Cyan;
        Console.ForegroundColor = ConsoleColor.Black;

        for (int x = l1; x <= l2; x++)
        {
            Console.SetCursorPosition(c1, x); Console.Write("║");
            Console.SetCursorPosition(c2, x); Console.Write("║");
        }

        Console.SetCursorPosition(c1, l1); Console.Write(new string('═', c2 - c1));
        Console.SetCursorPosition(c1, l2); Console.Write(new string('═', c2 - c1));

        Console.SetCursorPosition(c1, l1); Console.Write('╔');
        Console.SetCursorPosition(c2, l1); Console.Write('╗');
        Console.SetCursorPosition(c1, l2); Console.Write('╚');
        Console.SetCursorPosition(c2, l2); Console.Write('╝');

        for (int y = l1 + 1; y < l2; y++)
        {
            Console.SetCursorPosition(c1 + 1, y); Console.Write(new string(' ', c2 - c1 - 1));
        }
    }

    static void Janela2(int c1, int l1, int c2, int l2, int corl, int corf, char borda)
    {
        Console.BackgroundColor = ConsoleColor.Cyan;
        Console.ForegroundColor = ConsoleColor.Black;

        for (int x = l1; x <= l2; x++)
        {
            Console.SetCursorPosition(c1, x); Console.Write("│");
            Console.SetCursorPosition(c2, x); Console.Write("│");
        }

        Console.SetCursorPosition(c1, l1); Console.Write(new string('═', c2 - c1));
        Console.SetCursorPosition(c1, l2); Console.Write(new string('═', c2 - c1));

        Console.SetCursorPosition(c1, l1); Console.Write('╔');
        Console.SetCursorPosition(c2, l1); Console.Write('╗');
        Console.SetCursorPosition(c1, l2); Console.Write('╚');
        Console.SetCursorPosition(c2, l2); Console.Write('╝');

        for (int y = l1 + 1; y < l2; y++)
        {
            Console.SetCursorPosition(c1 + 1, y); Console.Write(new string(' ', c2 - c1 - 1));
        }
    }

    static void LimpaLinha(int xInicio, int yInicio, int largura, int altura)
    {
        for (int i = 0; i < altura; i++)
        {
            SetCursorPosition(xInicio, yInicio + i);
            Write(new string(' ', largura));
        }
    }
}