namespace GroceryGenie.ViewModels
{
    public class MonthlyExpenditureViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public double TotalAmount { get; set; }

        public List<CategoryExpenditure> CategoryBreakdown { get; set; }
    }

    public class CategoryExpenditure
    {
        public string Category { get; set; }
        public double Amount { get; set; }
    }
}