using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Validation;

namespace ViajeHonesto.Users;

// Perfil propio del usuario, 1:1 con IdentityUser: su Id es el Id del usuario de Identity.
public class UserProfile : AuditedAggregateRoot<Guid>
{
    public NotificationPreference NotificationPreference { get; private set; }
    public ProfilePhoto? Photo { get; private set; }

    private UserProfile()
    {
    }

    public UserProfile(Guid userId) : base(userId)
    {
        if (userId == Guid.Empty)
        {
            throw new AbpValidationException("User profile user id cannot be empty.");
        }

        NotificationPreference = NotificationPreference.Default;
        Photo = null;
    }

    public void SetNotificationPreference(NotificationPreference notificationPreference)
    {
        NotificationPreference = notificationPreference ?? throw new AbpValidationException("Notification preference cannot be null.");
    }

    public void SetPhoto(ProfilePhoto photo)
    {
        Photo = photo ?? throw new AbpValidationException("Profile photo cannot be null.");
    }

    public void RemovePhoto()
    {
        Photo = null;
    }
}
