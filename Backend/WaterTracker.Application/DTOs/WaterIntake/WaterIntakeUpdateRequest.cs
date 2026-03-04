namespace WaterTracker.Application.DTOs.WaterIntake
{
    public record WaterIntakeUpdateRequest(DateOnly Date, int AmountMl);
}
