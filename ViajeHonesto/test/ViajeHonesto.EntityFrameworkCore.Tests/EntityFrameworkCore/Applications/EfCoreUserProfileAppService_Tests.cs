using ViajeHonesto.Users;
using Xunit;

namespace ViajeHonesto.EntityFrameworkCore.Applications;

[Collection(ViajeHonestoTestConsts.CollectionDefinitionName)]
public class EfCoreUserProfileAppService_Tests : UserProfileAppService_Tests<ViajeHonestoEntityFrameworkCoreTestModule>
{
}
