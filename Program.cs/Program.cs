using System;
using System.Collections.Generic;

class KarenAdventure
{
    static int patience = 10;
    static int xp = 0;
    static List<string> inventory = new List<string>();

    static void Main()
    {
        Console.Clear();
        Console.Title = "Karen Adventure";

        Console.WriteLine("Velkommen til KarenVille!");
        Console.WriteLine("Du er en modig sjæl, der står over for de mest udfordrende Karens i verden.");
        Console.WriteLine("Vælg dit Karen Eventyr");
        Console.WriteLine("Du starter med 10 tålmodighedspoint. Brug dem fornuftigt!\n");
        Console.WriteLine("Du har " + patience + " tålmodighed.\n");
        Console.WriteLine("Tryk Enter for at starte dit eventyr...");
        try { Console.Beep(440, 500); } catch { }
        Console.ReadLine();

        Console.Clear();
        Quest1();
        if (IsGameOver()) return;

        Console.Clear();
        Quest2();
        if (IsGameOver()) return;

        Console.Clear();
        Quest3();
        if (IsGameOver()) return;

        Console.Clear();
        Quest4();
        if (IsGameOver()) return;

        Console.Clear();
        Quest5();
        if (IsGameOver()) return;

        Console.Clear();
        Quest6();
        if (IsGameOver()) return;

        Console.Clear();
        Quest7();
        if (IsGameOver()) return;

        Console.Clear();
        Quest8();
        if (IsGameOver()) return;

        Console.Clear();
        FinalQuest();
    }

