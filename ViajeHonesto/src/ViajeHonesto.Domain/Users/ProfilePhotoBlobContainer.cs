using Volo.Abp.BlobStoring;

namespace ViajeHonesto.Users;

// Contenedor de BlobStoring (proveedor de base de datos) para las fotos de perfil.
[BlobContainerName("profile-photos")]
public class ProfilePhotoBlobContainer : BlobContainer<ProfilePhotoBlobContainer>
{
    public ProfilePhotoBlobContainer(IBlobContainerFactory blobContainerFactory)
        : base(blobContainerFactory)
    {
    }
}
