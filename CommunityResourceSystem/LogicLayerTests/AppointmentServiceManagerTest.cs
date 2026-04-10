using System.ClientModel.Primitives;
using System.Globalization;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;

namespace LogicLayerTests;

/// <summary>
/// Creator: Hunter Jordan
/// Created: 2026-02-16
/// Summary: Test methods for the AppointmentServiceManager class
/// Last Updated By: Hunter Jordan
/// Last Updated: 2026-03-23
/// What Was Changed: Added tests for GetAppointmentServicePaginated
/// </summary>
[TestClass]
public class AppointmentServiceManagerTest
{
    IAppointmentServiceManager _appointmentServiceManager;
    AppointmentService _newAppointmentService;
    AppointmentService _oldAppointmentService;

    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: Initializes the manager class using the fake data
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-16
    /// What Was Changed: Initial Creation
    /// </summary>
    [TestInitialize]
    public void TestSetup()
    {
        _appointmentServiceManager = new AppointmentServiceManager(new AppointmentServiceAccessorFakes());
        _newAppointmentService = new AppointmentService()
        {

            AppointmentSlotID = 8,
            ProviderID = "Provider 3",
            ServiceName = "Service for Appointment Service 1",
            ServiceDescription = "Fake appointment 1",
            SlotDate = DateOnly.Parse("2026-03-24"),
            SlotTime = TimeOnly.Parse("7:42"),
            DurationMinutes = 30,
            ServiceType = "Service Type 1",
            Capacity = 1,
            BookedCount = 0,
            Status = "Available",
            StreetAddress = "213 Street Address",
            City = "Cedar Rapids",
            State = "State",
            ZipCode = "08641",
            Phone = "(123) 456-7890",
            Email = "John@company.com",
            Website = "www.John@website.com",
            ServiceSpecialties = "Law",
            Requirements = "none",
            BeforeInstructions = "Before Instuctions",
            DuringInstructions = "Appointment happens",
            AfterInstructions = "Everything is better",
            OnlineBooking = true,
            PhoneCheckIn = true,
            OnlineQueueSystem = true,
            AdvanceNotice = "24-48 hours preferred",
            SpecialRequirements = "none",
            DeactivationReason = null,
            DeactivationNotes = null,
            DeactivationTiming = null,
            Active = true,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now,
            DeactivatedAt = null,
        };
        _oldAppointmentService = new AppointmentService()
        { 
            AppointmentSlotID = 1,
            ProviderID = "Provider 1",
            ServiceName = "Service for Appointment Service 1",
            ServiceType = "Service Type 1",
            SlotDate = DateOnly.Parse("2026-03-24"),
            SlotTime = TimeOnly.Parse("7:42"),
        };
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsCorrectSizeWithValidID()
    {
        // arrange
        const string providerID = "Provider 1";
        const int count = 4;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsCorrectSizeWithValidStatus()
    {
        // arrange
        const string providerID = "Provider 1";
        const string status = "Booked";
        const int count = 1;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, status: status);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsCorrectSizeWithValidServiceType()
    {
        // arrange
        const string providerID = "Provider 1";
        const string serviceType = "Service Type 1";
        const int count = 2;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsCorrectSizeWithValidInput()
    {
        // arrange
        const string providerID = "Provider 1";
        const string status = "Available";
        const string serviceType = "Service Type 1";
        const int count = 2;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, status: status, serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsCorrectSizeWithFullParameters()
    {
        // arrange
        const string providerID = "Provider 1";
        const string status = "Available";
        const string serviceType = "Service Type 1";
        const int pageNumber = 10;
        const int pageSize = 10;
        const int count = 2;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, status, serviceType, pageNumber, pageSize);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
        Assert.AreEqual(pageNumber, actual.PageNumber);
        Assert.AreEqual(pageSize, actual.PageSize);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsEmptyWithInvalidID()
    {
        // arrange
        const string providerID = "blank";
        const int count = 0;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsEmptyWithInvalidStatus()
    {
        // arrange
        const string providerID = "Provider 1";
        const string status = "blank";
        const int count = 0;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, status: status);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByProviderPaginatedReturnsEmptyWithInvalidServiceType()
    {
        // arrange
        const string providerID = "Provider 1";
        const string serviceType = "blank";
        const int count = 0;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestGetAppointmentServicePaginatedThrowsArgumentNullExceptionWithNullStatus()
    {
        // arrange
        const string providerID = "Provider 1";
        const string status = null;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, status: status);

        // assert
        // do nothing
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestGetAppointmentServicePaginatedThrowsArgumentNullExceptionWithNullServiceType()
    {
        // arrange
        const string providerID = "Provider 1";
        const string serviceType = null;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID, serviceType: serviceType);

        // assert
        // do nothing
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestGetAppointmentServicePaginatedThrowsArgumentNullExceptionWithNullID()
    {
        // arrange
        const string providerID = null;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByProviderPaginated(providerID);

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestGetServiceTypesByProviderIDReturnsCorrectSizeWithValidID()
    {
        // arrange
        const string providerID = "Provider 1";
        const int count = 2;
        List<string> actual;

        // act
        actual = _appointmentServiceManager.GetServiceTypesByProviderID(providerID).ToList();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    [TestMethod]
    public void TestGetServiceTypesByProviderIDReturnsEmptyWithInvalidID()
    {
        // arrange
        const string providerID = "blank";
        const int count = 0;
        List<string> actual;

        // act
        actual = _appointmentServiceManager.GetServiceTypesByProviderID(providerID).ToList();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestGetServiceTypesByProviderIDThrowsArgumentNullException()
    {
        // arrange
        const string providerID = null;
        const int count = 2;
        List<string> actual;

        // act
        actual = _appointmentServiceManager.GetServiceTypesByProviderID(providerID).ToList();

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestGetStatusesReturnsCorrectSize()
    {
        // arrange
        const int count = 3;
        List<string> actual;

        // act
        actual = _appointmentServiceManager.GetStatuses().ToList();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServiceByIDWithValidID() 
    {
        // arrange
        const int appointmentSlotID = 1;
        const string expectedProviderID = "Provider 1";
        const string expectedServiceName = "Service for Appointment Service 1";
        const string expectedServiceType = "Service Type 1";
        const string expectedStatus = "Available";
        AppointmentService actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByID(appointmentSlotID);

        // assert
        Assert.AreEqual(expectedProviderID, actual.ProviderID);
        Assert.AreEqual(expectedServiceName, actual.ServiceName);
        Assert.AreEqual(expectedServiceType, actual.ServiceType);
        Assert.AreEqual(expectedStatus, actual.Status);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestGetAppointmentServiceByIDWithInvalidID() 
    {
        // arrange
        const int appointmentSlotID = 999;
        AppointmentService actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceByID(appointmentSlotID);

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestGetRelatedAppointmentServicesWithValidServiceType() 
    {
        // arrange
        const int appointmentSlotID = 1;
        const string serviceType = "Service Type 1";
        const int expectedCount = 1;
        List<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetRelatedAppointmentServices(appointmentSlotID, serviceType);

        // assert
        Assert.AreEqual(expectedCount, actual.Count);
    }

    [TestMethod]
    public void TestGetRelatedAppointmentServicesReturnsEmptyListWithInvalidServiceType() 
    {
        // arrange
        const int appointmentSlotID = 1;
        const string serviceType = "fails";
        const int expectedCount = 0;
        List<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetRelatedAppointmentServices(appointmentSlotID, serviceType);

        // assert
        Assert.AreEqual(expectedCount, actual.Count);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestGetRelatedAppointmentServicesThrowsArgumentNullExceptionWithNullInput() 
    {
        // arrange
        const int appointmentSlotID = 1;
        const string serviceType = null;
        List<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetRelatedAppointmentServices(appointmentSlotID,serviceType);

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestGetAppointmentServiceTypesReturnsFilledList()
    {
        // arrange
        const int count = 2;
        List<string> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServiceTypes();

        // assert
        Assert.AreEqual(count, actual.Count);
    }

    [TestMethod]
    public void TestAddAppointmentServiceReturnsIDWithValidInput()
    {
        // arrange        
        const int expected = 8;
        int actual = 0;

        // act
        actual = _appointmentServiceManager.AddAppointmentService(_newAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [ExpectedException(typeof(ApplicationException))]
    public void TestAddAppointmentServiceThrowsApplicationExceptionWithInvalidProviderID()
    {
        // arrange
        _newAppointmentService.ProviderID = "Provider 4";
        int actual = 0;

        // act
        actual = _appointmentServiceManager.AddAppointmentService(_newAppointmentService);

        // assert
        // do nothing
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestAddAppointmentServiceThrowsArgumentNullExceptionWithNullInput()
    {
        // arrange
        _newAppointmentService = null;
        int actual = 0;

        // act
        actual = _appointmentServiceManager.AddAppointmentService(_newAppointmentService);

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsTrueWithValidAppointments() 
    {
        // arrange
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidSlotID() 
    {
        // arrange
        _oldAppointmentService.AppointmentSlotID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidProviderID() 
    {
        // arrange
        _oldAppointmentService.ProviderID = "Fails";
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidName() 
    {
        // arrange
        _oldAppointmentService.ServiceName = "Fails";
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidServiceType() 
    {
        // arrange
        _oldAppointmentService.ServiceType = "Fails";
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidSlotDate() 
    {
        // arrange
        _oldAppointmentService.SlotDate = DateOnly.Parse("2000-01-01");
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestEditAppoinmentServiceReturnsFalseWithInvalidSlotTime() 
    {
        // arrange
        _oldAppointmentService.SlotTime = TimeOnly.Parse("1:00");
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, _oldAppointmentService);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestEditAppointmentServiceThrowsArgumentNullExceptionWithNullNewService()
    { 
        // arrange
        AppointmentService appointmentService = null;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(appointmentService,_oldAppointmentService);

        // assert
        // do nothing
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentNullException))]
    public void TestEditAppointmentServiceThrowsArgumentNullExceptionWithNullOldService()
    { 
        // arrange
        AppointmentService appointmentService = null;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.EditAppointmentService(_newAppointmentService, appointmentService);

        // assert
        // do nothing
    }

    [TestMethod]
    public void TestDeactivateAppointmentServiceReturnsTrueWithValidInput()
    {
        // arrange
        const int appointmentSlotID = 1;
        const string reason = "Not needed anymore";
        const string notes = "I don't need this service anymore.";
        const string timing = "Immediate";
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.DeactivateAppointmentService(appointmentSlotID, reason, notes, timing);

        // assert
        Assert.AreEqual(expected , actual);
    }

    [TestMethod]
    public void TestDeactivateAppointmentServiceReturnsTrueWithNullReason()
    {
        // arrange
        const int appointmentSlotID = 1;
        const string reason = "Not needed anymore";
        const string notes = null;
        const string timing = "Immediate";
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.DeactivateAppointmentService(appointmentSlotID, reason, notes, timing);

        // assert
        Assert.AreEqual(expected , actual);
    }

    [TestMethod]
    public void TestDeactivateAppointmentServiceReturnsTrueWithNullNotes()
    {
        // arrange
        const int appointmentSlotID = 1;
        const string reason = "Not needed anymore";
        const string notes = null;
        const string timing = "Immediate";
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.DeactivateAppointmentService(appointmentSlotID, reason, notes, timing);

        // assert
        Assert.AreEqual(expected , actual);
    }

    [TestMethod]
    public void TestDeactivateAppointmentServiceReturnsTrueWithNullTiming()
    {
        // arrange
        const int appointmentSlotID = 1;
        const string reason = "Not needed anymore";
        const string notes = "I don't need this service anymore.";
        const string timing = null;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.DeactivateAppointmentService(appointmentSlotID, reason, notes, timing);

        // assert
        Assert.AreEqual(expected , actual);
    }

    [TestMethod]
    public void TestReactivateAppointmentServiceReturnsTrueWithValidSlotID()
    {
        // arrange
        const int appointmentSlotID = 6;
        const bool expected = true;
        bool actual = false;

        // act
        actual = _appointmentServiceManager.ReactivateAppointmentService(appointmentSlotID);

        // assert
    }

    [TestMethod]
    public void TestReactivateAppointmentServiceReturnsFalseWithInvalidSlotID()
    {
        // arrange
        const int appointmentSlotID = 999;
        const bool expected = false;
        bool actual = true;

        // act
        actual = _appointmentServiceManager.ReactivateAppointmentService(appointmentSlotID);

        // assert
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsCorrectSizeWithNoParameters()
    {
        // arrange
        const int count = 7;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated();

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsCorrectSizeWithValidStatus()
    {
        // arrange
        const string status = "Booked";
        const int count = 1;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(status: status);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsCorrectSizeWithValidServiceType()
    {
        // arrange
        const string serviceType = "Service Type 1";
        const int count = 5;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsCorrectSizeWithValidInput()
    {
        // arrange
        const string status = "Available";
        const string serviceType = "Service Type 1";
        const int count = 4;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(status: status, serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsCorrectSizeWithFullParameters()
    {
        // arrange
        const string status = "Available";
        const string serviceType = "Service Type 1";
        const int pageNumber = 10;
        const int pageSize = 10;
        const int count = 4;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(status, serviceType, pageNumber, pageSize);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
        Assert.AreEqual(pageNumber, actual.PageNumber);
        Assert.AreEqual(pageSize, actual.PageSize);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsEmptyWithInvalidStatus()
    {
        // arrange
        const string status = "blank";
        const int count = 0;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(status: status);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }

    [TestMethod]
    public void TestGetAppointmentServicePaginatedReturnsEmptyWithInvalidServiceType()
    {
        // arrange
        const string serviceType = "blank";
        const int count = 0;
        PaginatedResult<AppointmentServiceVM> actual;

        // act
        actual = _appointmentServiceManager.GetAppointmentServicePaginated(serviceType: serviceType);

        // assert
        Assert.AreEqual(count, actual.Item.Count);
    }
}
