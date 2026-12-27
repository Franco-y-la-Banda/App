using System;
using System.Threading.Tasks;
using Shouldly;
using ViajeHonesto.Users;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Xunit;

namespace ViajeHonesto.EntityFrameworkCore.Users;

[Collection(ViajeHonestoTestConsts.CollectionDefinitionName)]
public class UserProfileRepository_Tests : ViajeHonestoEntityFrameworkCoreTestBase
{
    private readonly IRepository<UserProfile, Guid> _userProfileRepository;
    private readonly IIdentityUserRepository _identityUserRepository;

    public UserProfileRepository_Tests()
    {
        _userProfileRepository = GetRequiredService<IRepository<UserProfile, Guid>>();
        _identityUserRepository = GetRequiredService<IIdentityUserRepository>();
    }

    [Fact]
    public async Task Should_Persist_And_Reload_UserProfile()
    {
        var adminUserId = Guid.Empty;
        await WithUnitOfWorkAsync(async () =>
        {
            var adminUser = await _identityUserRepository.FindByNormalizedUserNameAsync("ADMIN");
            adminUser.ShouldNotBeNull();
            adminUserId = adminUser!.Id;

            var profile = new UserProfile(adminUserId);
            profile.SetNotificationPreference(new NotificationPreference(onScreen: false, email: false, frequency: NotificationFrequency.Weekly));
            profile.SetPhoto(new ProfilePhoto("users/admin.jpg", "image/jpeg", 2048));

            await _userProfileRepository.InsertAsync(profile, autoSave: true);
        });

        await WithUnitOfWorkAsync(async () =>
        {
            var savedProfile = await _userProfileRepository.FindAsync(adminUserId);
            savedProfile.ShouldNotBeNull();
            savedProfile!.NotificationPreference.OnScreen.ShouldBeFalse();
            savedProfile.NotificationPreference.Email.ShouldBeFalse();
            savedProfile.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Weekly);
            savedProfile.Photo.ShouldNotBeNull();
            savedProfile.Photo!.BlobName.ShouldBe("users/admin.jpg");
            savedProfile.Photo.ContentType.ShouldBe("image/jpeg");
            savedProfile.Photo.SizeInBytes.ShouldBe(2048);
        });
    }

    [Fact]
    public async Task Should_Persist_Profile_Without_Photo()
    {
        var adminUserId = Guid.Empty;
        await WithUnitOfWorkAsync(async () =>
        {
            var adminUser = await _identityUserRepository.FindByNormalizedUserNameAsync("ADMIN");
            adminUser.ShouldNotBeNull();
            adminUserId = adminUser!.Id;

            var existing = await _userProfileRepository.FindAsync(adminUserId);
            if (existing != null)
            {
                await _userProfileRepository.DeleteAsync(existing, autoSave: true);
            }

            await _userProfileRepository.InsertAsync(new UserProfile(adminUserId), autoSave: true);
        });

        await WithUnitOfWorkAsync(async () =>
        {
            var savedProfile = await _userProfileRepository.FindAsync(adminUserId);
            savedProfile.ShouldNotBeNull();
            savedProfile!.Photo.ShouldBeNull();
            savedProfile.NotificationPreference.OnScreen.ShouldBeTrue();
            savedProfile.NotificationPreference.Email.ShouldBeFalse();
            savedProfile.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Immediate);
        });
    }
}
