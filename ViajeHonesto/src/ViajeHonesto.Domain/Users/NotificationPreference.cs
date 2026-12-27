using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Values;
using Volo.Abp.Validation;

namespace ViajeHonesto.Users;

public class NotificationPreference : ValueObject
{
    public bool OnScreen { get; private set; }
    public bool Email { get; private set; }
    public NotificationFrequency Frequency { get; private set; }

    public static NotificationPreference Default => new(onScreen: true, email: false, frequency: NotificationFrequency.Immediate);

    private NotificationPreference()
    {
    }

    public NotificationPreference(bool onScreen, bool email, NotificationFrequency frequency)
    {
        if (!Enum.IsDefined(frequency))
        {
            throw new AbpValidationException($"Notification frequency must be Immediate or Weekly. Received: {frequency}");
        }

        OnScreen = onScreen;
        Email = email;
        Frequency = frequency;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return OnScreen;
        yield return Email;
        yield return Frequency;
    }
}
