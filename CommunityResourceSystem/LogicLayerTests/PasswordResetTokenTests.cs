namespace LogicLayerTests;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

/// <summary>
/// Creator: Former Team Member
/// Created: 02/27/2026
/// Summary: Provides test methods for the PasswordResetTokenManager class
/// Last Updated By:
/// Last Updated:
/// Changes:
/// </summary>

[TestClass]
public class PasswordResetTokenTests
{
    IPasswordResetTokenManager _passwordResetTokenManager;

    [TestInitialize]
    public void TestSetup()
    {
        _passwordResetTokenManager = new PasswordResetTokenManager(
            new PasswordResetTokenAccessorFake(),
            new UserManager(new UserAccessorFake())
        );
    }



    [TestMethod]
    public void TestVerifyOTPSucceedsWithValidCode()
    {
        // arrange
        string email = "John.S@CommunityResource.com";
        string otpCode = "123456";

        // act
        UserVM result = _passwordResetTokenManager.VerifyOTP(email, otpCode);

        // assert
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public void TestVerifyOTPFailsWithInvalidCode()
    {
        // arrange
        string email = "John.S@CommunityResource.com";
        string otpCode = "000000";

        // act
        UserVM result = _passwordResetTokenManager.VerifyOTP(email, otpCode);

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void TestVerifyOTPFailsWithInvalidEmail()
    {
        // arrange
        string email = "fake@fake.com";
        string otpCode = "123456";

        // act
        UserVM result = _passwordResetTokenManager.VerifyOTP(email, otpCode);

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void TestVerifyOTPFailsWhenOTPAlreadyUsed()
    {
        // arrange
        string email = "John.S@CommunityResource.com";
        string otpCode = "123456";

        // use it once
        _passwordResetTokenManager.VerifyOTP(email, otpCode);

        // act - try to use it again
        UserVM result = _passwordResetTokenManager.VerifyOTP(email, otpCode);

        // assert
        Assert.IsNull(result);
    }

    [TestMethod]
    public void TestResetUserPasswordViaEmailSucceedsWithValidInput()
    {
        // arrange
        string userID = "22222222-2222-2222-2222-222222222222";
        string newPassword = "NewPassword1!";

        // act
        bool result = _passwordResetTokenManager.ResetUserPasswordViaEmail(userID, newPassword);

        // assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void TestResetUserPasswordViaEmailFailsWithInvalidUserID()
    {
        // arrange
        string userID = "00000000-0000-0000-0000-000000000000";
        string newPassword = "NewPassword1!";

        // act
        bool result = _passwordResetTokenManager.ResetUserPasswordViaEmail(userID, newPassword);

        // assert
        Assert.IsFalse(result);
    }
}