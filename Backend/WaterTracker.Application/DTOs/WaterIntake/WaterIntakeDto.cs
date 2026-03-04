namespace WaterTracker.Application.DTOs.WaterIntake
{
    public record WaterIntakeDto(Guid Id, DateOnly Date, int AmountMl);
}
