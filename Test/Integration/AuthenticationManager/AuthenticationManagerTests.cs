using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;

namespace Test.Integration.AuthenticationManager;

public class AuthenticationManagerTests : TestBase
{
    private IAuthenticationManager _authenticationManager = null!;
    private IConfiguration _configuration = null!;
    
    [SetUp]
    public void SetupUserManagerTests()
    {
        _authenticationManager = Scope.ServiceProvider.GetRequiredService<IAuthenticationManager>();
        _configuration = Scope.ServiceProvider.GetRequiredService<IConfiguration>();
    }

    [TestCase("admin", "Passwd1!")]
    public async Task AuthenticateSuccessTest(string userName, string password)
    {
        AuthRequestDto requestDto = new()
        {
            Username = userName,
            Password = password
        };

        var res = await _authenticationManager.Authenticate(requestDto);
        Assert.NotNull(res.AccessToken);
        Assert.NotNull(res.RefreshToken);
    }
    
    [TestCase("admin", "Passwd2!", "password")]
    [TestCase("susi", "Passwd1!", "email")]
    [TestCase("not-existing", "Passwd2!", "user")]
    public async Task AuthenticateFailTest(string userName, string password, string type)
    {
        AuthRequestDto requestDto = new()
        {
            Username = userName,
            Password = password
        };

        if (type == "password")
            Assert.ThrowsAsync<AuthenticationFailedException>(async () =>
            {
                await _authenticationManager.Authenticate(requestDto);
            });
        else if (type == "user")
            Assert.ThrowsAsync<UserNotFoundException>(async () =>
            {
                await _authenticationManager.Authenticate(requestDto);
            });
        else if (type == "email")
            Assert.ThrowsAsync<EmailNotConfirmedException>(async () =>
            {
                await _authenticationManager.Authenticate(requestDto);
            });
    }

    [TestCase("admin", "Passwd1!")]
    public async Task RefreshTokenSuccessTest(string userName, string password)
    {
        AuthRequestDto requestDto = new()
        {
            Username = userName,
            Password = password
        };

        var authResult = await _authenticationManager.Authenticate(requestDto);
        Assert.NotNull(authResult);
        var res = await _authenticationManager.RefreshToken(authResult.RefreshToken);
        Assert.NotNull(res);
    }
    
    public async Task RefreshTokenFailTest(string token)
    {
        
    }

    public async Task RevokeRefreshTokenSuccessTest()
    {
        
    }

    public async Task RevokeRefreshTokenFailTest()
    {
        
    }
}