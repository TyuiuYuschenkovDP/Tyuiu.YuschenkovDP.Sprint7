using System.ComponentModel;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4;

partial class FormLibrary_YDP
{
    private readonly Container components_YDP = new Container();
    private readonly TextBox textBoxSearch_YDP = new TextBox();
    private readonly ComboBox comboBoxAvailability_YDP = new ComboBox();
    private readonly ComboBox comboBoxSort_YDP = new ComboBox();
    private readonly DataGridView gridBooks_YDP = new DataGridView();
    private readonly Label labelStatistics_YDP = new Label();
    private readonly Chart chartBooks_YDP = new Chart();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components_YDP.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        Name = "FormLibrary_YDP";
        Text = "Библиотека";
        ClientSize = new Size(1110, 655);
        MinimumSize = new Size(920, 580);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;

        MenuStrip menuMain_YDP = new MenuStrip { Name = "menuMain_YDP", TabIndex = 0 };
        ToolStripMenuItem menuFile_YDP = new ToolStripMenuItem("Файл") { Name = "menuFile_YDP" };
        ToolStripMenuItem menuOpenCsv_YDP = new ToolStripMenuItem("Открыть CSV") { Name = "menuOpenCsv_YDP" };
        ToolStripMenuItem menuSaveCsv_YDP = new ToolStripMenuItem("Сохранить") { Name = "menuSaveCsv_YDP" };
        ToolStripMenuItem menuHelp_YDP = new ToolStripMenuItem("Справка") { Name = "menuHelp_YDP" };
        ToolStripMenuItem menuGuide_YDP = new ToolStripMenuItem("Руководство") { Name = "menuGuide_YDP" };
        ToolStripMenuItem menuAbout_YDP = new ToolStripMenuItem("О программе") { Name = "menuAbout_YDP" };
        menuFile_YDP.DropDownItems.Add(menuOpenCsv_YDP);
        menuFile_YDP.DropDownItems.Add(menuSaveCsv_YDP);
        menuHelp_YDP.DropDownItems.Add(menuGuide_YDP);
        menuHelp_YDP.DropDownItems.Add(menuAbout_YDP);
        menuMain_YDP.Items.Add(menuFile_YDP);
        menuMain_YDP.Items.Add(menuHelp_YDP);
        MainMenuStrip = menuMain_YDP;

        FlowLayoutPanel panelCommands_YDP = new FlowLayoutPanel
        {
            Name = "panelCommands_YDP",
            Dock = DockStyle.Top,
            Height = 42,
            Padding = new Padding(6, 4, 6, 4),
            WrapContents = false,
            TabIndex = 1
        };
        Button buttonOpenCsv_YDP = new Button { Name = "buttonOpenCsv_YDP", Text = "Открыть CSV", Size = new Size(118, 27), TabIndex = 0 };
        Button buttonSaveCsv_YDP = new Button { Name = "buttonSaveCsv_YDP", Text = "Сохранить", Size = new Size(118, 27), TabIndex = 1 };
        Button buttonAddBook_YDP = new Button { Name = "buttonAddBook_YDP", Text = "Добавить книгу", Size = new Size(135, 27), TabIndex = 2 };
        Button buttonEditBook_YDP = new Button { Name = "buttonEditBook_YDP", Text = "Редактировать", Size = new Size(135, 27), TabIndex = 3 };
        panelCommands_YDP.Controls.Add(buttonOpenCsv_YDP);
        panelCommands_YDP.Controls.Add(buttonSaveCsv_YDP);
        panelCommands_YDP.Controls.Add(buttonAddBook_YDP);
        panelCommands_YDP.Controls.Add(buttonEditBook_YDP);

