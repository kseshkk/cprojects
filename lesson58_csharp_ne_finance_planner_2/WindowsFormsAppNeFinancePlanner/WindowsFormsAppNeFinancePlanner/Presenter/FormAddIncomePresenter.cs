using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.View;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;


namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class FormAddIncomePresenter
    {
        private FormAddIncome _formAddIncome;

        private Db _db;

        public FormAddIncomePresenter(FormAddIncome formAddIncome, Db db)
        {
           _formAddIncome = formAddIncome;
            _db = db;
        }

        public void FillComboBoxIncomeCategory()
        {
            _formAddIncome.comboBoxCategory.Items.Clear();

            foreach(IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formAddIncome.comboBoxCategory.Items.Add(category);

            }

            _formAddIncome.comboBoxCategory.DisplayMember = "Name";
            _formAddIncome.comboBoxCategory.SelectedIndex = 0;
        }


        public void AddIncome()
        {
            if (_formAddIncome.textBoxMoney.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Выберите сумму дохода");
                return;
            }


            DateTime OccuredAt = _formAddIncome.dateTimePickerOccuredAt.Value;

            IncomeCategory category = (IncomeCategory)_formAddIncome.comboBoxCategory.SelectedItem;

            string comment = _formAddIncome.richTextBoxComment.Text;

            int Money = int.Parse(_formAddIncome.textBoxMoney.Text);

            _db.GetRepositoryIncomes().AddIncome(new Income 
            {
                OccurredAt = OccuredAt,
                Category = category,
                Comment = comment,
                Money = Money
                });
        }
    }
}
