using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Linq;
using System.Threading;

namespace The_Ultimate_CLI_Tool;

public class Management
{
    private string _currentPath;
    private int _selectedIndex;
    private List<string> _entries;

    public Management()
    {
        // Starta i programmets nuvarande mapp
        _currentPath = @"C:\";
        _selectedIndex = 0;
        _entries = new List<string>();
    }

    public string SelectFile()
    {
        while (true)
        {
            UpdateEntries();
            Draw();

            // Läs hela ConsoleKeyInfo så vi kan använda Modifiers + Key
            var keyInfo = Console.ReadKey(true);

            // Kontrollera Ctrl+E för att öppna editorn
            if ((keyInfo.Modifiers & ConsoleModifiers.Control) != 0 && keyInfo.Key == ConsoleKey.E)
            {
                // Skydda mot att försöka editera ".." eller tom lista
                if (_entries.Count > 0 && _selectedIndex > 0)
                {
                    EditFile(_entries[_selectedIndex]);
                    // Efter redigering: uppdatera visningen och fortsätt i explorer
                    UpdateEntries();
                    continue;
                }
            }

            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    _selectedIndex = (_selectedIndex > 0) ? _selectedIndex - 1 : _entries.Count - 1;
                    break;

                case ConsoleKey.DownArrow:
                    _selectedIndex = (_selectedIndex < _entries.Count - 1) ? _selectedIndex + 1 : 0;
                    break;

                case ConsoleKey.LeftArrow:
                    // Gå ett steg upp i mapphierarkin
                    var parent = Directory.GetParent(_currentPath);
                    if (parent != null)
                    {
                        _currentPath = parent.FullName;
                        _selectedIndex = 0;
                    }
                    break;

                case ConsoleKey.RightArrow: //Enter
                    // Om användaren valt ".." (Gå tillbaka)
                    if (_selectedIndex == 0)
                    {
                        var parent2 = Directory.GetParent(_currentPath);
                        if (parent2 != null)
                        {
                            _currentPath = parent2.FullName;
                            _selectedIndex = 0;
                        }
                    }
                    else
                    {
                        string selectedPath = _entries[_selectedIndex];

                        if (Directory.Exists(selectedPath))
                        {
                            // Om det är en mapp: Gå in i den
                            _currentPath = selectedPath;
                            _selectedIndex = 0;
                        }
                        else
                        {
                            // Om det är en fil: öppna/editera filen här (returnera inte)
                            // Använd befintlig EditFile som returnerar när användaren trycker ESC i editorn.
                            EditFile(selectedPath);
                            // Efter att användaren stängt editorn återgår vi till filutforskaren,
                            // och uppdaterar listan (i fall filen ändrats/skapat/raderats).
                            UpdateEntries();
                            // Håll kvar i loop — vi returnerar bara när användaren trycker Escape i utforskaren.
                        }
                    }
                    break;


                case ConsoleKey.Delete:
                    // Ta bort den valda filen eller mappen
                    Console.Clear();
                    Console.WriteLine("Are you shore that you wanna delete this file?");
                    Console.WriteLine("[Y] - Yes");
                    Console.WriteLine("[N] - No");
                    Console.WriteLine("Your choice: ");
                    var input = Console.ReadKey(true).Key;
                    switch (input)
                    {
                        case ConsoleKey.Y:
                            if (_selectedIndex > 0)
                            {
                                string pathToDelete = _entries[_selectedIndex];
                                try
                                {
                                    if (Directory.Exists(pathToDelete))
                                    {
                                        Directory.Delete(pathToDelete, true); // Ta bort mappen och dess innehåll
                                    }
                                    else if (File.Exists(pathToDelete))
                                    {
                                        File.Delete(pathToDelete); // Ta bort filen
                                    }
                                    // Uppdatera listan efter borttagning
                                    UpdateEntries();
                                    _selectedIndex = Math.Min(_selectedIndex, _entries.Count - 1);
                                }
                                catch (Exception ex)
                                {
                                    Console.Clear();
                                    Console.WriteLine($"Error deleting item: {ex.Message}");
                                    Console.WriteLine("Press any key to continue...");
                                    Console.ReadKey(true);
                                }
                            }
                            break;

                        default:
                            continue;
                    }

                    break;

                case ConsoleKey.N:
                    // Skapa en ny fil i den aktuella mappen
                    Console.Clear();
                    Console.Write("Enter new file name: ");
                    string newFileName = Console.ReadLine()!;
                    if (!string.IsNullOrWhiteSpace(newFileName))
                    {
                        string newFilePath = Path.Combine(_currentPath, newFileName);
                        try
                        {
                            if (Directory.Exists(newFilePath))
                            {
                                throw new IOException("A directory with that name already exists.");
                            }
                            File.Create(newFilePath).Dispose(); // Skapa och stäng filen direkt
                            UpdateEntries();
                        }
                        catch (Exception ex)
                        {
                            Console.Clear();
                            Console.WriteLine($"Error creating file: {ex.Message}");
                            Console.WriteLine("Press any key to continue...");
                            Console.ReadKey(true);
                        }
                    }
                    break;

                case ConsoleKey.Escape:
                    // Endast här lämnar vi filutforskaren och återvänder till startmenyn
                    return null; // Avbryt / gå tillbaka till meny
            }
        }
    }

    private void UpdateEntries()
    {
        _entries.Clear();
        // 1. Lägg alltid till "Tillbaka" längst upp
        _entries.Add("..");

        // 2. Hämta mappar först, sen filer (sorterat alfabetiskt)
        var dirs = Directory.GetDirectories(_currentPath).OrderBy(d => d).ToList();
        var files = Directory.GetFiles(_currentPath).OrderBy(f => f).ToList();

        _entries.AddRange(dirs);
        _entries.AddRange(files);
    }

    private void Draw()
    {
        Console.Clear();
        Console.WriteLine($"Current Path: {_currentPath}");
        Console.WriteLine(new string('-', Console.WindowWidth));

        for (int i = 0; i < _entries.Count; i++)
        {
            string displayName;
            if (i == 0)
            {
                displayName = "[ Back / Tillbaka ]";
            }
            else
            {
                // Visa bara namnet, inte hela sökvägen
                string name = Path.GetFileName(_entries[i]);
                // Lägg till en symbol för att skilja på mapp och fil
                displayName = Directory.Exists(_entries[i]) ? $"[Folder] {name}" : $"         {name}";
            }

            if (i == _selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine($"¤-> {displayName} <-¤");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine($"  {displayName}");
            }
        }
        Console.WriteLine("\nAdd File (N)  ¤  Remove File (Delete)  ¤  Edit File Ctrl + E");
        Console.WriteLine("Navigation:\nDown - Arrow Down  ¤  Up - Arrow Up  ¤  Back - Arrow Left  ¤  Forward - Arrow Right");
    }
    public void EditFile(string filePath)
    {
        Console.Clear();
        // Läs in filens innehåll
        List<string> lines = new List<string>();
        if (File.Exists(filePath))
        {
            lines.AddRange(File.ReadAllLines(filePath));
        }
        else
        {
            lines.Add(""); // Börja med en tom rad om filen är ny
        }

        int cursorY = 0;
        int cursorX = 0;
        int topLine = 0; // index of first displayed line
        bool editing = true;

        while (editing)
        {
            Console.Clear();
            Console.WriteLine($"--- Editing: {Path.GetFileName(filePath)} ---");
            Console.WriteLine("Use arrows to move. Press ESC to save and exit.");
            Console.WriteLine(new string('-', 30));

            int headerLines = 4; // 3 plus one extra margin
            int visibleRows = Math.Max(1, Console.WindowHeight - headerLines);

            // ensure topLine keeps cursor visible
            if (cursorY < topLine) topLine = cursorY;
            if (cursorY >= topLine + visibleRows) topLine = cursorY - visibleRows + 1;

            // clamp topLine into valid range
            topLine = Math.Max(0, Math.Min(topLine, Math.Max(0, lines.Count - visibleRows)));

            // render only visible slice
            for (int i = 0; i < visibleRows; i++)
            {
                int lineIndex = topLine + i;
                if (lineIndex < lines.Count)
                    Console.WriteLine(lines[lineIndex]);
                else
                    Console.WriteLine();
            }

            // compute screen Y (must be within 0..WindowHeight-1)
            int screenY = (cursorY - topLine) + (headerLines - 1); // headerLines-1 places cursor below headers
            screenY = Math.Max(0, Math.Min(screenY, Console.WindowHeight - 1));
            int screenX = Math.Max(0, Math.Min(cursorX, Console.BufferWidth - 1));

            Console.SetCursorPosition(screenX, screenY);

            // 2. Läs in tangenttryckning
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);

            // 3. Hantera navigering och redigering
            switch (keyInfo.Key)
            {
                case ConsoleKey.UpArrow:
                    if (cursorY > 0) cursorY--;
                    break;
                case ConsoleKey.DownArrow:
                    if (cursorY < lines.Count - 1) cursorY++;
                    break;
                case ConsoleKey.LeftArrow:
                    if (cursorX > 0) cursorX--;
                    break;
                case ConsoleKey.RightArrow:
                    if (cursorX < lines[cursorY].Length) cursorX++;
                    break;
                case ConsoleKey.Home:
                    cursorX = 0;
                    break;
                case ConsoleKey.End:
                    cursorX = lines[cursorY].Length;
                    break;
                case ConsoleKey.PageUp:
                    cursorY = Math.Max(0, cursorY - 10);
                    break;
                case ConsoleKey.PageDown:
                    cursorY = Math.Min(lines.Count - 1, cursorY + 10);
                    break;
                case ConsoleKey.Enter:
                    // Dela raden vid markören och skapa en ny rad under
                    string currentLine = lines[cursorY];
                    lines[cursorY] = currentLine.Substring(0, cursorX);
                    lines.Insert(cursorY + 1, currentLine.Substring(cursorX));
                    cursorY++;
                    cursorX = 0;
                    break;
                case ConsoleKey.Backspace:
                    if (cursorX > 0)
                    {
                        lines[cursorY] = lines[cursorY].Remove(cursorX - 1, 1);
                        cursorX--;
                    }
                    else if (cursorY > 0)
                    {
                        // Slå ihop raden med raden ovanför
                        cursorX = lines[cursorY - 1].Length;
                        lines[cursorY - 1] += lines[cursorY];
                        lines.RemoveAt(cursorY);
                        cursorY--;
                    }
                    break;
                case ConsoleKey.Delete:
                    if (cursorX < lines[cursorY].Length)
                    {
                        lines[cursorY] = lines[cursorY].Remove(cursorX, 1);
                    }
                    else if (cursorY < lines.Count - 1)
                    {
                        // Slå ihop med raden under
                        lines[cursorY] += lines[cursorY + 1];
                        lines.RemoveAt(cursorY + 1);
                    }
                    break;
                case ConsoleKey.Escape:
                    editing = false;
                    break;
                default:
                    // Hantera vanliga tecken (textinmatning)
                    if (!char.IsControl(keyInfo.KeyChar))
                    {
                        lines[cursorY] = lines[cursorY].Insert(cursorX, keyInfo.KeyChar.ToString());
                        cursorX++;
                    }
                    break;
            }

            // Säkerställ att markören inte hamnar utanför radens gränser
            if (cursorY >= lines.Count) cursorY = lines.Count - 1;
            if (cursorX > lines[cursorY].Length) cursorX = lines[cursorY].Length;
        }

        // Spara ändringarna till filen
        try
        {
            File.WriteAllLines(filePath, lines); // Använd WriteAllLines för att spara den editerade texten
            Console.Clear();
            Console.WriteLine("\nFile saved successfully!");
            Thread.Sleep(1000);
        }
        catch (Exception ex)
        {
            Console.Clear();
            Console.WriteLine($"\nError saving file: {ex.Message}");
            Console.ReadKey();
        }
    }
    //{
    //    Console.Clear();
    //    Console.WriteLine($"--- Editing: {Path.GetFileName(filePath)} ---");
    //    Console.WriteLine("Type your text below. Press ENTER to add a line.");
    //    Console.WriteLine("Type 'SAVE' on a new line to exit and save.");
    //    Console.WriteLine(new string('-', 30));

    //    List<string> lines = new List<string>();
    //    bool typing = true;

    //    while (typing)
    //    {
    //        string input = Console.ReadLine();
    //        if (input.ToUpper() == "SAVE")
    //        {
    //            typing = false;
    //        }
    //        else
    //        {
    //            lines.Add(input);
    //        }
    //    }

    //    try
    //    {
    //        // Skriver över filen med de nya raderna
    //        File.AppendAllLines(filePath, lines);
    //        Console.WriteLine("\nFile saved successfully!");
    //        Thread.Sleep(1000);
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine($"Error saving file: {ex.Message}");
    //        Console.ReadKey();
    //    }
    //}
}
