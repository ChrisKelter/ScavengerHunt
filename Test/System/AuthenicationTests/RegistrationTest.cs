using NUnit.Framework;
using Test.System.Pom;

namespace Test.System;

public class RegistrationTest : SeleniumTestBase
{
    private readonly string _registerUrl;

    public RegistrationTest()
    {
        _registerUrl = RootUrl +  "/register";
    }
    
    [Test, Pairwise]
    public void SuccessfulRegister(
        [Values("a", "ab.", "@a", "aaa")]
        string username,
        [Values("a", "a a", "na", "nnnnnasoifjaAo")]
        string firstname, 
        [Values("a", "a a", "noiA", "oBjiojA")]
        string lastname, 
        [Values("dscp.test-a@kelter.at", "dscp.test-b@kelter.at", "dscp.test-c@kelter.at", "dscp.test-d@kelter.at")]
        string email,
        [Values("01.01.2000", "09.10.2001", "01.12.1997")]
        string birthday, 
        [Values("Male", "Female", "Further", "NotSpecified")]
        string gender, 
        [Values("Passwd1!", "a!23ASDIOk", "oijojaf=12IJ", "koa38?OKjkl")]
        string password)
    {
        Driver.Navigate().GoToUrl(_registerUrl);
        RegistrationPage registrationPage = new RegistrationPage(Driver, RootUrl);
        registrationPage.Register(username, firstname, lastname, email, gender, password, password);
        
        registrationPage.WaitForRegisterSuccessMessage();
        Assert.IsTrue(registrationPage.RegisterSuccessMessageDisplayed);
    }
    
    [TestCase("username", "firstname", "lastname", "dscp.test-a@kelter.at", "10.10.2020", "Male", "Passwd1!", "Passwd1!", true)]
    public void FailedRegistration(
        string username,
        string firstname,
        string lastname,
        string email,
        string birthday,
        string gender,
        string password,
        string passwordConfirm,
        bool terms)
    {
        Driver.Navigate().GoToUrl(_registerUrl);
        RegistrationPage registrationPage = new RegistrationPage(Driver, RootUrl);
        registrationPage.Register(username, firstname, lastname, email, gender, password, passwordConfirm);
        
        registrationPage.WaitForRegisterSuccessMessage();
        Assert.IsTrue(registrationPage.RegisterSuccessMessageDisplayed);
    }
}