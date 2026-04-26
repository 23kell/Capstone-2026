using DataAccessFakes;
using DataDomain;
using LogicLayer;

namespace LogicLayerTests;


///<summary>
/// Creator: Mohmed Ahmed, Caspian Wilson
/// Created: 02/06/2026
/// Summary: This class conducts tests for Receiving Record Data Manipulation.
/// Last updated by: Caspian Wilson
/// Last updated: 02/06/2026
/// Changes: Creating the ReceivingRecordTests using UserManagerTests as a base
/// </summary>
[TestClass]
public sealed class ReceivingRecordTests
{
    private ReceivingRecordManager _manager = null;
    ///<summary>
    /// Creator: Mohmed Ahmed, Caspian Wilson
    /// Created: 01/29/2026
    /// Summary: This method initializes test dependencies before any test is 
    ///          executed and Configures the ReceivingRecordManager with a fake user accessor.
    /// Last updated by: Caspian Wilson
    /// Last updated: 02/06/2026
    /// Changes: Caspian Copied TestSetup Initial Creation for ReceivingRecordTests
    /// </summary>
    [TestInitialize]
    public void TestSetup()
    {
        _manager = new ReceivingRecordManager(new ReceivingRecordAccessorFake());
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Positive Test: whether the Receiving Record updates properly.
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordUpdatesProperly()
    {
        // arrange
        const int receivingRecordID = 7;
        const int perishableBatchID = 10003;
        const string itemID = "Diamond Buzzsaw";
        const string donorID = "Nate";
        const string receivingUserID = "Nodosaurus";
        DateTime dateReceived = new DateTime(2016, 02, 06);
        const string notes = "E";
        const string unit = "P";
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.EditReceivingRecord(receivingRecordID, perishableBatchID, itemID, donorID, receivingUserID, dateReceived, notes, unit, "Test Category");

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Negative Test for Update Receiving Record
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    /// </summary>
    /// 


    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void ReceivingRecordNotUpdatesProperly()
    {
        // arrange

        int expectedresult = 0;
        // act
        int actualResult = _manager.EditReceivingRecord(3, 12, "", "", "", DateTime.Now, "", "", "Test Category");

        // assert
        Assert.AreEqual(expectedresult, actualResult);
    }



    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Positive Test: whether the Receiving Record creates properly. 
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordCanCreate()
    {
        // arrange
        const int perishableBatchID = 10005;
        const string itemID = "Electrum";
        const string donorID = "Lorris";
        const string receivingUserID = "Ptertorra";
        DateTime dateReceived = new DateTime(2016, 02, 06);
        const string notes = "Don't let him eat it again";
        const string unit = "Malachi";
        const bool expectedResult = true;

        // act
        bool actualResult = _manager.AddReceivingRecord(perishableBatchID, itemID, donorID, receivingUserID, dateReceived, notes, unit, "Test Category");

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Null Test for Insert Receiving Record
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    /// </summary>


    [TestMethod]
    [ExpectedException(typeof(NullReferenceException))]
    public void ReceivingRecordIsNotNull()
    {
        ReceivingRecord receivingRecord = null;
        bool actualResult = true;

        // assert
        Assert.AreNotEqual(_manager.AddReceivingRecord(1, receivingRecord.ItemID, receivingRecord.ReceivingUserID, receivingRecord.DonorID, receivingRecord.DateReceived, receivingRecord.Notes, receivingRecord.Unit, "Test Category"), actualResult);
    }



    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Negative Test for Insert Receiving Record
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    /// </summary>


    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void ReceivingRecordCanFail()

    {
        // arrange
        const int perishableBatchID = 5;
        const string itemID = null;
        const string donorID = null;
        const string receivingUserID = null;
        DateTime dateReceived = new DateTime(1056, 02, 06);
        const string notes = null;
        const string unit = null;

        // act
        bool actualResult = _manager.AddReceivingRecord(perishableBatchID, null, null, null, dateReceived, null, null, "Test Category");

        // assert
        Assert.IsNull(actualResult);
    }


    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Positive Test: whether the Receiving Record selects properly. 
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordCanSelect()
    {
        // arrange
        const string expected = "Silver Ingot";

        // act
        string actual = _manager.RetriveReceivingRecord(6).ItemID;

        // assert
        Assert.AreEqual(expected, actual);
    }


    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Negative Test for Select Receiving Record
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    /// </summary>
    /// 

    [TestMethod]
    public void ReceivingRecordCanNotSelect()
    {
        // arrange
        const string nope = "E";
        const string expected = "Silver Ingot";
        string actual = _manager.RetriveReceivingRecord(6).ItemID;

        Assert.AreNotEqual(nope, actual);
    }


    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Positive Test: whether the Receiving Record gets lists properly. 
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordCanRetriveList()
    {
        // arrange
        const string expected = "Silver Ingot";
        List<ReceivingRecord> list = new List<ReceivingRecord>();

        // act
        list = _manager.RetriveAllReceivingRecords();
        string actual = list[1].ItemID;

        // assert
        Assert.AreEqual(expected, actual);
    }


    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/06/2026
    /// Summary: Null Test for Select All Receiving Records
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/06/2026
    /// Changes: Initial Creation
    /// </summary>


    [TestMethod]
    [ExpectedException(typeof(NullReferenceException))]
    public void ReceivingRecordCannotRetriveNullList()
    {
        // arrange
        const string expected = "Silver Ingot";
        List<ReceivingRecord> list = new List<ReceivingRecord>();

        // act
        list = null;
        string actual = list[1].ItemID;

        // assert
        Assert.IsNull(actual);
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/26/2026
    /// Summary: Positive Test: whether the Receiving Record deletes properly.
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/26/2026
    /// Changes: Initial Creation
    /// </summary>
    [TestMethod]
    public void ReceivingRecordDeletesProperly()
    {
        // arrange
        const int receivingRecordID = 7;
        const bool active = false;
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.ToggleReceivingRecord(receivingRecordID, active);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 03/26/2026
    /// Summary: Positive Test: whether the Receiving Record deletes properly.
    /// Last updated by: Caspian Wilson
    /// Last updated: 03/26/2026
    /// Changes: Initial Creation
    /// </summary>
    [TestMethod]
    public void ReceivingRecordRestoresProperly()
    {
        // arrange
        const int receivingRecordID = 7;
        const bool oldactive = false;
        const bool newactive = true;
        const int expectedResult = 1;
        int actualResult = 0;
        int resultAssist = _manager.ToggleReceivingRecord(receivingRecordID, oldactive);

        // act
        actualResult = _manager.ToggleReceivingRecord(receivingRecordID, newactive);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }



}




