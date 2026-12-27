using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp.Domain.Values;
using Volo.Abp.Validation;

namespace ViajeHonesto.Users;

// Referencia a la foto de perfil almacenada en BlobStoring (no guarda los bytes).
public class ProfilePhoto : ValueObject
{
    private static readonly string[] AllowedContentTypes = ["image/jpeg", "image/png", "image/webp"];

    public string BlobName { get; private set; }
    public string ContentType { get; private set; }
    public long SizeInBytes { get; private set; }

    private ProfilePhoto()
    {
    }

    public ProfilePhoto(string blobName, string contentType, long sizeInBytes)
    {
        if (string.IsNullOrWhiteSpace(blobName))
        {
            throw new AbpValidationException("Profile photo blob name cannot be null or empty.");
        }
        if (blobName.Length > UserProfileConsts.MaxProfilePhotoBlobNameLength)
        {
            throw new AbpValidationException($"Profile photo blob name cannot exceed {UserProfileConsts.MaxProfilePhotoBlobNameLength} characters.");
        }

        var normalizedContentType = contentType?.Trim().ToLowerInvariant();
        if (normalizedContentType == null || !AllowedContentTypes.Contains(normalizedContentType))
        {
            throw new AbpValidationException($"Profile photo must be JPEG, PNG or WebP. Received: {contentType}");
        }

        if (sizeInBytes <= 0)
        {
            throw new AbpValidationException($"Profile photo size must be greater than zero. Received: {sizeInBytes}");
        }
        if (sizeInBytes > UserProfileConsts.MaxProfilePhotoSizeInBytes)
        {
            throw new AbpValidationException($"Profile photo cannot exceed {UserProfileConsts.MaxProfilePhotoSizeInBytes} bytes. Received: {sizeInBytes}");
        }

        BlobName = blobName;
        ContentType = normalizedContentType;
        SizeInBytes = sizeInBytes;
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return BlobName;
        yield return ContentType;
        yield return SizeInBytes;
    }
}
