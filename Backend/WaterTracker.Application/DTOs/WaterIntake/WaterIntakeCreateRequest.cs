namespace WaterTracker.Application.DTOs.WaterIntake
{
    public record WaterIntakeCreateRequest(DateOnly Date, int AmountMl);
}
