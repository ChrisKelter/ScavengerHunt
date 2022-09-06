using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Schnitzel.Controllers.Dto;
using Schnitzel.Data.Model;
using Schnitzel.Manager;
using Schnitzel.Manager.Exception;

namespace Test.Integration.Manager;

public class ApplicationUserManagerTests : TestBase
{
    private IApplicationUserManager _userManager = null!;
    [SetUp]
    public void SetupManagerTest()
    {
        _userManager = Scope.ServiceProvider.GetRequiredService<IApplicationUserManager>();
    }

    private static ApplicationUser _admin = new ApplicationUser()
    {
        Id = "admin-id", UserName = "admin", NormalizedUserName = "ADMIN", FirstName = "Admin", LastName = "Istrator",
        Email = "dscp.test-receiver@kelter.at", NormalizedEmail = "DSCP.TEST-RECEIVER@KELTER.AT", EmailConfirmed = true
    };

    private static ApplicationUser _max = new ApplicationUser()
    {
        Id = "max-id", UserName = "max", NormalizedUserName = "MAX", FirstName = "Max", LastName = "Mustermann",
        Email = "max@example.com", NormalizedEmail = "MAX@EXAMPLE.COM", EmailConfirmed = false
    };

    private static ApplicationUser _susi = new ApplicationUser()
    {
        Id = "susi-id", UserName = "susi", NormalizedUserName = "SUSI", FirstName = "Susi", LastName = "Kaufgern",
        Email = "susi@example.com", NormalizedEmail = "SUSI@EXAMPLE.COM", EmailConfirmed = false
    };


    public static IEnumerable<TestCaseData> UsersInitializeTestCaseData
    {
        get
        {
            yield return new TestCaseData(_admin);
            yield return new TestCaseData(_max);
            yield return new TestCaseData(_susi);
        }
    }

    public static IEnumerable<TestCaseData> LoadByIdTestCaseData
    {
        get
        {
            yield return new TestCaseData("admin-id", _admin);
            yield return new TestCaseData("not-existent", null);
            yield return new TestCaseData("", null);
            yield return new TestCaseData(null, null);
        }
    }

    public static IEnumerable<TestCaseData> LoadTestCaseData
    {
        get
        {
            yield return new TestCaseData("admin", _admin);
            yield return new TestCaseData("not-existent", null);
            yield return new TestCaseData("", null);
            yield return new TestCaseData(null, null);
        }
    }

