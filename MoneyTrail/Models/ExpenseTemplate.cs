namespace MoneyTrail.Models
{
    public class ExpenseTemplate
    {
        public int TemplateId { get; set; }
        public DateTime PayableOn { get; set; }
        public enum Frequency
        {
            Daily,
            Weekly,
            Monthly
        }

    }
}
