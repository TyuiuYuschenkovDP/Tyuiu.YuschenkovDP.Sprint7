using Tyuiu.YuschenkovDP.Sprint7.Project.V4.Lib;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4;

internal class FormBookEdit_YDP : Form
{
    private readonly TextBox[] fields = new TextBox[6];
    private readonly ToolTip toolTipBook_YDP = new ToolTip();

    public string[] Row = new string[6];

    public FormBookEdit_YDP()
    {
        Name = "FormBookEdit_YDP";
        Text = "Новая книга";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(495, 247);
        MinimumSize = Size;

        string[] names = { "Author", "Title", "Price", "Reader", "Issued", "Returned" };
        string[] captions = { "Автор", "Название", "Цена, ₽",
            "ФИО читателя", "Дата выдачи", "Дата возврата" };
        string[] hints = { "Фамилия и инициалы автора", "Название книги", "Цена в рублях, например 450,50",
            "ФИО читателя, которому выдана книга", "Дата выдачи в формате ДД.ММ.ГГГГ",
            "При возврате введите дату в формате ДД.ММ.ГГГГ" };

        for (int i = 0; i < fields.Length; i++)
        {
            int y = 12 + i * 32;
            Label labelField_YDP = new Label
            {
                Name = "label" + names[i] + "_YDP",
                Text = captions[i],
                Location = new Point(14, y + 4),
                AutoSize = true
            };
            TextBox textBoxField_YDP = new TextBox
            {
                Name = "textBox" + names[i] + "_YDP",
                AccessibleName = captions[i],
                Location = new Point(167, y),
                Width = 313,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                TabIndex = i
            };
            if (i == 4 || i == 5)
                textBoxField_YDP.PlaceholderText = "ДД.ММ.ГГГГ";

            fields[i] = textBoxField_YDP;
            toolTipBook_YDP.SetToolTip(textBoxField_YDP, hints[i]);
            Controls.Add(labelField_YDP);
            Controls.Add(textBoxField_YDP);
        }

        Button buttonSaveBook_YDP = new Button
        {
            Name = "buttonSaveBook_YDP",
            Text = "Сохранить",
            Location = new Point(282, 206),
            Size = new Size(96, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            TabIndex = 6
        };
        Button buttonCancelBook_YDP = new Button
        {
            Name = "buttonCancelBook_YDP",
            Text = "Отмена",
            Location = new Point(384, 206),
            Size = new Size(96, 27),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
            TabIndex = 7,
            DialogResult = DialogResult.Cancel
        };
        toolTipBook_YDP.SetToolTip(buttonSaveBook_YDP, "Сохранить книгу в каталоге");
        toolTipBook_YDP.SetToolTip(buttonCancelBook_YDP, "Закрыть окно без изменений");
        buttonSaveBook_YDP.Click += SaveBook_Click;
        Controls.Add(buttonSaveBook_YDP);
        Controls.Add(buttonCancelBook_YDP);
        AcceptButton = buttonSaveBook_YDP;
        CancelButton = buttonCancelBook_YDP;
    }

    public void FillBook(string[] book)
    {
        Text = "Редактирование книги";
        for (int i = 0; i < fields.Length; i++)
            fields[i].Text = book[i];
    }

    private void SaveBook_Click(object? sender, EventArgs e)
    {
        for (int i = 0; i < fields.Length; i++)
            Row[i] = fields[i].Text.Trim();

        try
        {
            BookService.CheckBook(Row);
        }
        catch (FormatException error)
        {
            MessageBox.Show(this, error.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            toolTipBook_YDP.Dispose();
        base.Dispose(disposing);
    }
}
