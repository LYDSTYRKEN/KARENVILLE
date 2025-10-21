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





    static void Quest1()
    {
        Console.WriteLine("Quest 1: Coupon Kaos");
        Console.WriteLine("En Karen skriger: 'DENNE KUPON GÆLDER STADIG!'");
        Console.WriteLine("1: Forklar roligt at kuponen er udløbet.");
        Console.WriteLine("2: Forklare at kuponen er ugyldig.");
        Console.WriteLine("3: Tilkald chefen.");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine("Karen sukker højt, men accepterer det. +1 XP");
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

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest2()
    {
        Console.WriteLine("Quest 2: Parkering Forbudt");
        Console.WriteLine("En Karen har blokeret 3 handicappladser med sin SUV.");
        Console.WriteLine("1: Tag et billede og meld det anonymt.");
        Console.WriteLine("2: Konfronter hende direkte.");
        Console.WriteLine("3: Ignorer det.");

        string choice = Console.ReadLine();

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

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest3()
    {
        Console.WriteLine("Quest 3: Retshuset");
        Console.WriteLine("Supreme Karen: 'Alle huse skal være BEIGE!'");
        Console.WriteLine("1: Brug dit Foto-bevis som bevis og argumentér.");
        Console.WriteLine("2: Råb af hende.");
        Console.WriteLine("3: Giv op og nyd beige.");

        string choice = Console.ReadLine();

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
            Console.WriteLine("Supreme Karen jubler. Du mister lidt XP.");
            xp -= 1;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest4()
    {
        Console.WriteLine("Quest 4: Manager-Myten");
        Console.WriteLine("En kunde filmer alt, kræver særregler og vil tale med lederen nu: 'Jeg kender reglerne bedre end jer!'");
        Console.WriteLine("1: Bevar roen. Vis butikspolitik og tilbyd officiel klagevej.");
        Console.WriteLine("2: Giv særbehandling for at få ro hurtigt.");
        Console.WriteLine("3: De-eskaler: tilbyd roligt område, et glas vand og en ny start.");

        string choice = Console.ReadLine();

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
            if (xp < 0) xp = 0;
            if (patience < 0) patience = 0;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Temperaturen falder. +1 XP, Tålmodighed -1.");
            xp += 1;
            patience -= 1;
            if (patience < 0) patience = 0;
        }
        else
        {
            Console.WriteLine("Ugyldigt valg. Situationen trækker ud. Tålmodighed -1.");
            patience -= 1;
            if (patience < 0) patience = 0;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest5()
    {
        Console.WriteLine("Quest 5: Anmeldelsesstorm");
        Console.WriteLine("En kunde truer med 1-stjernet anmeldelse og tagger 'internettet'.");
        Console.WriteLine("1: Svar sagligt. Henvis til politik. Tilbyd klagevej.");
        Console.WriteLine("2: Gå i forsvar i kommentarfeltet.");
        Console.WriteLine("3: Service recovery: lille voucher og opfølgende samtale.");

        string choice = Console.ReadLine();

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
            if (xp < 0) xp = 0;
            if (patience < 0) patience = 0;
        }
        else if (choice == "3")
        {
            Console.WriteLine("Kunden falder ned. +1 XP. Du får 'Klageformular'. Tålmodighed -1.");
            xp += 1;
            patience -= 1;
            if (patience < 0) patience = 0;
            inventory.Add("Klageformular");

            if (inventory.Contains("Foto-bevis"))
            {
                Console.WriteLine("Dokumentation styrker aftalen. +1 XP ekstra.");
                xp += 1;
            }
        }
        else
        {
            Console.WriteLine("Uklart svar. Debatten kører videre. Tålmodighed -1.");
            patience -= 1;
            if (patience < 0) patience = 0;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest6()
    {
        Console.WriteLine("Quest 6: Retur uden kvittering");
        Console.WriteLine("En kunde vil have fuld refundering på en brugt vare uden kvittering.");
        Console.WriteLine("1: Følg returpolitik. Tilbyd ombytning eller tilgodebevis.");
        Console.WriteLine("2: Giv fuld refundering for at få ro.");
        Console.WriteLine("3: Tilbyd kompromis: kredit efter verificering af køb.");

        string choice = Console.ReadLine();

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
        else
        {
            Console.WriteLine("Uklart svar. Sagen trækker ud. Tålmodighed -1.");
            patience -= 1;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
        
    }

    static void Quest7()
    {
        Console.WriteLine("Quest 7: Data og privatliv");
        Console.WriteLine("En kunde filmer i personaleområdet og kræver navne og ID på alle.");
        Console.WriteLine("1: Forklar privatlivspolitik. Giv kontakt til databeskyttelsesansvarlig.");
        Console.WriteLine("2: Udlever personoplysninger for at berolige.");
        Console.WriteLine("3: Flyt dialogen til offentligt område og giv generel info.");

        string choice = Console.ReadLine();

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
        else
        {
            Console.WriteLine("Situation uklar. Tålmodighed -1.");
            patience -= 1;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }

    static void Quest8()
    {
        Console.WriteLine("Quest 8: Hashtag-storm");
        Console.WriteLine("Et viralt opslag misrepræsenterer en hændelse i butikken og kalder til boykot.");
        Console.WriteLine("1: Udgiv faktuel tidslinje og FAQ. Henvis til politik.");
        Console.WriteLine("2: Svar sarkastisk i tråden.");
        Console.WriteLine("3: Etabler Q&A, moderér roligt, overvåg udviklingen.");

        string choice = Console.ReadLine();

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
        else
        {
            Console.WriteLine("Uklart svar. Narrativet løber fra dig. Tålmodighed -1.");
            patience -= 1;
        }

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.WriteLine("Tryk Enter for at fortsætte...");
        Console.ReadLine();
    }


    static void FinalQuest()
    {
        Console.WriteLine("Final Quest: Debatten om Skæbnen");
        Console.WriteLine("Supreme Karen: 'Jeg ER chefen! Jeg bestemmer ALT!'");
        Console.WriteLine("1: Brug beviser og argumentér med ro.");
        Console.WriteLine("2: Råb højere end hende.");
        Console.WriteLine("3: Giv hende en kop kaffe og spørg om hun er okay.");

        string choice = Console.ReadLine();

        if (choice == "1" && xp >= 5)
        {
            Console.WriteLine("\n Du vinder debatten og stopper Supreme Karen. Verden er fri!");
            WinScreen();
        }
        else if (choice == "2")
        {
            Console.WriteLine("Hun anklager dig offentligt. Du mister al tålmodighed.");
            patience = 0;
            CheckGameOver();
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

        if (xp < 0) xp = 0;
        if (patience < 0) patience = 0;
        ShowStats();
        Console.ReadLine();
        Console.WriteLine("Tryk Enter for at fortsætte...");
    }

    static void ShowStats()
    {
        Console.WriteLine($"\n Tålmodighed: {patience} | ⭐ XP: {xp}");
        Console.WriteLine(" Inventar: " + string.Join(", ", inventory));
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
