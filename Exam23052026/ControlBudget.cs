using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
namespace Exam23052026
{
    public partial class ControlBudget : Form
    {
        private readonly JsonDataService _service;
        private readonly Logger _logger;
        private Data data;
        private Timer timer = new Timer();
        public ControlBudget(JsonDataService service, Logger logger)
        {
            InitializeComponent();
            _service = service;
            _logger = logger;
            comboBoxCategory.Items.AddRange(
                new string[]
                {
                    "Все",
                    "Еда",
                    "Транспорт",
                    "Развлечения",
                    "Здоровье",
                    "Остальное"
                });
            LoadData();
            timer.Tick += Timer_Tick;
            timer.Start();
            _logger.Log("Запуск приложения");
            buttonAdd.Click += buttonAdd_Click;
            buttonDelete.Click += buttonDelete_Click;
            buttonEdit.Click += buttonEdit_Click;
            buttonClearMonth.Click += buttonClearMonth_Click;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            SaveData();
            _logger.Log("Автосохранение");
        }
        private void LoadData()
        {
            data = _service.Load();
            numericUpDownLimit.Value = data.MonthlyLimit;
            UpdateGrid();
            _logger.Log("Загрузка данных");
        }
        private void SaveData()
        {
            data.MonthlyLimit = numericUpDownLimit.Value;
            _service.Save(data);
        }
        private void UpdateGrid()
        {
            var filtered = data.Expenses.AsEnumerable();
            if (comboBoxCategory.Text != "Все")// Фильтр по категории
            {
                filtered = filtered.Where(x => x.Category == comboBoxCategory.Text);
            }
            DateTime selected = dateTimePickerMonth.Value;// Фильтр по месяцу
            filtered = filtered.Where(x => x.ExpenseDate.Month == selected.Month && x.ExpenseDate.Year == selected.Year);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered.ToList();
            UpdateBudget();
        }
        private void UpdateBudget()
        {
            DateTime selected = dateTimePickerMonth.Value;
            decimal total = data.Expenses.Where(x => x.ExpenseDate.Month == selected.Month && x.ExpenseDate.Year == selected.Year).Sum(x => x.Amount);
            decimal limit = numericUpDownLimit.Value;
            if (limit > 0)
            {
                int percent = (int)((total / limit) * 100);
                if (percent > 100)
                {
                    percent = 100;
                }
                progressBar1.Value = percent;
            }
            decimal left = limit - total;
            labelBudget.Text = $"Остаток: {left}";
            if (total > limit)
            {
                statusStrip1.BackColor = System.Drawing.Color.Red;
                MessageBox.Show("Бюджет превышен!");
                _logger.Log($"Превышение бюджета: " + $"{total - limit}");
            }
            else
            {
                statusStrip1.BackColor = System.Drawing.Color.LightGreen;
            }
        }
        // Добавить
        private void buttonAdd_Click(object sender, EventArgs e)
        {
            EditForm form = new EditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                data.Expenses.Add(form.Expense);
                SaveData();
                UpdateGrid();
                _logger.Log($"Добавлен расход: " + $"{form.Expense.Title}");
            }
        }
        // Редактировать
        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;
            Expense expense = (Expense)dataGridView1.CurrentRow.DataBoundItem;
            string oldData = expense.Title;
            EditForm form = new EditForm(expense);
            if (form.ShowDialog() == DialogResult.OK)
            {
                SaveData();
                UpdateGrid();
                _logger.Log($"Изменен расход: " + $"{oldData} -> " + $"{expense.Title}");
            }
        }
        // Удалить
        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
                return;
            Expense expense = (Expense)dataGridView1.CurrentRow.DataBoundItem;
            data.Expenses.Remove(expense);
            SaveData();
            UpdateGrid();
            _logger.Log($"Удален расход: " + $"{expense.Title}");
        }
        // Очистить месяц
        private void buttonClearMonth_Click(object sender, EventArgs e)
        {
            DialogResult result =
                MessageBox.Show("Удалить все траты?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes)
                return;
            DateTime selected = dateTimePickerMonth.Value;
            data.Expenses.RemoveAll(x => x.ExpenseDate.Month == selected.Month && x.ExpenseDate.Year == selected.Year);
            SaveData();
            UpdateGrid();
            _logger.Log("Удалены траты месяца");
        }
        private void comboBoxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateGrid();
        }
        private void dateTimePickerMonth_ValueChanged(object sender, EventArgs e)
        {
            UpdateGrid();
        }
        private void numericUpDownLimit_ValueChanged(object sender, EventArgs e)
        {
            SaveData();
            UpdateBudget();
            _logger.Log($"Изменение лимита: " + $"{numericUpDownLimit.Value}");
        }
        private void ControlBudget_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveData();
            _logger.Log("Закрытие приложения");
        }
    }

}
