using Microsoft.AspNetCore.Authorization;
using System;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Authorization;
using Volo.Abp.BlobStoring;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace ViajeHonesto.Users;

// Servicio del perfil propio: siempre opera sobre el usuario autenticado (CurrentUser),
// por eso ningún método recibe un userId.
[Authorize]
public class UserProfileAppService : ViajeHonestoAppService, IUserProfileAppService
{
    private readonly IRepository<UserProfile, Guid> _userProfileRepository;
    private readonly IBlobContainer<ProfilePhotoBlobContainer> _profilePhotoBlobContainer;
    private readonly ICurrentUser _currentUser;

    public UserProfileAppService(
        IRepository<UserProfile, Guid> userProfileRepository,
        IBlobContainer<ProfilePhotoBlobContainer> profilePhotoBlobContainer,
        ICurrentUser currentUser)
    {
        _userProfileRepository = userProfileRepository;
        _profilePhotoBlobContainer = profilePhotoBlobContainer;
        _currentUser = currentUser;
    }

    public virtual async Task<MyUserProfileDto> GetAsync()
    {
        var userId = GetCurrentUserId();
        var profile = await _userProfileRepository.FindAsync(userId);
        if (profile == null)
        {
            // Todavía no hay fila: se devuelven los valores por defecto sin persistir nada.
            return new MyUserProfileDto
            {
                NotificationPreference = ObjectMapper.Map<NotificationPreference, NotificationPreferenceDto>(NotificationPreference.Default),
                Photo = null
            };
        }

        return ObjectMapper.Map<UserProfile, MyUserProfileDto>(profile);
    }

    public virtual async Task<MyUserProfileDto> UpdatePreferencesAsync(UpdateNotificationPreferenceDto input)
    {
        var userId = GetCurrentUserId();

        var (profile, isNew) = await FindOrCreateAsync(userId);
        profile.SetNotificationPreference(new NotificationPreference(input.OnScreen, input.Email, input.Frequency));
        await SaveAsync(profile, isNew);

        return ObjectMapper.Map<UserProfile, MyUserProfileDto>(profile);
    }

    public virtual async Task<MyUserProfileDto> UploadPhotoAsync(IRemoteStreamContent file)
    {
        var userId = GetCurrentUserId();

        var bytes = await ReadFileBytesAsync(file.GetStream());
        var contentType = DetectContentType(bytes)
            ?? throw new BusinessException(ViajeHonestoDomainErrorCodes.InvalidProfilePhoto);

        var blobName = $"users/{userId:N}/{Guid.NewGuid():N}.{GetFileExtension(contentType)}";
        await _profilePhotoBlobContainer.SaveAsync(blobName, new MemoryStream(bytes));

        try
        {
            var (profile, isNew) = await FindOrCreateAsync(userId);
            var previousBlobName = profile.Photo?.BlobName;

            profile.SetPhoto(new ProfilePhoto(blobName, contentType, bytes.LongLength));
            await SaveAsync(profile, isNew);

            if (previousBlobName != null)
            {
                await _profilePhotoBlobContainer.DeleteAsync(previousBlobName);
            }

            return ObjectMapper.Map<UserProfile, MyUserProfileDto>(profile);
        }
        catch
        {
            // Si falla el guardado del perfil, no dejar el blob recién subido huérfano.
            await _profilePhotoBlobContainer.DeleteAsync(blobName);
            throw;
        }
    }

    public virtual async Task<IRemoteStreamContent> GetPhotoAsync()
    {
        var userId = GetCurrentUserId();
        var profile = await _userProfileRepository.FindAsync(userId);
        if (profile?.Photo == null)
        {
            throw new BusinessException(ViajeHonestoDomainErrorCodes.ProfilePhotoNotFound);
        }

        var stream = await _profilePhotoBlobContainer.GetOrNullAsync(profile.Photo.BlobName);
        if (stream == null)
        {
            throw new BusinessException(ViajeHonestoDomainErrorCodes.ProfilePhotoNotFound);
        }

        return new RemoteStreamContent(stream, Path.GetFileName(profile.Photo.BlobName), profile.Photo.ContentType);
    }

    public virtual async Task DeletePhotoAsync()
    {
        var userId = GetCurrentUserId();
        var profile = await _userProfileRepository.FindAsync(userId);
        if (profile?.Photo == null)
        {
            return;
        }

        var blobName = profile.Photo.BlobName;
        profile.RemovePhoto();
        await _userProfileRepository.UpdateAsync(profile, autoSave: true);
        await _profilePhotoBlobContainer.DeleteAsync(blobName);
    }

    private Guid GetCurrentUserId()
    {
        if (_currentUser.Id == null)
        {
            throw new AbpAuthorizationException();
        }

        return _currentUser.Id.Value;
    }

    private async Task<(UserProfile Profile, bool IsNew)> FindOrCreateAsync(Guid userId)
    {
        var profile = await _userProfileRepository.FindAsync(userId);
        return profile == null ? (new UserProfile(userId), true) : (profile, false);
    }

    private async Task SaveAsync(UserProfile profile, bool isNew)
    {
        if (isNew)
        {
            await _userProfileRepository.InsertAsync(profile, autoSave: true);
        }
        else
        {
            await _userProfileRepository.UpdateAsync(profile, autoSave: true);
        }
    }

    private static async Task<byte[]> ReadFileBytesAsync(Stream stream)
    {
        if (stream.CanSeek)
        {
            stream.Position = 0;
        }

        using var memoryStream = new MemoryStream();
        var buffer = new byte[81920];
        long totalRead = 0;
        int read;
        while ((read = await stream.ReadAsync(buffer)) > 0)
        {
            totalRead += read;
            if (totalRead > UserProfileConsts.MaxProfilePhotoSizeInBytes)
            {
                throw new BusinessException(ViajeHonestoDomainErrorCodes.ProfilePhotoTooLarge);
            }

            await memoryStream.WriteAsync(buffer.AsMemory(0, read));
        }

        return memoryStream.ToArray();
    }

    // El tipo real se determina por la firma (magic bytes) del archivo, no por su extensión ni su Content-Type declarado.
    private static string? DetectContentType(byte[] bytes)
    {
        if (bytes.Length >= 3 && bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
        {
            return "image/jpeg";
        }

        if (bytes.Length >= 8
            && bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47
            && bytes[4] == 0x0D && bytes[5] == 0x0A && bytes[6] == 0x1A && bytes[7] == 0x0A)
        {
            return "image/png";
        }

        if (bytes.Length >= 12
            && bytes[0] == (byte)'R' && bytes[1] == (byte)'I' && bytes[2] == (byte)'F' && bytes[3] == (byte)'F'
            && bytes[8] == (byte)'W' && bytes[9] == (byte)'E' && bytes[10] == (byte)'B' && bytes[11] == (byte)'P')
        {
            return "image/webp";
        }

        return null;
    }

    private static string GetFileExtension(string contentType)
    {
        return contentType switch
        {
            "image/jpeg" => "jpg",
            "image/png" => "png",
            "image/webp" => "webp",
            _ => "bin"
        };
    }
}
