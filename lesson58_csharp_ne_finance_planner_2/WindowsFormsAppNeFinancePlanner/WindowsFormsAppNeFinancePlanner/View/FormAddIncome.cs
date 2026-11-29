using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner.View
{
    public partial class FormAddIncome : Form
    {
        private FormAddIncomePresenter _presenter;
        public FormAddIncome()
        {
            InitializeComponent();
        }

        private void FormAddIncome_Load(object sender, EventArgs e)
        {
            _presenter = new FormAddIncomePresenter(this, Model.Db.GetInstance());
            _presenter.FillComboBoxIncomeCategory();

        }

        private void buttonAddIncome_Click(object sender, EventArgs e)
        {
            _presenter.AddIncome();

            DialogResult = DialogResult.OK;

            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