        TableLayoutPanel panelFilters_YDP = new TableLayoutPanel
        {
            Name = "panelFilters_YDP",
            Dock = DockStyle.Top,
            Height = 54,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(6, 0, 6, 6),
            TabIndex = 2
        };
        panelFilters_YDP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        panelFilters_YDP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        panelFilters_YDP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        panelFilters_YDP.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
        panelFilters_YDP.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        Label labelSearch_YDP = new Label { Name = "labelSearch_YDP", Text = "Поиск", AutoSize = true };
        Label labelAvailability_YDP = new Label { Name = "labelAvailability_YDP", Text = "Наличие", AutoSize = true };
        Label labelSort_YDP = new Label { Name = "labelSort_YDP", Text = "Сортировка", AutoSize = true };
        textBoxSearch_YDP.Name = "textBoxSearch_YDP";
        textBoxSearch_YDP.Dock = DockStyle.Fill;
        textBoxSearch_YDP.TabIndex = 0;
        comboBoxAvailability_YDP.Name = "comboBoxAvailability_YDP";
        comboBoxAvailability_YDP.Dock = DockStyle.Fill;
        comboBoxAvailability_YDP.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxAvailability_YDP.Items.AddRange(new string[] { "Все книги", "В библиотеке", "На руках" });
        comboBoxAvailability_YDP.SelectedIndex = 0;
        comboBoxAvailability_YDP.TabIndex = 1;
        comboBoxSort_YDP.Name = "comboBoxSort_YDP";
        comboBoxSort_YDP.Dock = DockStyle.Fill;
        comboBoxSort_YDP.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxSort_YDP.Items.AddRange(new string[] { "По названию", "По автору", "Сначала дорогие" });
        comboBoxSort_YDP.SelectedIndex = 0;
        comboBoxSort_YDP.TabIndex = 2;
        panelFilters_YDP.Controls.Add(labelSearch_YDP, 0, 0);
        panelFilters_YDP.Controls.Add(textBoxSearch_YDP, 0, 1);
        panelFilters_YDP.Controls.Add(labelAvailability_YDP, 1, 0);
        panelFilters_YDP.Controls.Add(comboBoxAvailability_YDP, 1, 1);
        panelFilters_YDP.Controls.Add(labelSort_YDP, 2, 0);
        panelFilters_YDP.Controls.Add(comboBoxSort_YDP, 2, 1);

