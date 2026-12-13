using System.Globalization;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4.Lib;

public static class BookService
{
    public static double Price(string[] row)
    {
        string amount = row[2].Replace(',', '.');
        double price = double.Parse(amount, CultureInfo.InvariantCulture);
        if (price >= 0 && price <= double.MaxValue)
            return price;
        throw new FormatException("Цена должна быть числом от нуля.");
    }

    public static void CheckBook(string[] row)
    {
        if (row[0].Trim() == "" || row[1].Trim() == "")
            throw new FormatException("Заполните автора и название.");

        try
        {
            row[2] = Price(row).ToString(CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException("Введите цену числом от нуля.");
        }

        if (row[3] == "" && row[4] == "" && row[5] == "")
            return;

        if (row[3].Trim() == "" || row[4] == "")
            throw new FormatException("Для выдачи укажите ФИО читателя и дату выдачи.");

        DateTime issued;
        DateTime returned;
        try
        {
            issued = DateTime.ParseExact(row[4], "dd.MM.yyyy", CultureInfo.InvariantCulture);
            if (row[5] == "")
                return;
            returned = DateTime.ParseExact(row[5], "dd.MM.yyyy", CultureInfo.InvariantCulture);
        }
        catch (FormatException)
        {
            throw new FormatException("Введите даты в формате ДД.ММ.ГГГГ.");
        }
        if (returned < issued)
            throw new FormatException("Дата возврата раньше даты выдачи.");
    }

    public static List<string[]> Find(List<string[]> books, string search, int filter)
    {
        List<string[]> result = new List<string[]>();
        search = search.Trim().ToLower();
        foreach (string[] row in books)
        {
            bool onLoan = row[4] != "" && row[5] == "";
            if (filter == 1 && onLoan)
                continue;
            if (filter == 2 && !onLoan)
                continue;

            string text = string.Join(" ", row);
            if (text.ToLower().Contains(search))
                result.Add(row);
        }
        return result;
    }

    public static void Sort(List<string[]> rows, int sort)
    {
        for (int i = 0; i < rows.Count - 1; i++)
        {
            for (int j = 0; j < rows.Count - i - 1; j++)
            {
                if (ComesAfter(rows[j], rows[j + 1], sort))
                {
                    string[] row = rows[j];
                    rows[j] = rows[j + 1];
                    rows[j + 1] = row;
                }
            }
        }
    }

    private static bool ComesAfter(string[] first, string[] second, int sort)
    {
        if (sort == 1)
        {
            int authorOrder = string.Compare(first[0], second[0], true);
            if (authorOrder != 0)
                return authorOrder > 0;
        }

        if (sort == 2)
        {
            double firstPrice = Price(first);
            double secondPrice = Price(second);
            if (firstPrice != secondPrice)
                return firstPrice < secondPrice;
        }

        return string.Compare(first[1], second[1], true) > 0;
    }

    public static List<string> Authors(List<string[]> books)
    {
        List<string> authors = new List<string>();
        foreach (string[] row in books)
        {
            bool exists = false;
            foreach (string name in authors)
            {
                if (name.ToLower() == row[0].ToLower())
                {
                    exists = true;
                    break;
                }
            }
            if (!exists)
                authors.Add(row[0]);
        }
        return authors;
    }

    public static double[] Statistics(List<string[]> books)
    {
        if (books.Count == 0)
            return new double[4];

        double sum = 0;
        double min = Price(books[0]);
        double max = min;
        foreach (string[] row in books)
        {
            double price = Price(row);
            sum += price;
            if (price < min)
                min = price;
            if (price > max)
                max = price;
        }
        return new double[] { sum, sum / books.Count, min, max };
    }
}
