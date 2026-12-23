using System.Threading.Tasks;
using Shouldly;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Xunit;

namespace ViajeHonesto.Account;

public abstract class AccountAppService_Tests<TStartupModule> : ViajeHonestoApplicationTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{
    private readonly IAccountAppService _accountAppService;
    private readonly IIdentityUserRepository _identityUserRepository;

    protected AccountAppService_Tests()
    {
        _accountAppService = GetRequiredService<IAccountAppService>();
        _identityUserRepository = GetRequiredService<IIdentityUserRepository>();
    }

    [Fact]
    public async Task Should_Reject_Self_Registration_When_Disabled()
    {
        // Arrange
        var userCountBefore = await WithUnitOfWorkAsync(() => _identityUserRepository.GetCountAsync());
        var input = new RegisterDto
        {
            UserName = "self.registered.user",
            EmailAddress = "self.registered@example.com",
            Password = "1q2w3E*",
            AppName = "ViajeHonesto"
        };

        // Act & Assert
        await Should.ThrowAsync<UserFriendlyException>(async () =>
        {
            await _accountAppService.RegisterAsync(input);
        });

        var userCountAfter = await WithUnitOfWorkAsync(() => _identityUserRepository.GetCountAsync());
        userCountAfter.ShouldBe(userCountBefore);
    }
}
