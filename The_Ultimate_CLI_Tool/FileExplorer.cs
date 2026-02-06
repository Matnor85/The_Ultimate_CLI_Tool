using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace The_Ultimate_CLI_Tool;

public class FileExplorer
{
    private string _currentPath;
    private int _selectedIndex;
    private List<string> _entries;

    public FileExplorer()
    {
        _currentPath = Directory.GetCurrentDirectory(); // Start in the current directory
        _selectedIndex = 0; // Start with the first entry selected
        _entries = new List<string>(); // Will hold the current directory's files and folders
    }
    public string SelectFile()
    {
        while (true)
        {
            Console.Clear();
            _entries.Clear();
            _entries.AddRange(Directory.GetFileSystemEntries(_currentPath));
            for (int i = 0; i < _entries.Count; i++)
            {
                if (i == _selectedIndex)
                    Console.BackgroundColor = ConsoleColor.Gray;
                /*Console.ForegroundColor = ConsoleColor.Black*/;
                Console.WriteLine(Path.GetFileName(_entries[i]));
                Console.ResetColor();
            }
            var key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    _selectedIndex = (_selectedIndex > 0) ? _selectedIndex - 1 : _entries.Count - 1;
                    break;
                case ConsoleKey.DownArrow:
                    _selectedIndex = (_selectedIndex < _entries.Count - 1) ? _selectedIndex + 1 : 0;
                    break;
                case ConsoleKey.Enter:
                    string path = _entries[_selectedIndex];
                    if (Directory.Exists(path))
                    {
                        _currentPath = path;
                        _selectedIndex = 0;
                        break;
                    }
                    else
                    {
                        return path;
                    }
                case ConsoleKey.Escape:
                    return null!;
            }
        }
    }
}
