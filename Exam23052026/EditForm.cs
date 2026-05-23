using System;
using System.Windows.Forms;

namespace Exam23052026
{
    public partial class EditForm : Form
    {
        public Expense Expense{ get; set; }
        public EditForm()
        {
            InitializeComponent();
            comboBoxCategory.Items.AddRange(
                new string[]
                {
                    "Еда",
                    "Транспорт",
                    "Развлечения",
                    "Здоровье",
                    "Остальное"
                });
            buttonSave.Click += buttonSave_Click;
        }

        public EditForm(Expense expense)
        {
            InitializeComponent();
            Expense = expense;
            comboBoxCategory.Items.AddRange(
                new string[]
                {
                    "Еда",
                    "Транспорт",
                    "Развлечения",
                    "Здоровье",
                    "Остальное"
                });
            textBoxTitle.Text =expense.Title;
            numericUpDownAmount.Value = expense.Amount;
            comboBoxCategory.Text = expense.Category;
            dateTimePicker1.Value =expense.ExpenseDate;
            checkBoxRequired.Checked =expense.IsRequired;
        }
        private void buttonSave_Click(object sender,EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(
                textBoxTitle.Text))
            {
                MessageBox.Show("Введите название");
                return;
            }
            if (numericUpDownAmount.Value <= 0)
            {
                MessageBox.Show( "Сумма должна быть > 0");
                return;
            }
            if (Expense == null)
            {
                Expense =new Expense();
                Expense.Id = Guid.NewGuid();
            }
            Expense.Title = textBoxTitle.Text;
            Expense.Amount =numericUpDownAmount.Value;
            Expense.Category =comboBoxCategory.Text;
            Expense.ExpenseDate =dateTimePicker1.Value;
            Expense.IsRequired =checkBoxRequired.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
