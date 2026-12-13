using System.Text;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4.Lib;

public static class BookCsv
{
    private const string Header = "Автор;Название;Цена;Читатель;Дата выдачи;Дата возврата";
    private const string OldHeader = "Автор;Название;Год;Цена;Билет;Читатель;Дата выдачи;Дата возврата";

    public static List<string[]> Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0 || (lines[0] != Header && lines[0] != OldHeader))
            throw new FormatException("Заголовок CSV не соответствует формату приложения.");

        List<string[]> books = new List<string[]>();
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            int rowNumber = i + 1;
            string row = lines[i];
            string[] fields = row.Split(';');
            if (row.Contains('"'))
            {
                fields = ReadQuotedRow(row);
                while (fields.Length == 0 && i + 1 < lines.Length)
                {
                    i++;
                    row += Environment.NewLine + lines[i];
                    fields = ReadQuotedRow(row);
                }
            }

            if (lines[0] == OldHeader)
            {
                if (fields.Length != 8)
                    throw new FormatException($"Строка {rowNumber} не соответствует заголовку.");
                fields = new string[] { fields[0], fields[1], fields[3], fields[5], fields[6], fields[7] };
            }
            if (fields.Length != 6)
                throw new FormatException($"Строка {rowNumber}: должно быть шесть столбцов.");

            try
            {
                BookService.CheckBook(fields);
            }
            catch (FormatException error)
            {
                throw new FormatException($"Строка {rowNumber}. {error.Message}");
            }
            books.Add(fields);
        }
        return books;
    }

    private static string[] ReadQuotedRow(string row)
    {
        List<string> fields = new List<string>();
        StringBuilder text = new StringBuilder();
        bool quoted = false;
        for (int i = 0; i < row.Length; i++)
        {
            char symbol = row[i];
            if (symbol == '"')
            {
                if (quoted && i + 1 < row.Length && row[i + 1] == '"')
                {
                    text.Append('"');
                    i++;
                }
                else
                    quoted = !quoted;
            }
            else if (symbol == ';' && !quoted)
            {
                fields.Add(text.ToString());
                text.Clear();
            }
            else
                text.Append(symbol);
        }

        if (quoted)
            return new string[0];
        fields.Add(text.ToString());
        return fields.ToArray();
    }

    public static void Save(string path, List<string[]> books)
    {
        string[] lines = new string[books.Count + 1];
        lines[0] = Header;
        for (int row = 0; row < books.Count; row++)
        {
            string[] fields = new string[6];
            for (int column = 0; column < fields.Length; column++)
            {
                string text = books[row][column];
                if (text.Contains(';') || text.Contains('"') || text.Contains('\n') || text.Contains('\r'))
                    text = "\"" + text.Replace("\"", "\"\"") + "\"";
                fields[column] = text;
            }
            lines[row + 1] = string.Join(';', fields);
        }
        File.WriteAllText(path, string.Join(Environment.NewLine, lines));
    }
}
