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
    /// Summary: Tests whether the Receiving Record updates properly. 
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordUpdatesProperly()
    {
        // arrange
        const int receivingRecordID = 7;
        const int perishableBatchID = 3;
        const string itemID = "Diamond Buzzsaw";
        const string donorID = "Nate";
        const string receivingUserID = "Nodosaurus";
        DateTime dateReceived = new DateTime(2016, 02, 06);
        const string notes = "E";
        const string unit = "P";
        const int expectedResult = 1;
        int actualResult = 0;

        // act
        actualResult = _manager.EditReceivingRecord(receivingRecordID, perishableBatchID, itemID, donorID, receivingUserID, dateReceived, notes, unit);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Tests whether the Receiving Record creates properly. 
    /// Last updated by: Caspian Wilson
    /// Last updated: 
    /// Changes: 
    /// </summary>
    [TestMethod]
    public void ReceivingRecordCanCreate()
    {
        // arrange
        const int perishableBatchID = 5;
        const string itemID = "Electrum";
        const string donorID = "Lorris";
        const string receivingUserID = "Ptertorra";
        DateTime dateReceived = new DateTime(2016, 02, 06);
        const string notes = "Don't let him eat it again";
        const string unit = "Malachi";
        const bool expectedResult = true;

        // act
        bool actualResult = _manager.AddReceivingRecord(perishableBatchID, itemID, donorID, receivingUserID, dateReceived, notes, unit);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    ///<summary>
    /// Creator: Caspian Wilson
    /// Created: 02/06/2026
    /// Summary: Tests whether the Receiving Record selects properly. 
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
    /// Created: 02/06/2026
    /// Summary: Tests whether the Receiving Record gets lists properly. 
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
}




