using Tyuiu.YuschenkovDP.Sprint7.Project.V4.Lib;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4;

internal partial class FormLibrary_YDP : Form
{
    private List<string[]> books = new List<string[]>();
    private List<string[]> shownBooks = new List<string[]>();
    private bool unsaved;

    public FormLibrary_YDP()
    {
        InitializeComponent();
        RefreshBooks();
    }

    private void OpenCsv_Click(object? sender, EventArgs e)
    {
        using (OpenFileDialog openCsv_YDP = new OpenFileDialog())
        {
            openCsv_YDP.Title = "Открыть каталог книг";
            openCsv_YDP.Filter = "Файлы CSV (*.csv)|*.csv";
            if (openCsv_YDP.ShowDialog(this) == DialogResult.OK && ConfirmChanges())
                LoadFile(openCsv_YDP.FileName);
        }
    }

    private void LoadFile(string path)
    {
        try
        {
            books = BookCsv.Load(path);
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message, "Ошибка чтения CSV");
            return;
        }

        unsaved = false;
        RefreshBooks();
    }

    private void SaveCsv_Click(object? sender, EventArgs e)
    {
        SaveFile();
    }

    private bool SaveFile()
    {
        using (SaveFileDialog saveCsv_YDP = new SaveFileDialog())
        {
            saveCsv_YDP.Title = "Сохранить каталог книг";
            saveCsv_YDP.Filter = "Файлы CSV (*.csv)|*.csv";
            saveCsv_YDP.FileName = "Books.csv";
            if (saveCsv_YDP.ShowDialog(this) != DialogResult.OK)
                return false;

            try
            {
                BookCsv.Save(saveCsv_YDP.FileName, books);
                unsaved = false;
                return true;
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Ошибка сохранения CSV");
                return false;
            }
        }
    }

    private bool ConfirmChanges()
    {
        if (!unsaved)
            return true;

        DialogResult answer = MessageBox.Show(this, "Сохранить изменения?", Text, MessageBoxButtons.YesNoCancel);
        if (answer == DialogResult.Yes)
            return SaveFile();
        return answer == DialogResult.No;
    }

    private void FormLibrary_Closing(object? sender, FormClosingEventArgs e)
    {
        e.Cancel = !ConfirmChanges();
    }

    private void AddBook_Click(object? sender, EventArgs e)
    {
        using (FormBookEdit_YDP formBookEdit_YDP = new FormBookEdit_YDP())
        {
            if (formBookEdit_YDP.ShowDialog(this) != DialogResult.OK)
                return;
            books.Add(formBookEdit_YDP.Row);
        }

        unsaved = true;
        RefreshBooks();
    }

    private void EditBook_Click(object? sender, EventArgs e)
    {
        if (gridBooks_YDP.CurrentRow == null)
        {
            MessageBox.Show(this, "Выберите книгу в таблице.", Text);
            return;
        }
        EditBook(gridBooks_YDP.CurrentRow.Index);
    }

    private void GridBooks_DoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditBook(e.RowIndex);
    }

    private void EditBook(int rowIndex)
    {
        string[] selected = shownBooks[rowIndex];
        using (FormBookEdit_YDP formBookEdit_YDP = new FormBookEdit_YDP())
        {
            formBookEdit_YDP.FillBook(selected);
            if (formBookEdit_YDP.ShowDialog(this) != DialogResult.OK)
                return;
            books[books.IndexOf(selected)] = formBookEdit_YDP.Row;
        }
        unsaved = true;
        RefreshBooks();
    }

    private void FiltersChanged(object? sender, EventArgs e)
    {
        RefreshBooks();
    }

    private void RefreshBooks()
    {
        shownBooks = BookService.Find(books, textBoxSearch_YDP.Text, comboBoxAvailability_YDP.SelectedIndex);
        BookService.Sort(shownBooks, comboBoxSort_YDP.SelectedIndex);
        gridBooks_YDP.Rows.Clear();
        foreach (string[] row in shownBooks)
            gridBooks_YDP.Rows.Add(row[0], row[1], BookService.Price(row), row[3], row[4], row[5]);

        double[] stats = BookService.Statistics(shownBooks);
        labelStatistics_YDP.Text = $"Книг: {shownBooks.Count}    Сумма: {stats[0]:N2} ₽\n"
            + $"Средняя цена: {stats[1]:N2} ₽    Мин.: {stats[2]:N2} ₽    Макс.: {stats[3]:N2} ₽";

        chartBooks_YDP.Series[0].Points.Clear();
        foreach (string name in BookService.Authors(shownBooks))
        {
            double total = 0;
            foreach (string[] row in shownBooks)
            {
                if (row[0].ToLower() == name.ToLower())
                    total += BookService.Price(row);
            }
            chartBooks_YDP.Series[0].Points.AddXY(name, total);
        }
    }

    private void Guide_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Откройте каталог CSV или нажмите «Добавить книгу».\n"
            + "Укажите автора, название и цену. Для выданной книги добавьте ФИО читателя и дату выдачи.\n"
            + "Для изменения записи нажмите «Редактировать» или дважды щёлкните строку.\n"
            + "При возврате заполните дату возврата. Формат дат — ДД.ММ.ГГГГ.\n"
            + "Введите часть слова в поиск или выберите фильтр над таблицей.\n"
            + "Статистика и диаграмма учитывают видимые книги. «Сохранить» записывает весь каталог в CSV.",
            "Краткое руководство");
    }

    private void About_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this, "Библиотека\nСпринт 7, вариант 4\nЮщенков Данил Петрович", "О программе");
    }
}
