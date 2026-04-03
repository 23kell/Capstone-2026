using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Numerics;
using System.Reflection.Emit;
using DataAccessFakes;
using DataAccessInterfaces;
using DataAccessLayer;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using static System.Net.Mime.MediaTypeNames;
namespace LogicLayerTests;


[TestClass]
/// <summary>
/// Creator: Emilia Keller
/// Created: 01/28/2026     
/// Summary: Holds Tests for Service Manager Class
/// Last Updated By: Emilia Keller
/// Last Updated: 02/05/2026
/// What Was Changed: Added Tests for Get Active/Inactive ServiceLists

    /// </summary>
public class ServiceListManagerTests
{
    ServiceListManager _serviceListManager = null;

    [TestInitialize]
    public void TestSetup()
    {
        _serviceListManager = new ServiceListManager(new ServiceListAccessorFake());
    }

    [TestMethod]
    public void CreateServiceListSuccessfully()
    {
        // arrange
        bool expectedResult = true;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]


    public void CreateServiceListFailFromServiceNameLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "SPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAM",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website2.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void CreateServiceListFailFromServiceDescriptionLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website1.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]




    public void CreateServiceListFailFromListingRequirementsLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void CreateServiceListFailFromWebsiteLinkLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.halskdfhaklsdjhflkjasdhfjklashdjkfhasjkldhfjklashdfjklashdjkflhaskjldfhajksldhfjklashdfjkhasdjkfhalksdjhflaksjdhfklasdjhfkalsjdhfkjlasdhflkajsdhfkjlsadhfklashdjkfhkfhasjkldhflkiuoqweryiouqweyriouwqyeriouqweflajksdhjklashdfz,mnxcbzxbcnm.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Website is in non valid format")]

    public void CreateServiceListFailFromWebsiteLinkBadFormat()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "boo",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void CreateServiceListFailFromEmailLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyiutowyeiotuweyruiotyweruityuwiertiywoieyrtuioyweiuytioweyrtuiyweioytiuowerytoiuwerytoiuweyrtouiwyeroituywerioutyoiuwerytouiweyriutyweoiurytyweriutywoiuerytuiowerytoiuweyrtoiuyweroiutyweoiurtywoiuertyiouwerytoiuwerytoiuwerytouiweyrtoiuwerytoiuwerytiouweyrtwreiutyowerityoweurtyowieurtyyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void CreateServiceListFailFromPhoneLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-55673429087508923740589723409852347890572374895790234785789234759082374859230",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void CreateServiceListSucceedsWithNullEmail()
    {
        // arrange
        bool expectedResult = true;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = null,
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void CreateServiceListSucceedsWithNullPhone()
    {
        // arrange
        bool expectedResult = true;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "joanne@company.com",
            Phone = null,
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]
    public void CreateServiceListFailsFromGeneralAvailabilityLength()
    {
        // arrange
        bool expectedResult = false;
        ServiceList serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]

    public void CreateServiceListVMSuccessfully()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void CreateServiceListVMFailsWithJustNullState()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = null,
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void CreateServiceListVMFailsWithJustNullCity()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = null,
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void CreateServiceListVMFailsWithJustNullZipCode()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = null,
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    public void CreateServiceListVMFailsWithJustNullAddress()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = "52202",
            Address = null,
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void CreateServiceListSuccessfullyWithNullVMValues()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = null,
            City = null,
            ZipCode = null,
            Address = null,
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void CreateServiceListVMFailsWithWrongStateLength()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void CreateServiceListVMFailsWithWrongCityLength()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las VegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void CreateServiceListVMFailsWithWrongZipCodeLength()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "676767",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void CreateServiceListVMFailsWithWrongAddressLength()
    {
        // arrange
        bool expectedResult = true;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceListID = 99105,
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "kjsdhfuhasdkjlfhasdifuyasdoifuioasdyfuiasdyfoiuasdyfiouasydfiuoasdyfiuoasdyfouiyasdouifyasdouifyasdoifuasydoifuyasdfydasioyfuyaosydfi",
        };
        // act
        bool actualResult = _serviceListManager.AddServiceList(serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    public void SelectActiveServiceListVMsSuccess()
    {
        // arrange
        int expectedServiceListID = 99100;
        string expectedServiceListName = "NameTest1";
        string expectedWebsiteLink = "www.website1.com";
        string expectedEmail = "joanne@company.com";
        string expectedPhoneNumber = "800-555-5551";
        int expectedItemsCount = 1;
        List<ServiceListVM> actualServiceLists = null;

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceLists();
        // assert
        Assert.AreEqual(expectedServiceListID, actualServiceLists[0].ServiceListID);
        Assert.AreEqual(expectedServiceListName, actualServiceLists[0].ServiceName);
        Assert.AreEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreEqual(expectedPhoneNumber, actualServiceLists[0].Phone);
        Assert.AreEqual(expectedItemsCount, actualServiceLists.Count());
    }

    [TestMethod]
    public void SelectActiveServiceListVMsFailsToGetInactiveServiceList()
    {
        // arrange
        int expectedServiceListID = 99101;
        string expectedServiceListName = "NameTest2";
        string expectedWebsiteLink = "www.website2.com";
        string expectedEmail = "robert@company.com";
        string expectedPhoneNumber = "800-555-5552";
        int expectedItemsCount = 2;
        List<ServiceListVM> actualServiceLists = null;

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceLists();
        // assert
        Assert.AreNotEqual(expectedServiceListID, actualServiceLists[0].ServiceListID);
        Assert.AreNotEqual(expectedServiceListName, actualServiceLists[0].ServiceName);
        Assert.AreNotEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreNotEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreNotEqual(expectedPhoneNumber, actualServiceLists[0].Phone);
        Assert.AreNotEqual(expectedItemsCount, actualServiceLists.Count());
    }

    [TestMethod]
    public void SelectInActiveServiceListVMsSuccess()
    {
        // arrange
        int expectedServiceListID = 99101;
        string expectedServiceListName = "NameTest2";
        string expectedWebsiteLink = "www.website2.com";
        string expectedEmail = "robert@company.com";
        string expectedPhoneNumber = "800-555-5552";
        int expectedItemsCount = 2;
        bool activation = false;
        List<ServiceListVM> actualServiceLists = null;

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceLists(activation);
        // assert
        Assert.AreEqual(expectedServiceListID, actualServiceLists[0].ServiceListID);
        Assert.AreEqual(expectedServiceListName, actualServiceLists[0].ServiceName);
        Assert.AreEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreEqual(expectedPhoneNumber, actualServiceLists[0].Phone);
        Assert.AreEqual(expectedItemsCount, actualServiceLists.Count());
    }

    [TestMethod]
    public void SelectInActiveServiceListVMsFailsToGetActiveServiceList()
    {
        // arrange
        int expectedServiceListID = 99100;
        string expectedServiceListName = "NameTest1";
        string expectedWebsiteLink = "www.website1.com";
        string expectedEmail = "joanne@company.com";
        string expectedPhoneNumber = "800-555-5551";
        int expectedItemsCount = 1;
        bool activation = false;
        List<ServiceListVM> actualServiceLists = null;

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceLists(activation);
        // assert
        Assert.AreNotEqual(expectedServiceListID, actualServiceLists[0].ServiceListID);
        Assert.AreNotEqual(expectedServiceListName, actualServiceLists[0].ServiceName);
        Assert.AreNotEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreNotEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreNotEqual(expectedPhoneNumber, actualServiceLists[0].Phone);
        Assert.AreNotEqual(expectedItemsCount, actualServiceLists.Count());
    }

    [TestMethod]
    public void SetActiveServiceListToInactive()
    {
        // arrange
        bool expectedResult = true;
        bool actualResult = false;
        int serviceListID = 99100;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    public void SetActiveServiceListToInactiveFailsDueToInactiveServiceListID()
    {
        // arrange
        bool expectedResult = false;
        bool actualResult = true;
        int serviceListID = 99101;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void SetActiveServiceListToInactiveFailsDueToNotUsedServiceListID()
    {
        // arrange
        bool expectedResult = false;
        bool actualResult = true;
        int serviceListID = 99101;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    public void SetInactiveServiceListToActive()
    {
        // arrange
        bool expectedResult = true;
        bool actualResult = false;
        bool setActive = true;
        int serviceListID = 99101;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID, setActive);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    public void SetInactiveServiceListToActiveFailsDueToActiveServiceListID()
    {
        // arrange
        bool expectedResult = false;
        bool actualResult = true;
        bool setActive = true;
        int serviceListID = 99100;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID, setActive);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    public void SetInactiveServiceListToActiveFailsDueToNotUsedServiceListID()
    {
        // arrange
        bool expectedResult = false;
        bool actualResult = true;
        bool setActive = true;
        int serviceListID = 00001;

        // act
        actualResult = _serviceListManager.SetActvationOnServiceList(serviceListID, setActive);
        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }




    [TestMethod]
    public void UpdateServiceListSuccessfully()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]


    public void UpdateServiceListFailFromServiceNameLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "SPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAMSPAM",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website2.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void UpdateServiceListFailFromServiceDescriptionLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website1.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]




    public void UpdateServiceListFailFromListingRequirementsLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void UpdateServiceListFailFromWebsiteLinkLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.halskdfhaklsdjhflkjasdhfjklashdjkfhasjkldhfjklashdfjklashdjkflhaskjldfhajksldhfjklashdfjkhasdjkfhalksdjhflaksjdhfklasdjhfkalsjdhfkjlasdhflkajsdhfkjlsadhfklashdjkfhkfhasjkldhflkiuoqweryiouqweyriouwqyeriouqweflajksdhjklashdfz,mnxcbzxbcnm.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Website is in non valid format")]

    public void UpdateServiceListFailFromWebsiteLinkBadFormat()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "boo",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void UpdateServiceListFailFromEmailLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyiutowyeiotuweyruiotyweruityuwiertiywoieyrtuioyweiuytioweyrtuiyweioytiuowerytoiuwerytoiuweyrtouiwyeroituywerioutyoiuwerytouiweyriutyweoiurytyweriutywoiuerytuiowerytoiuweyrtoiuyweroiutyweoiurtywoiuertyiouwerytoiuwerytoiuwerytouiweyrtoiuwerytoiuwerytiouweyrtwreiutyowerityoweurtyowieurtyyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]

    public void UpdateServiceListFailFromPhoneLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-55673429087508923740589723409852347890572374895790234785789234759082374859230",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void UpdateServiceListSucceedsWithNullEmail()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = null,
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void UpdateServiceListSucceedsWithNullPhone()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "joanne@company.com",
            Phone = null,
            GeneralAvailability = "GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [ExpectedException(typeof(ArgumentException), " information Length Exceeded.")]
    public void UpdateServiceListFailsFromGeneralAvailabilityLength()
    {
        // arrange
        bool expectedResult = false;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6GeneralAvalibility6"
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]

    public void UpdateServiceListVMSuccessfully()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void UpdateServiceListVMFailsWithJustNullState()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = null,
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void UpdateServiceListVMFailsWithJustNullCity()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = null,
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information cannot be partially filled")]
    public void UpdateServiceListVMFailsWithJustNullZipCode()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = null,
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    public void UpdateServiceListVMFailsWithJustNullAddress()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",

            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV",
            City = "Las Vegas",
            ZipCode = "52202",
            Address = null,
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void UpdateServiceListSuccessfullyWithNullVMValues()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = null,
            City = null,
            ZipCode = null,
            Address = null,
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void UpdateServiceListVMFailsWithWrongStateLength()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void UpdateServiceListVMFailsWithWrongCityLength()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {
            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las VegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegasVegas",
            ZipCode = "52302",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void UpdateServiceListVMFailsWithWrongZipCodeLength()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "676767",
            Address = "123 Casino Lane",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    [ExpectedException(typeof(ArgumentException), "Address information Length Exceeded.")]
    public void UpdateServiceListVMFailsWithWrongAddressLength()
    {
        // arrange
        bool expectedResult = true;
        int serviceListID = 99105;
        ServiceListVM serviceListVM = new ServiceListVM()
        {

            ServiceName = "NameTest6",
            ServiceDescription = "DescriptionTest6",
            ListingRequirements = "ListingRequirements6",
            WebsiteLink = "www.website6.com",
            Email = "yahyah@company.com",
            Phone = "800-555-5567",
            GeneralAvailability = "GeneralAvalibility6",
            USState = "NV3",
            City = "Las Vegas",
            ZipCode = "52302",
            Address = "kjsdhfuhasdkjlfhasdifuyasdoifuioasdyfuiasdyfoiuasdyfiouasydfiuoasdyfiuoasdyfouiyasdouifyasdouifyasdoifuasydoifuyasdfydasioyfuyaosydfi",
        };
        // act
        bool actualResult = _serviceListManager.EditServiceList(serviceListID, serviceListVM);

        // assert
        //Assert.AreEqual(expectedResult, actualResult);
    }
    [TestMethod]
    public void SelectServiceListVMByIDSuccess()
    {
        // arrange
        int expectedServiceListID = 99100;
        string expectedServiceListName = "NameTest1";
        string expectedServiceListDescription = "DescriptionTest1";
        string expectedListingRequirements = "ListingRequirements1";
        string expectedWebsiteLink = "www.website1.com";
        string expectedEmail = "joanne@company.com";
        string expectedPhoneNumber = "800-555-5551";
        string expectedGeneralAvailability = "GeneralAvalibility1";
        bool expectedActive = true;
        string expectedUSState = "NM";
        string expectedZipCode = "52302";
        string expectedAddress = "308 Negra Arroyo Lane";
        string expectedCity = "Albeuquerque";
        ServiceListVM actualServiceList = null;

        // act
        actualServiceList = _serviceListManager.GetDetailsForServiceList(expectedServiceListID);
        // assert
        Assert.AreEqual(expectedServiceListID, actualServiceList.ServiceListID);
        Assert.AreEqual(expectedServiceListName, actualServiceList.ServiceName);
        Assert.AreEqual(expectedServiceListDescription, actualServiceList.ServiceDescription);
        Assert.AreEqual(expectedWebsiteLink, actualServiceList.WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceList.Email);
        Assert.AreEqual(expectedGeneralAvailability, actualServiceList.GeneralAvailability);
        Assert.AreEqual(expectedActive, actualServiceList.Active);
        Assert.AreEqual(expectedPhoneNumber, actualServiceList.Phone);
        Assert.AreEqual(expectedUSState, actualServiceList.USState);
        Assert.AreEqual(expectedZipCode, actualServiceList.ZipCode);
        Assert.AreEqual(expectedAddress, actualServiceList.Address);
        Assert.AreEqual(expectedCity, actualServiceList.City);


    }

    [TestMethod]
    public void SelectServiceListVMByIDSuccessWithNullValues()
    {
        // arrange
        int expectedServiceListID = 99102;
        string expectedServiceListName = "NameTest3";
        string expectedServiceListDescription = "DescriptionTest3";
        string expectedListingRequirements = "ListingRequirements3";
        string expectedWebsiteLink = "www.website3.com";
        string expectedEmail = null;
        string expectedPhoneNumber = null;
        string expectedGeneralAvailability = "GeneralAvalibility3";
        bool expectedActive = false;
        string expectedUSState = null;
        string expectedZipCode = null;
        string expectedAddress = null;
        string expectedCity = null;
        ServiceListVM actualServiceList = null;

        // act
        actualServiceList = _serviceListManager.GetDetailsForServiceList(expectedServiceListID);
        // assert
        Assert.AreEqual(expectedServiceListID, actualServiceList.ServiceListID);
        Assert.AreEqual(expectedServiceListName, actualServiceList.ServiceName);
        Assert.AreEqual(expectedServiceListDescription, actualServiceList.ServiceDescription);
        Assert.AreEqual(expectedWebsiteLink, actualServiceList.WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceList.Email);
        Assert.AreEqual(expectedGeneralAvailability, actualServiceList.GeneralAvailability);
        Assert.AreEqual(expectedActive, actualServiceList.Active);
        Assert.AreEqual(expectedPhoneNumber, actualServiceList.Phone);
        Assert.AreEqual(expectedUSState, actualServiceList.USState);
        Assert.AreEqual(expectedZipCode, actualServiceList.ZipCode);
        Assert.AreEqual(expectedAddress, actualServiceList.Address);
        Assert.AreEqual(expectedCity, actualServiceList.City);
    }

    [TestMethod]
    public void SelectServiceListVMByIDFailsWithBadID()
    {
        // arrange
        int expectedServiceListID = 99999;
        ServiceListVM actualServiceList = null;

        // act
        actualServiceList = _serviceListManager.GetDetailsForServiceList(expectedServiceListID);
        // assert
        Assert.AreEqual(0, actualServiceList.ServiceListID);
        Assert.IsNull(actualServiceList.ServiceName);
        Assert.IsNull(actualServiceList.ServiceDescription);
        Assert.IsNull(actualServiceList.WebsiteLink);
        Assert.IsNull(actualServiceList.Email);
        Assert.IsNull(actualServiceList.GeneralAvailability);
        Assert.IsFalse(actualServiceList.Active);
        Assert.IsNull(actualServiceList.Phone);
        Assert.IsNull(actualServiceList.USState);
        Assert.IsNull(actualServiceList.ZipCode);
        Assert.IsNull(actualServiceList.Address);
        Assert.IsNull(actualServiceList.City);
    }






    [TestMethod]
    public void SelectServiceListVMFilterDetailsGetsActiveWithLocation()
    {
        // arrange
        string expectedServiceName = "NameTest1";
        string expectedServiceDescription = "DescriptionTest1";
        string expectedListingRequirements = "ListingRequirements1";
        string expectedWebsiteLink = "www.website1.com";
        string expectedEmail = "joanne@company.com";
        string expectedPhone = "800-555-5551";
        string expectedGeneralAvailability = "GeneralAvalibility1";
        bool expectedActive = true;
        string expectedUSState = "NM";
        string expectedCity = "Albeuquerque";
        string expectedZipCode = "52302";
        string expectedAddress = "308 Negra Arroyo Lane";
        List<ServiceListVM> actualServiceLists = new List<ServiceListVM>();

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(true, true);
        // assert

        Assert.AreEqual(expectedServiceName, actualServiceLists[0].ServiceName);
        Assert.AreEqual(expectedServiceDescription, actualServiceLists[0].ServiceDescription);
        Assert.AreEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreEqual(expectedGeneralAvailability, actualServiceLists[0].GeneralAvailability);
        Assert.AreEqual(expectedActive, actualServiceLists[0].Active);
        Assert.AreEqual(expectedPhone, actualServiceLists[0].Phone);
        Assert.AreEqual(expectedListingRequirements, actualServiceLists[0].ListingRequirements);
        Assert.AreEqual(expectedUSState, actualServiceLists[0].USState);
        Assert.AreEqual(expectedCity, actualServiceLists[0].City);
        Assert.AreEqual(expectedZipCode, actualServiceLists[0].ZipCode);
        Assert.AreEqual(expectedAddress, actualServiceLists[0].Address);
        Assert.AreEqual(1, actualServiceLists.Count);
    }

    [TestMethod]
    public void SelectServiceListVMFilterDetailsGetsInactiveWithoutLocation()
    {
        // arrange
        string expectedServiceName = "NameTest3";
        string expectedServiceDescription = "DescriptionTest3";
        string expectedListingRequirements = "ListingRequirements3";
        string expectedWebsiteLink = "www.website3.com";
        string expectedEmail = null;
        string expectedPhone = null;
        string expectedGeneralAvailability = "GeneralAvalibility3";
        bool expectedActive = false;
        string expectedUSState = null;
        string expectedCity = null;
        string expectedZipCode = null;
        string expectedAddress = null;
        List<ServiceListVM> actualServiceLists = new List<ServiceListVM>();

        // act
        actualServiceLists = _serviceListManager.GetActiveServiceListsWithDetailsForFilters(false, false);
        // assert

        Assert.AreEqual(expectedServiceName, actualServiceLists[0].ServiceName);
        Assert.AreEqual(expectedServiceDescription, actualServiceLists[0].ServiceDescription);
        Assert.AreEqual(expectedWebsiteLink, actualServiceLists[0].WebsiteLink);
        Assert.AreEqual(expectedEmail, actualServiceLists[0].Email);
        Assert.AreEqual(expectedGeneralAvailability, actualServiceLists[0].GeneralAvailability);
        Assert.AreEqual(expectedActive, actualServiceLists[0].Active);
        Assert.AreEqual(expectedPhone, actualServiceLists[0].Phone);
        Assert.AreEqual(expectedListingRequirements, actualServiceLists[0].ListingRequirements);
        Assert.AreEqual(expectedUSState, actualServiceLists[0].USState);
        Assert.AreEqual(expectedCity, actualServiceLists[0].City);
        Assert.AreEqual(expectedZipCode, actualServiceLists[0].ZipCode);
        Assert.AreEqual(expectedAddress, actualServiceLists[0].Address);
        Assert.AreEqual(1, actualServiceLists.Count);
    }
}
