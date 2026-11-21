using System;

namespace WindowsFormsNeFinancePlannerEd.Model.Entity
{
    public class Outcome
    {
        public int Id { get; set; }

        public DateTime OccurredAt { get; set; }

        public OutcomeCategory category { get; set; }

        public string Comment { get; set; }

        public int Money { get; set; }



    }
}