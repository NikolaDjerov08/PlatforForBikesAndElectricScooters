using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace PlatformForBikesAndElectricScooters.Models.Enums;

public static class EnumExtensions
{
    // Returns the [Display(Name = ...)] text of an enum value, or its name if there is none.
    public static string GetDisplayName(this Enum value)
    {
        var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
        return member?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? value.ToString();
    }
}
