using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;
using WindowsFormsAppNeFinancePlanner.Model.Repository;

namespace WindowsFormsAppNeFinancePlanner.Model
{
    // Общее хранилище приложения: пока данные живут в памяти, а не в базе на диске.
    internal class Db
    {
        private static Db _instance = null;

        // Singleton: создаём хранилище при первом обращении и затем возвращаем тот же объект.
        public static Db GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Db();
            }
            return _instance;
        }


        // Репозитории отдельно управляют доходами и справочником их категорий.
        private RepositoryIncomes _repositoryIncomes;
        private RepositoryIncomesCategories _repositoryIncomesCategories;

        // Закрытый конструктор не позволяет создавать отдельные хранилища через new снаружи.
        private Db()
        {
            _repositoryIncomes = new RepositoryIncomes();
            _repositoryIncomesCategories = new RepositoryIncomesCategories();

            
            LoadData();

            _repositoryIncomes.AddIncome(new Income
            {
                Money = 1000,
                OccurredAt = new DateTime(2026, 11, 29, 12, 0, 0),
                Category = _repositoryIncomesCategories.GetById(1),
                Comment = "Зарплата за ноябрь"
            });
            _repositoryIncomes.AddIncome(new Income
            {
                Money = 3000,
                OccurredAt = new DateTime(2026, 11, 28, 12, 0, 0),
                Category = _repositoryIncomesCategories.GetById(2),
                Comment = "Мама подарила деньги на день рождения"
            });
            _repositoryIncomes.AddIncome(new Income
            {
                Money = 4000,
                OccurredAt = new DateTime(2026, 11, 28, 12, 0, 0),
                Category = _repositoryIncomesCategories.GetById(3),
                Comment = "Клиент заплатил за услуги"
            });
        }

        // Возвращаем существующий репозиторий, чтобы все обращения работали с одними доходами.
        public RepositoryIncomes GetRepositoryIncomes()
        {
            return _repositoryIncomes;
        }

        // Этот же справочник используется при создании и отображении доходов.
        public RepositoryIncomesCategories GetRepositoryIncomesCategories()
        {
            return _repositoryIncomesCategories;
        }






        private void LoadData()
        {
            List<IncomeCategory> mockCategories = new List<IncomeCategory>
            {
                new IncomeCategory { Id = 1, Name = "Зарплата" },
                new IncomeCategory { Id = 2, Name = "Подарки" },
                new IncomeCategory { Id = 3, Name = "Фриланс" }
            };

            _repositoryIncomesCategories.LoadData("incomes_categories.txt", mockCategories);

            _repositoryIncomes.LoadData("incomes.txt", _repositoryIncomesCategories);
        }

        public void SaveData()
        {
            _repositoryIncomesCategories.SaveData("incomes_categories.txt");

            _repositoryIncomes.SaveData("incomes.txt");

        }



    }
}