    public static IEnumerable<TestCaseData> CurrentUserTestCaseData
    {
        get
        {
            yield return new TestCaseData(
                new ClaimsPrincipal(new ClaimsIdentity(new List<Claim> { new(ClaimTypes.Name, "admin") })), 
                _admin);
            yield return new TestCaseData(
                new ClaimsPrincipal(new ClaimsIdentity(new List<Claim> { new(ClaimTypes.Name, "not-existing") })),
                null);
            yield return new TestCaseData(new ClaimsPrincipal(new ClaimsIdentity(new List<Claim> { new(ClaimTypes.Name, "") })), null);
            yield return new TestCaseData(new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>())), null);
        }
    }

    public static IEnumerable<TestCaseData> RegisterUserSuccessTestCaseData
    {
        get
        {
            yield return new TestCaseData(new ApplicationUser()
            {
                Id = "",
                UserName = "withpassword", NormalizedUserName = "WITHPASSWORD", FirstName = "with",
                LastName = "password",
                Email = "dscp.test-receiver@kelter.at", NormalizedEmail = "DSCP.TEST-RECEIVER@KELTER.AT",
                EmailConfirmed = false,
                Subject = new Subject { Id = "mathematik" }
            }, null);
            yield return new TestCaseData(new ApplicationUser()
            {
                Id="",
                UserName = "withoutpassword", NormalizedUserName = "WITHOUTPASSWORD", FirstName = "with",
                LastName = "password",
                Email = "dscp.test-a@kelter.at", NormalizedEmail = "DSCP.TEST-A@KELTER.AT",
                EmailConfirmed = false,
                Subject = new Subject { Id = "mathematik" }
            }, "Passwd2!");
        }
    }

    public static IEnumerable<TestCaseData> RegisterUserFailTestCaseData
    {
        get
        {
            yield return new TestCaseData(new ApplicationUser()
            {
                Id = "",
                UserName = "admin", NormalizedUserName = "ADMIN", FirstName = "Not",
                LastName = "stored",
                Email = "dscp.test-receiver@kelter.at", NormalizedEmail = "DSCP.TEST-RECEIVER@KELTER.AT",
                EmailConfirmed = false,
                Subject = new Subject { Id = "mathematik" }
            });
            yield return new TestCaseData(new ApplicationUser()
            {
                Id = "",
                UserName = "", NormalizedUserName = "", FirstName = "Not",
                LastName = "stored",
                Email = "dscp.test-receiver@kelter.at", NormalizedEmail = "DSCP.TEST-RECEIVER@KELTER.AT",
                EmailConfirmed = false,
                Subject = new Subject { Id = "mathematik" }
            });
        }
    }
    
    public static IEnumerable<TestCaseData> ConfirmEmailFailNotExistingAppUserTestTestCaseData
    {
        get
        {
            yield return new TestCaseData(new ApplicationUser(){Id = "new-id", UserName = "new", FirstName = "New", LastName = "new", Email = "test@not.at"});
        }
    }
    
    public static IEnumerable<TestCaseData> PasswordRestNotExistingAppUserTestTestCaseData
    {
        get
        {
            yield return new TestCaseData(new ApplicationUser(){Id = "new-id", UserName = "new", FirstName = "New", LastName = "new", Email = "test@not.at"}, "Passwd1!");
        }
    }
    
    public static IEnumerable<TestCaseData> UpdateRolesSuccessTestCaseData
    {
        get
        {
            yield return new TestCaseData("admin", new List<string>());
            yield return new TestCaseData("susi", new List<string>(){UserRoles.Admin, UserRoles.User});
            yield return new TestCaseData("susi", new List<string>(){UserRoles.Admin});
        }
    }
    
    public static IEnumerable<TestCaseData> UpdateByDtoTestCaseData
    {
        get
        {
            yield return new TestCaseData(new UserDto(){Id="max-id", UserName = "max", FirstName = "max-neu", LastName = "max-last", Email = "max-last-neu@example.com", SubjectId = "physik"}, "admin");
            yield return new TestCaseData(new UserDto(){Id="max-id", UserName = "max", FirstName = "max-neu", LastName = "max-last", Email = "max-last-neu@example.com", SubjectId = "physik"}, "max");
        }
    }

    public static IEnumerable<TestCaseData> UserRolesTetCaseData
    {
        get
        {
            yield return new TestCaseData("admin", new List<string>() { UserRoles.Admin, UserRoles.User });
            yield return new TestCaseData("max", new List<string>() { UserRoles.Admin });
            yield return new TestCaseData("susi", new List<string>() );
        }
    }



    [TestCaseSource("UsersInitializeTestCaseData")]
    public void UsersInitializeTest(ApplicationUser userToCheck)
    {
        TestContext.WriteLine($"$execute test {userToCheck.UserName}");
        // there should just be 3 users
        var users = _userManager.All().Result;
        Assert.AreEqual(3, users.Count);
        
        // check attributes
        var user = _userManager.Load(userToCheck.UserName).Result;
        Assert.NotNull(user);
        if (user is not null)
        {
            AssertUserEqual(userToCheck, user);
        }
    }

    [TestCaseSource("LoadByIdTestCaseData")]
    public async Task LoadByIdTest(string id, ApplicationUser? user)
    {
        var load = await _userManager.LoadById(id);
        if (user is null)
        {
            Assert.Null(load);
        }

        else
        {
            Assert.NotNull(load);
            AssertUserEqual(load!, user);
        }
    }

    [TestCaseSource("LoadTestCaseData")]
    public async Task LoadTest(string userName, ApplicationUser? user)
    {
        var load = await _userManager.Load(userName);
        if (user is null)
        {
            Assert.Null(load);
        }

        else
        {
            Assert.NotNull(load);
            AssertUserEqual(load!, user);
        }
    }

    [TestCase("admin", true)]
    [TestCase("user", false)]
    [TestCase("", false)]
    [TestCase(null, false)]
    public async Task ExistsTest(string? admin, bool exists)
    {
        var res = await _userManager.Exists(admin!);
        Assert.AreEqual(exists, res);
    }

    [TestCaseSource("CurrentUserTestCaseData")]
    public async Task LoadCurrentUserTest(ClaimsPrincipal claimsPrincipal, ApplicationUser? user)
    {
        var current = await _userManager.LoadCurrentUser(claimsPrincipal);
        if (user is null)
        {
            Assert.Null(current);
        }

        else
        {
            AssertUserEqual(current!, user);
        }
    }

    [Test]
    public async Task AllTest()
    {
        var all = await _userManager.All();
        Assert.NotNull(all);
        Assert.AreEqual(3, all.Count);
        foreach (var applicationUser in all)
        {
            if (applicationUser == _admin) AssertUserEqual(applicationUser, _admin);
            if (applicationUser == _max) AssertUserEqual(applicationUser, _max);
            if (applicationUser == _susi) AssertUserEqual(applicationUser, _susi);
        }
    }

    [TestCaseSource("RegisterUserSuccessTestCaseData")]
    public async Task RegisterUserSuccessTest(ApplicationUser newUser, string? password)
    {
        var userDto = UserDto.FromApplicationUser(newUser);
        userDto.Password = password;

        var res = await _userManager.RegisterUser(userDto);
        Assert.NotNull(res);
        AssertUserEqual(res, newUser);
        if (password is not null)
        {
            Assert.IsFalse(string.IsNullOrEmpty(res.PasswordHash));
            Assert.IsTrue(await _userManager.CheckPassword(res, password));
        }
        else
        {
            Assert.Null(password);
        }

        var all = await _userManager.All();
        Assert.AreEqual(4, all.Count);
        var load = await _userManager.Load(userDto.UserName);
        Assert.NotNull(load);
        AssertUserEqual(load!, newUser);
    }
    
    [TestCaseSource("RegisterUserFailTestCaseData")]
    public Task RegisterUserFailTest(ApplicationUser newUser)
    {
        var userDto = UserDto.FromApplicationUser(newUser);


        UserManagerException.CreateUserFailed? ex =
            Assert.ThrowsAsync<UserManagerException.CreateUserFailed>(async () =>
                await _userManager.RegisterUser(userDto));
        
        Assert.NotNull(ex);
        Assert.That(ex!.Message, Is.EqualTo("Failed to save new user"));
        return Task.CompletedTask;
    }
    
    [TestCase("admin")]
    public async Task GenerateEmailConfirmationTokenSuccessTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var token = await _userManager.GenerateEmailConfirmationToken(user!);
        Assert.IsFalse(string.IsNullOrEmpty(token));
    }
    
    [TestCase("franz")]
    public async Task GenerateEmailConfirmationTokenFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.Null(user);
        var token = await _userManager.GenerateEmailConfirmationToken(user!);
        Assert.IsTrue(string.IsNullOrEmpty(token));
    }

    
    [TestCase("admin")]
    [TestCase("susi")]
    public async Task ConfirmEmailSuccessTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        if (user is not null)
        {
            var token = (await _userManager.GenerateEmailConfirmationToken(user))!;
            var res = await _userManager.ConfirmEmail(user, token);
            Assert.IsTrue(res.Succeeded);
        }
    }
    
    [TestCase("", "admin")]
    [TestCase(null, "admin")]
    [TestCase("not-a-valid-token", "admin")]
    public async Task ConfirmEmailFailTest(string token, string userName)
    {
        var user = await _userManager.Load(userName);
        var res = await _userManager.ConfirmEmail(user!, token);
        Assert.IsFalse(res.Succeeded);
    }

    [TestCase("admin", "susi")]
    public async Task ConfirmEmailFailUsingWrongTokenTest(string requestUserName, string usingUserName)
    {
        var admin = await _userManager.Load(requestUserName);
        var susi = await _userManager.Load(usingUserName);
        Assert.NotNull(admin);
        Assert.NotNull(susi);

        var token = await _userManager.GenerateEmailConfirmationToken(admin!);
        Assert.NotNull(token);
        var res = await _userManager.ConfirmEmail(susi!, token!);
        Assert.IsFalse(res.Succeeded);
    }
    
    [TestCaseSource("ConfirmEmailFailNotExistingAppUserTestTestCaseData")]
    public async Task ConfirmEmailFailNotExistingAppUserTest(ApplicationUser user)
    {
        var token = await _userManager.GenerateEmailConfirmationToken(user);
        Assert.NotNull(token);


        var res = await _userManager.ConfirmEmail(user!, token!);
        Assert.IsFalse(res.Succeeded);
    }

    [TestCase("admin")]
    public async Task GeneratePasswordResetTokenSuccessTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var token = await _userManager.GeneratePasswordResetToken(user!);
        Assert.IsFalse(string.IsNullOrEmpty(token));
    }
    
    [TestCase("franz")]
    public async Task GeneratePasswordResetTokenFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.Null(user);
        var token = await _userManager.GeneratePasswordResetToken(user!);
        Assert.Null(token);
    }

    [TestCase("admin", "Passwd1!", "Passwd2!")]
    public async Task ResetPasswordSuccessTest(string userName, string oldPassword, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        if (user is not null)
        {
            Assert.IsTrue( await _userManager.CheckPassword(user, oldPassword));
            
            var token = (await _userManager.GeneratePasswordResetToken(user))!;
            var res = await _userManager.ResetPassword(user, token, password);
            Assert.IsTrue(res.Succeeded);
            Assert.IsTrue( await _userManager.CheckPassword(user, password));
        }
    }
    
    [TestCase("", "admin", "Passwd1!", "Passwd2!")]
    [TestCase(null, "admin", "Passwd1!", "Passwd2!")]
    [TestCase("not-a-valid-token", "admin", "Passwd1!", "Passwd2!")]
    public async Task ResetPasswordFailTest(string token, string userName, string oldPassword, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        if (user is not null)
        {
            Assert.IsTrue( await _userManager.CheckPassword(user, oldPassword));
            
            var res = await _userManager.ResetPassword(user, token, password);
            Assert.IsFalse(res.Succeeded);
            Assert.IsFalse( await _userManager.CheckPassword(user, password));
        }
    }

    [TestCase("admin", "Passwd1!", "1234")]
    [TestCase("admin", "Passwd1!", "1234a")]
    [TestCase("admin", "Passwd1!", "1234aA")]
    [TestCase("admin", "Passwd1!", "a")]
    [TestCase("admin", "Passwd1!", "A?")]
    [TestCase("admin", "Passwd1!", "123456789a!")]
    public async Task ResetPasswordFailInSecure(string userName, string oldPassword, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        if (user is not null)
        {
            Assert.IsTrue( await _userManager.CheckPassword(user, oldPassword));

            var token = await _userManager.GeneratePasswordResetToken(user);
            
            var res = await _userManager.ResetPassword(user, token!, password);
            Assert.IsFalse(res.Succeeded);
            Assert.IsFalse( await _userManager.CheckPassword(user, password));
        }
    }

    [TestCase("admin", "susi", "Passwd1!", "Passwd2!")]
    public async Task RestPasswordFailUsingWrongTokenTest(string requestUserName, string usingUserName, string oldPassword, string password)
    {
        var admin = await _userManager.Load(requestUserName);
        var susi = await _userManager.Load(usingUserName);
        Assert.NotNull(admin);
        Assert.NotNull(susi);
        
        Assert.IsTrue(await _userManager.CheckPassword(susi!, oldPassword));

        var token = await _userManager.GeneratePasswordResetToken(admin!);
        Assert.NotNull(token);
        var res = await _userManager.ResetPassword(susi!, token!, password);
        Assert.IsFalse(res.Succeeded);
        
        Assert.IsFalse(await _userManager.CheckPassword(susi!, password));
    }

    [TestCaseSource("PasswordRestNotExistingAppUserTestTestCaseData")]
    public async Task ResetPasswordFailNotExistingAppUserTest(ApplicationUser user, string password)
    {
        var token = await _userManager.GeneratePasswordResetToken(user);
        Assert.NotNull(token);


       var res = await _userManager.ResetPassword(user!, token!, password);
        Assert.IsFalse(res.Succeeded);
    }

    [TestCase("admin", "Passwd1!")]
    public async Task CheckPasswordSuccessTest(string userName, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user); 
        Assert.True(await _userManager.CheckPassword(user!, password));
    }


    [TestCase("admin", "1234")]
    public async Task CheckPasswordFailTest(string userName, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user); 
        Assert.False(await _userManager.CheckPassword(user!, password));
    }


    [TestCaseSource("UserRolesTetCaseData")]
    public async Task GetRolesSuccessTest(string userName, List<string> expectedRoles)
    {
       var user = await _userManager.Load(userName);
       Assert.NotNull(user);
       var roles = await _userManager.GetRoles(user!);
       Assert.NotNull(roles);
       Assert.AreEqual(expectedRoles.Count, roles.Count);
       CollectionAssert.AreEquivalent(expectedRoles, roles);
    }

    [TestCase("not-existing")]
    public async Task GetRolesFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.Null(user);
        var roles = await _userManager.GetRoles(user!);
        Assert.NotNull(roles);
        Assert.AreEqual(0, roles.Count);
    }

    [TestCase("max")]
    public async Task GetRolesNotStoredUserFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var rmRes = await _userManager.Remove(user!);
        Assert.IsTrue(rmRes.Succeeded);
        Assert.NotNull(user);
        var roles = await _userManager.GetRoles(user!);
        Assert.AreEqual(0, roles.Count);
    }

    [TestCase("max")]
    public async Task RemoveSuccessTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var res = await _userManager.Remove(user!);
        Assert.True(res.Succeeded);
        var loadAfterRm = await _userManager.Load(userName);
        Assert.Null(loadAfterRm);
    }

    [TestCase("not-existing")]
    public async Task RemoveFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.Null(user);
        var res = await _userManager.Remove(user!);
        Assert.False(res.Succeeded);
    }

    [TestCase("max")]
    public async Task RemoveTwiceFailTest(string userName)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var res = await _userManager.Remove(user!);
        Assert.IsTrue(res.Succeeded);
        Assert.NotNull(user);
        var res2 = await _userManager.Remove(user!);
        Assert.IsFalse(res2.Succeeded);
    }

    [TestCase("admin", "Passwd1!", "Passwd2!")]
    public async Task ChangePasswordSuccessTest(string userName, string current, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var res = await _userManager.ChangePassword(user!, current, password);
        Assert.IsTrue(res.Succeeded);
        Assert.IsTrue(await _userManager.CheckPassword(user!, password));
    }

    [TestCase("admin", "Passwd2!", "Passwd3!")]
    public async Task ChangePasswordFailTest(string userName, string current, string password)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var res = await _userManager.ChangePassword(user!, current, password);
        Assert.IsFalse(res.Succeeded);
        Assert.IsFalse(await _userManager.CheckPassword(user!, password));
    }

    [TestCaseSource("UpdateByDtoTestCaseData")]
    public async Task UpdateByDtoSuccessTest(UserDto userDto, string updateUserName)
    {
        var currentUser = await _userManager.Load(updateUserName);
        var user = await _userManager.Load(userDto.UserName);
        Assert.NotNull(user);
        var res = await _userManager.UpdateByDto(user!, userDto, currentUser!);
        Assert.True(res.Succeeded);

        AssertUserEqual(userDto, user!, currentUser);
    }

    [TestCaseSource("UpdateByDtoTestCaseData")]
    public async Task UpdateByDtoFailTest(UserDto userDto, string updateUserName)
    {
        var currentUser = await _userManager.Load(updateUserName);
        var user = await _userManager.Load(userDto.UserName);
        Assert.NotNull(user);
        
        // remove user before update
        var rmRes = await _userManager.Remove(user!);
        Assert.True(rmRes.Succeeded);
        
        var res = await _userManager.UpdateByDto(user!, userDto, currentUser!);
        Assert.False(res.Succeeded);
    }


    [TestCaseSource("UpdateRolesSuccessTestCaseData")]
    public async Task UpdateRolesSuccessTest(string userName, List<string> roles)
    {
        var user = await _userManager.Load(userName);
        Assert.NotNull(user);
        var res = await _userManager.UpdateRoles(user!, roles);
        Assert.IsTrue(res.Succeeded);
        var afterSaveRoles = await _userManager.GetRoles(user!);
        Assert.NotNull(afterSaveRoles);
        CollectionAssert.AreEquivalent(roles, afterSaveRoles);
    }

    private static void AssertUserEqual(ApplicationUser userToCheck, ApplicationUser user)
    {
        if (string.IsNullOrEmpty(user.Id))
        {
            Assert.IsFalse(string.IsNullOrEmpty(userToCheck.Id));
        }

        else
        {
            StringAssert.AreEqualIgnoringCase(userToCheck.Id, user.Id);
        }
        
        StringAssert.AreEqualIgnoringCase(userToCheck.UserName, user.UserName);
        StringAssert.AreEqualIgnoringCase(userToCheck.NormalizedUserName, user.NormalizedUserName);
        StringAssert.AreEqualIgnoringCase(userToCheck.FirstName, user.FirstName);
        StringAssert.AreEqualIgnoringCase(userToCheck.LastName, user.LastName);
        StringAssert.AreEqualIgnoringCase(userToCheck.Email, user.Email);
        StringAssert.AreEqualIgnoringCase(userToCheck.NormalizedEmail, user.NormalizedEmail);
        Assert.AreEqual(userToCheck.EmailConfirmed, user.EmailConfirmed);
        Assert.Null(user.CreateObjectUser);
        Assert.Null(user.UpdateObjectUser);
        Assert.NotNull(user.CreateObjectDateTime);
        Assert.NotNull(user.UpdateObjectDateTime);
        Assert.IsTrue(user.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(user.UpdateObjectDateTime < DateTime.Now);
    }

    private static void AssertUserEqual(UserDto userToCheck, ApplicationUser user, ApplicationUser? updateUser)
    {
        StringAssert.AreEqualIgnoringCase(userToCheck.Id, user.Id);
        StringAssert.AreEqualIgnoringCase(userToCheck.UserName, user.UserName);
        StringAssert.AreEqualIgnoringCase(userToCheck.UserName.Normalize(), user.NormalizedUserName);
        StringAssert.AreEqualIgnoringCase(userToCheck.FirstName, user.FirstName);
        StringAssert.AreEqualIgnoringCase(userToCheck.LastName, user.LastName);
        StringAssert.AreEqualIgnoringCase(userToCheck.Email, user.Email);
        StringAssert.AreEqualIgnoringCase(userToCheck.Email.Normalize(), user.NormalizedEmail);
        Assert.AreEqual(userToCheck.SubjectId, user.Subject.Id);
        Assert.NotNull(user.UpdateObjectUser);
        if (updateUser is null) Assert.AreEqual(user.UpdateObjectUser, user);
        else Assert.AreEqual(user.UpdateObjectUser, updateUser);
        Assert.NotNull(user.CreateObjectDateTime);
        Assert.NotNull(user.UpdateObjectDateTime);
        Assert.IsTrue(user.CreateObjectDateTime < DateTime.Now);
        Assert.IsTrue(user.UpdateObjectDateTime < DateTime.Now);
    }
}
