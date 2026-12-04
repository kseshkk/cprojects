using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.View;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class FormEditIncomeCategoriesPresenter
    {
        private FormEditIncomeCategories _formEditIncomeCategories;
        private Db _db;

        public FormEditIncomeCategoriesPresenter(FormEditIncomeCategories formEditIncomeCategories, Db db)
        {
            _formEditIncomeCategories = formEditIncomeCategories;
            _db = db;
        }


        public void FillListBoxCategories()
        {
            _formEditIncomeCategories.listBoxCategories.Items.Clear();

            foreach (IncomeCategory category in _db.GetRepositoryIncomesCategories().GetAllCategories())
            {
                _formEditIncomeCategories.listBoxCategories.Items.Add(category);
            }
            _formEditIncomeCategories.listBoxCategories.DisplayMember = "Name";

        }
    }
}
