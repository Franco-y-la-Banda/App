using Shouldly;
using System;
using Volo.Abp.Validation;
using Xunit;

namespace ViajeHonesto.Users.Tests;

public class UserProfile_Tests
{
    private readonly Guid _userId = Guid.NewGuid();

    [Fact]
    public void Should_Create_Profile_With_Default_Preferences()
    {
        var profile = new UserProfile(_userId);

        profile.Id.ShouldBe(_userId);
        profile.NotificationPreference.OnScreen.ShouldBeTrue();
        profile.NotificationPreference.Email.ShouldBeFalse();
        profile.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Immediate);
        profile.Photo.ShouldBeNull();
    }

    [Fact]
    public void Should_Throw_When_Creating_Profile_With_Empty_UserId()
    {
        Should.Throw<AbpValidationException>(() => new UserProfile(Guid.Empty));
    }

    [Fact]
    public void Should_Update_Preferences()
    {
        var profile = new UserProfile(_userId);

        profile.SetNotificationPreference(new NotificationPreference(onScreen: true, email: true, frequency: NotificationFrequency.Weekly));

        profile.NotificationPreference.OnScreen.ShouldBeTrue();
        profile.NotificationPreference.Email.ShouldBeTrue();
        profile.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Weekly);
    }

    [Fact]
    public void Should_Throw_When_Frequency_Is_Undefined()
    {
        Should.Throw<AbpValidationException>(() =>
            new NotificationPreference(onScreen: true, email: false, frequency: (NotificationFrequency)999));
    }

    [Fact]
    public void Should_Set_And_Remove_Photo()
    {
        var profile = new UserProfile(_userId);
        var photo = new ProfilePhoto("users/photo.jpg", "image/jpeg", 1024);

        profile.SetPhoto(photo);
        profile.Photo.ShouldBe(photo);

        profile.RemovePhoto();
        profile.Photo.ShouldBeNull();
    }

    [Fact]
    public void Should_Normalize_Photo_ContentType()
    {
        var photo = new ProfilePhoto("users/photo.png", " IMAGE/PNG ", 1024);

        photo.ContentType.ShouldBe("image/png");
    }

    [Theory]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    [InlineData("image/webp")]
    public void Should_Accept_Allowed_Photo_ContentTypes(string contentType)
    {
        var photo = new ProfilePhoto("users/photo.bin", contentType, 1024);

        photo.ContentType.ShouldBe(contentType);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Should_Throw_When_Photo_BlobName_Is_Empty(string? blobName)
    {
        Should.Throw<AbpValidationException>(() => new ProfilePhoto(blobName!, "image/jpeg", 1024));
    }

    [Fact]
    public void Should_Throw_When_Photo_BlobName_Is_Too_Long()
    {
        var blobName = new string('a', UserProfileConsts.MaxProfilePhotoBlobNameLength + 1);

        Should.Throw<AbpValidationException>(() => new ProfilePhoto(blobName, "image/jpeg", 1024));
    }

    [Theory]
    [InlineData("image/gif")]
    [InlineData("text/plain")]
    [InlineData(null)]
    public void Should_Throw_When_Photo_ContentType_Is_Not_Allowed(string? contentType)
    {
        Should.Throw<AbpValidationException>(() => new ProfilePhoto("users/photo.bin", contentType!, 1024));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Should_Throw_When_Photo_Size_Is_Not_Positive(long sizeInBytes)
    {
        Should.Throw<AbpValidationException>(() => new ProfilePhoto("users/photo.jpg", "image/jpeg", sizeInBytes));
    }

    [Fact]
    public void Should_Throw_When_Photo_Size_Exceeds_Maximum()
    {
        Should.Throw<AbpValidationException>(() =>
            new ProfilePhoto("users/photo.jpg", "image/jpeg", UserProfileConsts.MaxProfilePhotoSizeInBytes + 1));
    }
}
