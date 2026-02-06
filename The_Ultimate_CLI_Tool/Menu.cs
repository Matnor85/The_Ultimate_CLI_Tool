using System.ComponentModel.Design;

namespace The_Ultimate_CLI_Tool;

internal class Menu
{
    // Lösenordet för att töma high score listan. Använder en const string,
    // För man inte ska kunna ändra lösenordet.
    private const string HighScorePassword = "admin123";

    // I varje meny anropar jag olika metoder för att få en mer lättläst kod.
    public static void StartMenu()
    {
        bool run = true;
        while (run)
        {
            // Skapar jag en sting array för att kunna skriva ut det centrerat i konsolen.
            // Och justerar raderna i sidled med hjälp av PadRight(10) för jämnare placering.
            Console.Clear();
            Console.WriteLine("Welcome to The Ultimate CLI Tool!");
            Console.WriteLine("");
            Console.WriteLine("[1] - Up Coming soon");
            Console.WriteLine("[2] - Up Coming soon");
            Console.WriteLine("[3] - Up Coming soon");
            Console.WriteLine("[4] - Up Coming soon");
            Console.WriteLine("[5] - Exit");

            
            Console.Write("Select an option: ");
            Console.WriteLine("\n\n\n\n\nCLI CMD: Ctrl + X");
            //Console.SetCursorPosition(18, Console.CursorTop - 6);
            Console.CursorVisible = false;
            // Här skriver jag ut det centrerat i konsolen.

            // Gör ett menyval utan att trycka på Enter
            ConsoleKeyInfo key = Console.ReadKey(true);
            var keyInfo = Console.ReadKey(true);
            Management start = new Management();
            // Kontrollera Ctrl+E för att öppna editorn
            if ((keyInfo.Modifiers & ConsoleModifiers.Control) != 0 && keyInfo.Key == ConsoleKey.X)
            {
                CreateNewFile();
            }

            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    //FileManagement();
                    CreateNewFile();
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    break;

                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    Exit();
                    break;

                // Ifall man skulle råka trycka på något annat än det som finns som meny val.
                default:
                    Console.Clear();
                    Console.WriteLine("Wrong choise! Please try again");
                    // Detta ger spelaren lite tid att läsa felmeddelandet innan man hoppar tillbaka till meny sidan man var på.
                    Thread.Sleep(1300);
                    break;
            }
        }
    }

    private static void FileManagement()
    {
        bool run = true;
        while (run)
        {
            Console.Clear();
            Console.WriteLine("----- File Managemen -----");
            Console.WriteLine("");
            Console.WriteLine("[1] - Create New File");
            Console.WriteLine("[2] - Open");
            Console.WriteLine("[3] - Edit");
            Console.WriteLine("[4] - Return");

            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {

                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    CreateNewFile();
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    OpenFile();
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    EditFile();
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Console.Clear();
                    run = false;
                    return;

                default:
                    Console.Clear();
                    Console.WriteLine("Wrong choise! Please try again");
                    Thread.Sleep(1300);
                    break;
            }
        }
    }

    private static void CreateNewFile()
    {
        
        Management explorer = new Management();
        string selectedFile = explorer.SelectFile();

        if (selectedFile != null)
        {
            Console.Clear();
            Console.WriteLine($"You selected: {Path.GetFileName(selectedFile)}");
            Console.WriteLine("\nContent:");
            Console.WriteLine(File.ReadAllText(selectedFile));
        }
        else
        {
            Console.WriteLine("No file selected.");
        }

        Console.WriteLine("\nPress any key to return...");
        Console.ReadKey();
    }

    private static void DeleteFile()
    {
        throw new NotImplementedException();
    }

    private static void SaveFile()
    {
        throw new NotImplementedException();
    }

    private static void EditFile()
    {
        Management explorer = new Management();
        string selectedFile = explorer.SelectFile();
        if (!string.IsNullOrEmpty(selectedFile))
        {
            explorer.EditFile(selectedFile);
        }
        else
        {
            Console.WriteLine("\nNo file selected.");
        }

    }

    private static void OpenFile()
    {
        Console.Clear();
        FileExplorer explorer = new FileExplorer();
        string selectedFile = explorer.SelectFile();
        if (!string.IsNullOrEmpty(selectedFile))
        {
            try
            {
                string content = File.ReadAllText(selectedFile);
                Console.WriteLine("\n--- File Content ---");
                Console.WriteLine(content);
                Console.WriteLine("--------------------\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError reading file: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("\nNo file selected.");
        }
    }
    static void Exit()
    {
        bool run = true;
        while (run)
        {
            Console.Clear();
            Console.WriteLine("----- Exit -----");
            Console.WriteLine("");
            Console.WriteLine("AreYouSure");
            Console.WriteLine("");
            Console.WriteLine("[1] - Yes");
            Console.WriteLine("[2] - No");

            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Console.Clear();
                    Console.WriteLine("ExitMessage");
                    Console.ReadKey(true);
                    Environment.Exit(0);
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    return;

                default:
                    Console.Clear();
                    Console.WriteLine("WrongInput1-2");
                    Thread.Sleep(1300);
                    break;
            }
        }
    }
}