    // ========= Fælles menu med piletaster =========
    // Returnerer "1", "2", ... som streng.
    static string ArrowMenu(params string[] options)
    {
        int index = 0;
        int startTop = Console.CursorTop;
        bool oldVisible = Console.CursorVisible;
        Console.CursorVisible = false;

        RenderMenu(startTop, index, options);

        while (true)
        {
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.UpArrow)
            {
                index = (index - 1 + options.Length) % options.Length;
                RenderMenu(startTop, index, options);
            }
            else if (key.Key == ConsoleKey.DownArrow)
            {
                index = (index + 1) % options.Length;
                RenderMenu(startTop, index, options);
            }
            else if (key.Key == ConsoleKey.Enter)
            {
                Console.CursorVisible = oldVisible;
                return (index + 1).ToString();
            }
            else if (char.IsDigit(key.KeyChar))
            {
                int n = key.KeyChar - '0';
                if (n >= 1 && n <= options.Length)
                {
                    Console.CursorVisible = oldVisible;
                    return n.ToString();
                }
            }
        }
    }

    static void RenderMenu(int top, int selected, string[] options)
    {
        Console.SetCursorPosition(0, top);
        int width;
        try { width = Math.Max(10, Console.WindowWidth - 1); }
        catch { width = 80; }

        for (int i = 0; i < options.Length; i++)
        {
            string line = (i == selected ? "> " : "  ") + $"{i + 1}: " + options[i];
            if (line.Length > width) line = line.Substring(0, width);
            else line = line.PadRight(width);
            Console.WriteLine(line);
        }
    }

    // ========= Quests =========

    static void Quest1()
    {
        Console.WriteLine("Quest 1: Coupon Kaos");
        Console.WriteLine("En kunde skriger: 'DENNE KUPON GÆLDER STADIG!'");
        string choice = ArrowMenu(
            "Forklar roligt at kuponen er udløbet.",
            "Forklar at kuponen er ugyldig.",
            "Tilkald chefen."
        );

        if (choice == "1")
        {
            Console.WriteLine("Kunden sukker højt, men accepterer det. +1 XP");
            xp += 1;
        }
        else if (choice == "2")
        {
            Console.WriteLine("Det eskalerer! Tålmodighed -3.");
            patience -= 3;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Chefen kommer. Du får hendes kupon. (+ item)");
            inventory.Add("Ugyldig kupon");
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest2()
    {
        Console.WriteLine("Quest 2: Parkering Forbudt");
        Console.WriteLine("En kunde har blokeret 3 handicappladser med sin SUV.");
        string choice = ArrowMenu(
            "Tag et billede og meld det anonymt.",
            "Konfronter hende direkte.",
            "Ignorer det."
        );

        if (choice == "1")
        {
            Console.WriteLine("Godt tænkt! +2 XP. Du får 'Foto-bevis'.");
            xp += 2;
            inventory.Add("Foto-bevis");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Hun råber dig ned. Tålmodighed -2.");
            patience -= 2;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Intet sker... men du føler dig passiv.");
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest3()
    {
        Console.WriteLine("Quest 3: Retshuset");
        Console.WriteLine("Supreme: 'Alle huse skal være BEIGE!'");
        string choice = ArrowMenu(
            "Brug dit Foto-bevis som bevis og argumentér.",
            "Råb af hende.",
            "Giv op og nyd beige."
        );

        if (choice == "1" && inventory.Contains("Foto-bevis"))
        {
            Console.WriteLine("Publikum jubler! +3 XP");
            xp += 3;
        }
        else if (choice == "2")
        {
            Console.WriteLine("Du bliver smidt ud. Tålmodighed -3.");
            patience -= 3;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Supreme jubler. Du mister lidt XP.");
            xp -= 1;
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest4()
    {
        Console.WriteLine("Quest 4: Manager-Myten");
        Console.WriteLine("En kunde filmer alt, kræver særregler og vil tale med lederen nu.");
        string choice = ArrowMenu(
            "Bevar roen. Vis butikspolitik og tilbyd officiel klagevej.",
            "Giv særbehandling for at få ro hurtigt.",
            "De-eskaler: roligt område, vand og en ny start."
        );

        if (choice == "1")
        {
            Console.WriteLine("Struktureret håndtering. +2 XP. Du får 'Butikspolitik'.");
            xp += 2;
            inventory.Add("Butikspolitik");

            if (inventory.Contains("Foto-bevis"))
            {
                Console.WriteLine("Dokumentation styrker sagen. +1 XP ekstra.");
                xp += 1;
            }
        }
        else if (choice == "2")
        {
            Console.WriteLine("Kortvarig fred, men dyrt på sigt. Tålmodighed -2, XP -1.");
            patience -= 2;
            xp -= 1;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Temperaturen falder. +1 XP, Tålmodighed -1.");
            xp += 1;
            patience -= 1;
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest5()
    {
        Console.WriteLine("Quest 5: Anmeldelsesstorm");
        Console.WriteLine("En kunde truer med 1-stjernet anmeldelse og tagger 'internettet'.");
        string choice = ArrowMenu(
            "Svar sagligt. Henvis til politik. Tilbyd klagevej.",
            "Gå i forsvar i kommentarfeltet.",
            "Service recovery: lille voucher og opfølgende samtale."
        );

        if (choice == "1")
        {
            int bonus = 2;
            if (inventory.Contains("Butikspolitik")) bonus++;
            Console.WriteLine($"Roligt og dokumenteret svar. +{bonus} XP.");
            xp += bonus;
        }
        else if (choice == "2")
        {
            Console.WriteLine("Det eskalerer online. Tålmodighed -3, XP -1.");
            patience -= 3;
            xp -= 1;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Kunden falder ned. +1 XP. Du får 'Klageformular'. Tålmodighed -1.");
            xp += 1;
            patience -= 1;
            inventory.Add("Klageformular");

            if (inventory.Contains("Foto-bevis"))
            {
                Console.WriteLine("Dokumentation styrker aftalen. +1 XP ekstra.");
                xp += 1;
            }
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest6()
    {
        Console.WriteLine("Quest 6: Retur uden kvittering");
        Console.WriteLine("En kunde vil have fuld refundering på en brugt vare uden kvittering.");
        string choice = ArrowMenu(
            "Følg returpolitik. Tilbyd ombytning eller tilgodebevis.",
            "Giv fuld refundering for at få ro.",
            "Tilbyd kompromis: kredit efter verificering af køb."
        );

        if (choice == "1")
        {
            int bonus = 1;
            if (inventory.Contains("Butikspolitik")) bonus++;
            Console.WriteLine($"Professionel håndtering. +{bonus} XP. Du får 'Returjournal'.");
            xp += bonus;
            inventory.Add("Returjournal");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Kortsigtet løsning. Tålmodighed -2, XP -1.");
            patience -= 2;
            xp -= 1;
        }
        else if (choice == "3")
        {
            int bonus = 1;
            if (inventory.Contains("Klageformular")) bonus++;
            Console.WriteLine($"Kompromis etableret. +{bonus} XP. Tålmodighed -1.");
            xp += bonus;
            patience -= 1;
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest7()
    {
        Console.WriteLine("Quest 7: Data og privatliv");
        Console.WriteLine("En kunde filmer i personaleområdet og kræver navne og ID på alle.");
        string choice = ArrowMenu(
            "Forklar privatlivspolitik. Giv kontakt til databeskyttelsesansvarlig.",
            "Udlever personoplysninger for at berolige.",
            "Flyt dialogen til offentligt område og giv generel info."
        );


        if (choice == "1")
        {
            int bonus = 2;
            if (inventory.Contains("Butikspolitik")) bonus++;
            Console.WriteLine($"Korrekt procedure. +{bonus} XP. Du får 'GDPR-notat'.");
            xp += bonus;
            inventory.Add("GDPR-notat");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Brud på praksis. Tålmodighed -2, XP -2.");
            patience -= 2;
            xp -= 2;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Deeskalering. +1 XP. Tålmodighed -1.");
            xp += 1;
            patience -= 1;
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void Quest8()
    {
        Console.WriteLine("Quest 8: Hashtag-storm");
        Console.WriteLine("Et viralt opslag misrepræsenterer en hændelse i butikken og kalder til boykot.");
        string choice = ArrowMenu(
            "Udgiv faktuel tidslinje og FAQ. Henvis til politik.",
            "Svar sarkastisk i tråden.",
            "Etabler Q&A, moderér roligt, overvåg udviklingen."
        );

        if (choice == "1")
        {
            int bonus = 2;
            if (inventory.Contains("Foto-bevis")) bonus++;
            Console.WriteLine($"Klar kommunikation. +{bonus} XP. Du får 'FAQ-link'.");
            xp += bonus;
            inventory.Add("FAQ-link");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Det eskalerer online. Tålmodighed -3, XP -1.");
            patience -= 3;
            xp -= 1;
        }
        else if (choice == "3")
        {
            int bonus = 1;
            if (inventory.Contains("Klageformular")) bonus++;
            Console.WriteLine($"Dialog frem for konflikt. +{bonus} XP. Tålmodighed -1.");
            xp += bonus;
            patience -= 1;
        }

        ClampStats();
        ShowStats();
        Pause();
    }

    static void FinalQuest()
    {
        Console.WriteLine("Final Quest: Debatten om Skæbnen");
        Console.WriteLine("Supreme: 'Jeg ER chefen! Jeg bestemmer ALT!'");
        string choice = ArrowMenu(
            "Brug beviser og argumentér med ro.",
            "Råb højere end hende.",
            "Giv hende en kop kaffe og spørg om hun er okay."
        );

        if (choice == "1" && xp >= 5)
        {
            Console.WriteLine("\nDu vinder debatten og stopper Supreme. Verden er fri!");
            WinScreen();
            return;
        }
        else if (choice == "2")
        {
            Console.WriteLine("Hun anklager dig offentligt. Du mister al tålmodighed.");
            patience = 0;
            CheckGameOver();
            return;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Hun tøver... og begynder at græde. Du vinder på empati.");
            Console.WriteLine("Du opnåede den SANDHEDSBASEREDE SLUTNING");
        }
        else
        {
            Console.WriteLine("Hun ignorerer dig. Verden bliver beige...");
        }

        ClampStats();
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    // ========= Hjælpere =========

    static void Pause()
    {
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void ClampStats()
    {
        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
    }

    static void ShowStats()
    {
        Console.WriteLine($"\n Tålmodighed: {patience} | ⭐ XP: {xp}");
        Console.WriteLine(" Inventar: " + (inventory.Count == 0 ? "—" : string.Join(", ", inventory)));
    }

    static bool IsGameOver()
    {
        if (patience <= 0)
        {
            Console.WriteLine("\n Du mistede al din tålmodighed. Karen vandt.");
            Console.WriteLine("GAME OVER");
            return true;
        }
        return false;
    }

    static void CheckGameOver()
    {
        if (patience <= 0)
        {
            Console.WriteLine("\n Din tålmodighed slap op. GAME OVER.");
        }
    }

    static void WinScreen()
    {
        Console.WriteLine("\n Tak fordi du spillede KarenVille!");
        Console.WriteLine("Tryk Enter for at afslutte...");
        Console.ReadLine();
    }
}
