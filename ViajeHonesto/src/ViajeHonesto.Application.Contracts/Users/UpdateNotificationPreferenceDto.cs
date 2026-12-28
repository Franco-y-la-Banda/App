using System.ComponentModel.DataAnnotations;

namespace ViajeHonesto.Users;

public class UpdateNotificationPreferenceDto
{
    public bool OnScreen { get; set; }

    public bool Email { get; set; }

    [EnumDataType(typeof(NotificationFrequency))]
    public NotificationFrequency Frequency { get; set; }
}
