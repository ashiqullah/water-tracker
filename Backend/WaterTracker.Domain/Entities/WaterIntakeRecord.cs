namespace WaterTracker.Domain.Entities
{
    public class WaterIntakeRecord
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public DateOnly Date { get; set; }
        public int AmountMl { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
