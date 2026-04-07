namespace AparmentProject.Models
{
    public class Expense
    {
        // Gider Tablosu
        public int Id { get; set; }
        public string? CompanyName { get; set; } 
        public string? ContactName { get; set; } 
        public string? CompanyAddress { get; set; }
        public string? CompanyPhone { get; set; }
        public string? CompanyEmail { get; set; }
        public string WorkType { get; set; } 
        public decimal Amount { get; set; } 
        public DateTime Date { get; set; }
        public string? Description { get; set; }
    }
}
