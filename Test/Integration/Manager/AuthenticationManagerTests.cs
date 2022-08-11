using System;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Controllers.Dto;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;

namespace Test.Integration.Manager;

public class AuthenticationManagerTests : TestBase
{
    private IAuthenticationManager _authenticationManager = null!;
    
    [SetUp]
    public void SetupManagerTest()
    {
        _authenticationManager = Scope.ServiceProvider.GetRequiredService<IAuthenticationManager>();
    }

    [TestCase("admin", "Passwd1!")]
    public async Task AuthenticateSuccessTest(string userName, string password)
    {
        AuthRequestDto requestDto = new(userName, password);
        var res = await _authenticationManager.Authenticate(requestDto);
        Assert.NotNull(res.AccessToken);
        Assert.NotNull(res.RefreshToken);
    }
    
    [TestCase("admin", "Passwd2!", typeof(AuthenticationFailedException))]
    [TestCase("susi", "Passwd1!", typeof(EmailNotConfirmedException))]
    [TestCase("not-existing", "Passwd2!", typeof(UserNotFoundException))]
    public void AuthenticateFailTest(string userName, string password, Type type)
    {
        AuthRequestDto requestDto = new(userName, password);
        
        Assert.ThrowsAsync(type, async () =>
        {
            await _authenticationManager.Authenticate(requestDto);
        });
    }

    [TestCase("admin", "Passwd1!")]
    public async Task RefreshTokenSuccessTest(string userName, string password)
    {
        AuthRequestDto requestDto = new(userName, password);

        var authResult = await _authenticationManager.Authenticate(requestDto);
        Assert.NotNull(authResult);
        var res = await _authenticationManager.RefreshToken(authResult.RefreshToken);
        Assert.NotNull(res);
    }
    
    public async Task RefreshTokenFailTest(string token)
    {
        // TODO
    }

    public async Task RevokeRefreshTokenSuccessTest()
    {
        // TODO
    }

    public async Task RevokeRefreshTokenFailTest()
    {
        // TODO
    }
}