using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.View;
using WindowsFormsAppNeFinancePlanner.Model;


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
    }
}
