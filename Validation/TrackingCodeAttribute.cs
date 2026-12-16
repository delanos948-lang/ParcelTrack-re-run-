using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace ParcelTrack.Validation;

public class TrackingCodeAttribute : ValidationAttribute
{
    public TrackingCodeAttribute() : base("Tracking code must look like PT-123456") { }

    public override bool IsValid(object? value)
    {
        if (value == null || value is string text && string.IsNullOrWhiteSpace(text))
            return true;
        return value is string code && Regex.IsMatch(code, @"\APT-[0-9]{6}\z");
    }
}