        gridBooks_YDP.Name = "gridBooks_YDP";
        gridBooks_YDP.Dock = DockStyle.Fill;
        gridBooks_YDP.ReadOnly = true;
        gridBooks_YDP.AllowUserToAddRows = false;
        gridBooks_YDP.AllowUserToDeleteRows = false;
        gridBooks_YDP.MultiSelect = false;
        gridBooks_YDP.RowHeadersVisible = false;
        gridBooks_YDP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridBooks_YDP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridBooks_YDP.BackgroundColor = SystemColors.Window;
        gridBooks_YDP.Columns.Add("columnAuthor_YDP", "Автор");
        gridBooks_YDP.Columns.Add("columnTitle_YDP", "Название");
        gridBooks_YDP.Columns.Add("columnPrice_YDP", "Цена, ₽");
        gridBooks_YDP.Columns.Add("columnReader_YDP", "Читатель");
        gridBooks_YDP.Columns.Add("columnIssued_YDP", "Дата выдачи");
        gridBooks_YDP.Columns.Add("columnReturned_YDP", "Дата возврата");
        foreach (DataGridViewColumn column in gridBooks_YDP.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        gridBooks_YDP.Columns[0].FillWeight = 120;
        gridBooks_YDP.Columns[1].FillWeight = 165;
        gridBooks_YDP.Columns[2].FillWeight = 70;
        gridBooks_YDP.Columns[3].FillWeight = 130;
        gridBooks_YDP.Columns[2].DefaultCellStyle.Format = "N2";
        gridBooks_YDP.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        gridBooks_YDP.Columns[4].MinimumWidth = 100;
        gridBooks_YDP.Columns[5].MinimumWidth = 110;

        labelStatistics_YDP.Name = "labelStatistics_YDP";
        labelStatistics_YDP.Dock = DockStyle.Fill;
        labelStatistics_YDP.TextAlign = ContentAlignment.MiddleLeft;

        chartBooks_YDP.Name = "chartBooks_YDP";
        chartBooks_YDP.Dock = DockStyle.Fill;
        ChartArea chartAreaBooks_YDP = new ChartArea("chartAreaBooks_YDP");
        chartAreaBooks_YDP.AxisX.Interval = 1;
        chartAreaBooks_YDP.AxisX.MajorGrid.Enabled = false;
        chartAreaBooks_YDP.AxisY.Title = "Стоимость, ₽";
        chartAreaBooks_YDP.AxisY.LabelStyle.Format = "N0";
        chartBooks_YDP.ChartAreas.Add(chartAreaBooks_YDP);
        chartBooks_YDP.Titles.Add(new Title("Стоимость книг по авторам") { Name = "titleBooks_YDP" });
        Series seriesBooks_YDP = new Series("seriesBooks_YDP");
        seriesBooks_YDP.ChartType = SeriesChartType.Column;
        seriesBooks_YDP.ChartArea = chartAreaBooks_YDP.Name;
        seriesBooks_YDP.XValueType = ChartValueType.String;
        seriesBooks_YDP.IsXValueIndexed = true;
        chartBooks_YDP.Series.Add(seriesBooks_YDP);

        TableLayoutPanel panelResults_YDP = new TableLayoutPanel
        {
            Name = "panelResults_YDP",
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(6, 0, 6, 6),
            TabIndex = 3
        };
        panelResults_YDP.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panelResults_YDP.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        panelResults_YDP.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        panelResults_YDP.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        panelResults_YDP.Controls.Add(gridBooks_YDP, 0, 0);
        panelResults_YDP.Controls.Add(labelStatistics_YDP, 0, 1);
        panelResults_YDP.Controls.Add(chartBooks_YDP, 0, 2);
        Controls.Add(panelResults_YDP);
        Controls.Add(panelFilters_YDP);
        Controls.Add(panelCommands_YDP);
        Controls.Add(menuMain_YDP);

        ToolTip toolTipActions_YDP = new ToolTip();
        components_YDP.Add(toolTipActions_YDP, nameof(toolTipActions_YDP));
        toolTipActions_YDP.SetToolTip(buttonOpenCsv_YDP, "Открыть каталог книг из CSV");
        toolTipActions_YDP.SetToolTip(buttonSaveCsv_YDP, "Сохранить весь каталог в CSV");
        toolTipActions_YDP.SetToolTip(buttonAddBook_YDP, "Добавить книгу в каталог");
        toolTipActions_YDP.SetToolTip(buttonEditBook_YDP, "Изменить выбранную книгу или отметить возврат");
        toolTipActions_YDP.SetToolTip(gridBooks_YDP, "Дважды щёлкните строку для редактирования");
        toolTipActions_YDP.SetToolTip(textBoxSearch_YDP, "Введите часть названия, имени автора или ФИО читателя");
        toolTipActions_YDP.SetToolTip(comboBoxAvailability_YDP, "Показать книги в библиотеке или на руках");
        toolTipActions_YDP.SetToolTip(comboBoxSort_YDP, "Выбрать порядок строк таблицы");

        menuOpenCsv_YDP.Click += OpenCsv_Click;
        menuSaveCsv_YDP.Click += SaveCsv_Click;
        menuGuide_YDP.Click += Guide_Click;
        menuAbout_YDP.Click += About_Click;
        buttonOpenCsv_YDP.Click += OpenCsv_Click;
        buttonSaveCsv_YDP.Click += SaveCsv_Click;
        buttonAddBook_YDP.Click += AddBook_Click;
        buttonEditBook_YDP.Click += EditBook_Click;
        gridBooks_YDP.CellDoubleClick += GridBooks_DoubleClick;
        textBoxSearch_YDP.TextChanged += FiltersChanged;
        comboBoxAvailability_YDP.SelectedIndexChanged += FiltersChanged;
        comboBoxSort_YDP.SelectedIndexChanged += FiltersChanged;
        FormClosing += FormLibrary_Closing;
        ResumeLayout(true);
    }
}
