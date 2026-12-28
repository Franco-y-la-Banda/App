using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.Users;
using Volo.Abp.Validation;
using Xunit;

namespace ViajeHonesto.Users;

public abstract class UserProfileAppService_Tests<TStartupModule> : ViajeHonestoApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IUserProfileAppService _userProfileAppService;
    private readonly IRepository<UserProfile, Guid> _userProfileRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IBlobContainer<ProfilePhotoBlobContainer> _profilePhotoBlobContainer;
    protected ICurrentUser _currentUser;

    protected UserProfileAppService_Tests()
    {
        _userProfileAppService = GetRequiredService<IUserProfileAppService>();
        _userProfileRepository = GetRequiredService<IRepository<UserProfile, Guid>>();
        _identityUserRepository = GetRequiredService<IIdentityUserRepository>();
        _profilePhotoBlobContainer = GetRequiredService<IBlobContainer<ProfilePhotoBlobContainer>>();
    }

    protected override void AfterAddApplication(IServiceCollection services)
    {
        _currentUser = Substitute.For<ICurrentUser>();
        services.AddSingleton(_currentUser);
    }

    private Guid Login(Guid userId)
    {
        _currentUser.Id.Returns(userId);
        _currentUser.IsAuthenticated.Returns(true);
        return userId;
    }

    private async Task<Guid> CreateUserAndLoginAsync()
    {
        var userId = Guid.NewGuid();
        await WithUnitOfWorkAsync(async () =>
        {
            await _identityUserRepository.InsertAsync(
                new IdentityUser(userId, $"profile.test.{userId:N}", $"profile.{userId:N}@test.com"),
                autoSave: true);
        });

        return Login(userId);
    }

    private static RemoteStreamContent CreateRemoteFile(byte[] bytes, string fileName, string contentType)
    {
        return new RemoteStreamContent(new MemoryStream(bytes), fileName, contentType);
    }

    private static byte[] CreateJpegBytes(int totalLength = 64)
    {
        var bytes = new byte[totalLength];
        bytes[0] = 0xFF;
        bytes[1] = 0xD8;
        bytes[2] = 0xFF;
        bytes[3] = 0xE0;
        for (var i = 4; i < bytes.Length; i++)
        {
            bytes[i] = 0x11;
        }
        bytes[^1] = 0xD9;
        return bytes;
    }

    private static byte[] CreatePngBytes(int totalLength = 64)
    {
        var bytes = new byte[totalLength];
        var header = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        Array.Copy(header, bytes, header.Length);
        for (var i = header.Length; i < bytes.Length; i++)
        {
            bytes[i] = 0x22;
        }
        return bytes;
    }

    private static byte[] CreateWebPBytes(int totalLength = 64)
    {
        var bytes = new byte[totalLength];
        var riff = Encoding.ASCII.GetBytes("RIFF");
        var webp = Encoding.ASCII.GetBytes("WEBP");
        Array.Copy(riff, bytes, riff.Length);
        Array.Copy(webp, 0, bytes, 8, webp.Length);
        for (var i = 12; i < bytes.Length; i++)
        {
            bytes[i] = 0x33;
        }
        return bytes;
    }

    private static async Task<byte[]> ReadAllBytesAsync(IRemoteStreamContent content)
    {
        using var memoryStream = new MemoryStream();
        await content.GetStream().CopyToAsync(memoryStream);
        return memoryStream.ToArray();
    }

    [Fact]
    public async Task Should_Return_Default_Preferences_When_Profile_Does_Not_Exist_And_Not_Create_Row()
    {
        // Arrange
        var userId = await CreateUserAndLoginAsync();

        // Act
        var result = await _userProfileAppService.GetAsync();

        // Assert
        result.NotificationPreference.OnScreen.ShouldBeTrue();
        result.NotificationPreference.Email.ShouldBeFalse();
        result.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Immediate);
        result.Photo.ShouldBeNull();

        var savedProfile = await WithUnitOfWorkAsync(() => _userProfileRepository.FindAsync(userId));
        savedProfile.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Persist_Updated_Preferences()
    {
        // Arrange
        await CreateUserAndLoginAsync();

        // Act
        var result = await _userProfileAppService.UpdatePreferencesAsync(new UpdateNotificationPreferenceDto
        {
            OnScreen = false,
            Email = false,
            Frequency = NotificationFrequency.Weekly
        });

        // Assert
        result.NotificationPreference.OnScreen.ShouldBeFalse();
        result.NotificationPreference.Email.ShouldBeFalse();
        result.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Weekly);

        var reloaded = await _userProfileAppService.GetAsync();
        reloaded.NotificationPreference.OnScreen.ShouldBeFalse();
        reloaded.NotificationPreference.Email.ShouldBeFalse();
        reloaded.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Weekly);
    }

    [Fact]
    public async Task Should_Throw_When_Frequency_Is_Undefined()
    {
        // Arrange
        await CreateUserAndLoginAsync();

        // Act & Assert
        await Assert.ThrowsAsync<AbpValidationException>(() => _userProfileAppService.UpdatePreferencesAsync(new UpdateNotificationPreferenceDto
        {
            OnScreen = true,
            Email = true,
            Frequency = (NotificationFrequency)999
        }));
    }

    [Theory]
    [InlineData("jpeg", "image/jpeg")]
    [InlineData("png", "image/png")]
    [InlineData("webp", "image/webp")]
    public async Task Should_Upload_And_Download_Valid_Photo(string format, string expectedContentType)
    {
        // Arrange
        await CreateUserAndLoginAsync();
        var bytes = format switch
        {
            "jpeg" => CreateJpegBytes(),
            "png" => CreatePngBytes(),
            _ => CreateWebPBytes()
        };

        // Act
        var result = await _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(bytes, $"photo.{format}", expectedContentType));

        // Assert
        result.Photo.ShouldNotBeNull();
        result.Photo!.ContentType.ShouldBe(expectedContentType);
        result.Photo.SizeInBytes.ShouldBe(bytes.Length);

        using var downloaded = await _userProfileAppService.GetPhotoAsync();
        downloaded.ContentType.ShouldBe(expectedContentType);
        (await ReadAllBytesAsync(downloaded)).ShouldBe(bytes);
    }

    [Fact]
    public async Task Should_Reject_Photo_With_Invalid_Signature_Even_When_ContentType_Is_Image()
    {
        // Arrange
        await CreateUserAndLoginAsync();
        var bytes = Encoding.UTF8.GetBytes("this is not an image");

        // Act & Assert
        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(bytes, "photo.jpg", "image/jpeg")));

        exception.Code.ShouldBe(ViajeHonestoDomainErrorCodes.InvalidProfilePhoto);
    }

    [Fact]
    public async Task Should_Reject_Photo_Exceeding_Maximum_Size()
    {
        // Arrange
        await CreateUserAndLoginAsync();
        var bytes = CreateJpegBytes((int)UserProfileConsts.MaxProfilePhotoSizeInBytes + 1);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<BusinessException>(() =>
            _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(bytes, "photo.jpg", "image/jpeg")));

        exception.Code.ShouldBe(ViajeHonestoDomainErrorCodes.ProfilePhotoTooLarge);
    }

    [Fact]
    public async Task Should_Delete_Previous_Blob_When_Replacing_Photo()
    {
        // Arrange
        var userId = await CreateUserAndLoginAsync();
        await _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(CreateJpegBytes(), "photo.jpg", "image/jpeg"));
        var firstBlobName = await WithUnitOfWorkAsync(async () =>
        {
            var profile = await _userProfileRepository.FindAsync(userId);
            return profile!.Photo!.BlobName;
        });

        // Act
        var result = await _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(CreatePngBytes(), "photo.png", "image/png"));

        // Assert
        result.Photo!.ContentType.ShouldBe("image/png");

        var secondBlobName = await WithUnitOfWorkAsync(async () =>
        {
            var profile = await _userProfileRepository.FindAsync(userId);
            return profile!.Photo!.BlobName;
        });
        secondBlobName.ShouldNotBe(firstBlobName);

        var firstBlobExists = await WithUnitOfWorkAsync(() => _profilePhotoBlobContainer.ExistsAsync(firstBlobName));
        firstBlobExists.ShouldBeFalse();

        var secondBlobExists = await WithUnitOfWorkAsync(() => _profilePhotoBlobContainer.ExistsAsync(secondBlobName));
        secondBlobExists.ShouldBeTrue();
    }

    [Fact]
    public async Task Should_Delete_Photo_And_Its_Blob()
    {
        // Arrange
        var userId = await CreateUserAndLoginAsync();
        await _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(CreateJpegBytes(), "photo.jpg", "image/jpeg"));
        var blobName = await WithUnitOfWorkAsync(async () =>
        {
            var profile = await _userProfileRepository.FindAsync(userId);
            return profile!.Photo!.BlobName;
        });

        // Act
        await _userProfileAppService.DeletePhotoAsync();

        // Assert
        var result = await _userProfileAppService.GetAsync();
        result.Photo.ShouldBeNull();

        var blobExists = await WithUnitOfWorkAsync(() => _profilePhotoBlobContainer.ExistsAsync(blobName));
        blobExists.ShouldBeFalse();

        var exception = await Assert.ThrowsAsync<BusinessException>(() => _userProfileAppService.GetPhotoAsync());
        exception.Code.ShouldBe(ViajeHonestoDomainErrorCodes.ProfilePhotoNotFound);
    }

    [Fact]
    public async Task Should_Not_Throw_When_Deleting_Photo_And_There_Is_None()
    {
        // Arrange
        await CreateUserAndLoginAsync();

        // Act
        await _userProfileAppService.DeletePhotoAsync();

        // Assert
        var result = await _userProfileAppService.GetAsync();
        result.Photo.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Throw_NotFound_When_Getting_Photo_And_There_Is_None()
    {
        // Arrange
        await CreateUserAndLoginAsync();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<BusinessException>(() => _userProfileAppService.GetPhotoAsync());

        exception.Code.ShouldBe(ViajeHonestoDomainErrorCodes.ProfilePhotoNotFound);
    }

    [Fact]
    public async Task Should_Not_Affect_Other_Users_Profile()
    {
        // Arrange
        var firstUserId = await CreateUserAndLoginAsync();
        await _userProfileAppService.UpdatePreferencesAsync(new UpdateNotificationPreferenceDto
        {
            OnScreen = false,
            Email = true,
            Frequency = NotificationFrequency.Weekly
        });
        await _userProfileAppService.UploadPhotoAsync(CreateRemoteFile(CreateJpegBytes(), "photo.jpg", "image/jpeg"));

        // Act
        var secondUserId = await CreateUserAndLoginAsync();
        var result = await _userProfileAppService.GetAsync();

        // Assert
        secondUserId.ShouldNotBe(firstUserId);
        result.NotificationPreference.OnScreen.ShouldBeTrue();
        result.NotificationPreference.Email.ShouldBeFalse();
        result.NotificationPreference.Frequency.ShouldBe(NotificationFrequency.Immediate);
        result.Photo.ShouldBeNull();
    }

    [Fact]
    public async Task Should_Throw_When_Not_Authenticated()
    {
        // Arrange
        _currentUser.Id.Returns((Guid?)null);
        _currentUser.IsAuthenticated.Returns(false);

        // Act & Assert
        await Assert.ThrowsAsync<AbpAuthorizationException>(() => _userProfileAppService.GetAsync());
    }
}
