namespace ParcelTrack.Services;

public class DeliveryFeeCalculator : IDeliveryFeeCalculator
{
    public decimal Calculate(double weightKg, string parish)
    {
        decimal fee = 500m + (decimal)Math.Ceiling(weightKg) * 150m;
        if (parish != "Kingston" && parish != "St Andrew")
            fee += 300m;
        return fee;
    }
}
