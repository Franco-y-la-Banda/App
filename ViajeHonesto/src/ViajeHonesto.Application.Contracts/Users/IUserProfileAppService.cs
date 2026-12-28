using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace ViajeHonesto.Users;

public interface IUserProfileAppService : IApplicationService
{
    Task<MyUserProfileDto> GetAsync();

    Task<MyUserProfileDto> UpdatePreferencesAsync(UpdateNotificationPreferenceDto input);

    Task<MyUserProfileDto> UploadPhotoAsync(IRemoteStreamContent file);

    Task<IRemoteStreamContent> GetPhotoAsync();

    Task DeletePhotoAsync();
}
