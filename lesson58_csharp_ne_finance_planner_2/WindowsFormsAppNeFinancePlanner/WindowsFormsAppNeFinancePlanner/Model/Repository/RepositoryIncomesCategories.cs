using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsAppNeFinancePlanner.Model.Entity;

namespace WindowsFormsAppNeFinancePlanner.Model.Repository
{
    // Справочник категорий доходов, общий для всех операций в текущем хранилище.
    internal class RepositoryIncomesCategories
    {
        private List<IncomeCategory> _incomesCategories;
        // Счётчик растёт при добавлении; удалённые идентификаторы повторно не выдаются.
        private int _currentId;

        public RepositoryIncomesCategories()
        {
            _incomesCategories = new List<IncomeCategory>();
            _currentId = 0;
        }

        public void AddCategory(IncomeCategory category)
        {
            // Назначаем новой категории Id перед помещением в справочник.
            _currentId++;
            category.Id = _currentId;
            _incomesCategories.Add(category);
        }

        public IncomeCategory GetById(int id)
        {
            // Ищем по Id, а не по позиции: после удаления категории индексы списка сдвигаются.
            foreach (IncomeCategory category in _incomesCategories)
            {
                if (category.Id == id)
                {
                    return category;
                }
            }

            // Отсутствующую категорию обозначаем null; вызывающий код должен учитывать этот результат.
            return null;
        }

        public List<IncomeCategory> GetAllCategories()
        {
            // Возвращается исходный список, а не копия: внешние изменения затронут справочник.
            return _incomesCategories;
        }

        public void RemoveCategory(IncomeCategory category)
        {
            // Удаляем переданный объект из справочника. Ссылки на него в доходах сохраняются.
            _incomesCategories.Remove(category);
        }

        public void SaveData(string fileName)
        {
            StreamWriter writer = new StreamWriter(fileName);

            writer.WriteLine(_incomesCategories.Count);
            writer.WriteLine(_currentId);

            foreach (IncomeCategory category in _incomesCategories)
            {
                writer.WriteLine(category.Id);
                writer.WriteLine(category.Name);
            }

            writer.Close();
        }



        public void LoadData(string fileName, List<IncomeCategory> mockCategories)
        {

            if (File.Exists(fileName)==false)
            {
                foreach (IncomeCategory category in mockCategories)
                {
                    AddCategory(category);
                }

                return;
            }

            StreamReader reader = new StreamReader(fileName);

            int count_elems = int.Parse(reader.ReadLine());
            _currentId = int.Parse(reader.ReadLine());

            _incomesCategories.Clear();

            for (int i = 0; i < count_elems; i++)
            {
                int id = int.Parse(reader.ReadLine());
                string name = reader.ReadLine();

                
                _incomesCategories.Add(new IncomeCategory { Id = id, Name = name });
            }

            reader.Close();
        }
    }

            
        
    
}

