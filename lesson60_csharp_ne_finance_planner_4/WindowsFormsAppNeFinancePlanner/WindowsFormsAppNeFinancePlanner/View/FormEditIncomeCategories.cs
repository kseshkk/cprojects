using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Presenter;

namespace WindowsFormsAppNeFinancePlanner.View
{
    public partial class FormEditIncomeCategories : Form
    {

        private bool canClose = false;

        private FormEditIncomeCategoriesPresenter _presenter;
        public FormEditIncomeCategories()
        {
            InitializeComponent();
        }

        private void buttonRenameCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void buttonDeleteCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void buttonCloseForm_Click(object sender, EventArgs e)
        {
            canClose = true;
            Close();
        }

        private void FormEditIncomeCategories_FormClosed(object sender, FormClosedEventArgs e)
        {
          
        }

        private void FormEditIncomeCategories_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (canClose == false)
            {
                e.Cancel = true;
            }
        }

        private void FormEditIncomeCategories_Load(object sender, EventArgs e)
        {
            _presenter = new FormEditIncomeCategoriesPresenter(this, Model.Db.GetInstance());
            _presenter.FillListBoxCategories();
        }

        }
    }
