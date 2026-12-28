namespace ViajeHonesto.Users;

public class NotificationPreferenceDto
{
    public bool OnScreen { get; set; }

    public bool Email { get; set; }

    public NotificationFrequency Frequency { get; set; }
}
