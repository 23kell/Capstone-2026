using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator:            Edward McKeown
    /// Created:            04/19/2026
    /// Summary:            Unit tests for SupportTicketManager.AddSupportTicket
    ///                     and SupportTicketManager.GetTicketsByUser, backing
    ///                     CRS-SYS-40 (Create Support Ticket — self-service +
    ///                     admin-on-behalf-of).
    ///                     Uses SupportTicketAccessorFake for isolation. Sits
    ///                     alongside the existing SupportTicketManagerTests.cs;
    ///                     does not modify it.
    ///                     CRS-SYS-40 — Create Support Ticket
    /// Last Updated By:    Edward McKeown
    /// Last Updated:       04/19/2026
    /// What Was Changed:   Initial Creation.
    /// </summary>
    [TestClass]
    public class CreateSupportTicketManagerTests
    {
        private ISupportTicketManager _manager;

        // The "user 1" UserID matches one of the seeded tickets in
        // SupportTicketAccessorFake (TicketID 1, Status Open).
        private const string SeededUserID = "11111111-1111-1111-1111-111111111111";

        // A different user used by the GetTicketsByUser tests.
        private const string OtherUserID = "99999999-9999-9999-9999-999999999999";

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Wires up a fresh fake and manager before each test.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _manager = new SupportTicketManager(new SupportTicketAccessorFake());
        }

        // =====================================================================
        // CRS-SYS-40 — AddSupportTicket happy path
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            AddSupportTicket returns a positive new TicketID
        ///                     for valid input.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void AddSupportTicket_ValidInput_ReturnsPositiveTicketID()
        {
            int newID = _manager.AddSupportTicket(
                OtherUserID,
                "App freezes on the donations page",
                "Spinner shows for 30 seconds then the page reloads.");

            Assert.IsTrue(newID > 0,
                "AddSupportTicket should return a positive TicketID on success.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            After AddSupportTicket, the new ticket should be
        ///                     retrievable by ID with status Open and the trimmed
        ///                     subject preserved.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void AddSupportTicket_ValidInput_PersistsTicketWithStatusOpen()
        {
            int newID = _manager.AddSupportTicket(
                OtherUserID,
                "  Subject with surrounding whitespace  ",
                "  Description with surrounding whitespace.  ");

            var saved = _manager.GetTicketByID(newID);

            Assert.IsNotNull(saved, "Newly created ticket should be retrievable.");
            Assert.AreEqual("Open", saved.TicketStatus,
                "Newly created ticket should default to status Open.");
            Assert.AreEqual("Subject with surrounding whitespace",
                saved.TicketSubject,
                "Subject should be trimmed before save.");
        }

        // =====================================================================
        // CRS-SYS-40 — AddSupportTicket validation failures
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Null userID should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddSupportTicket_NullUserID_ThrowsArgumentException()
        {
            _manager.AddSupportTicket(null, "Subject", "Description");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Whitespace userID should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddSupportTicket_WhitespaceUserID_ThrowsArgumentException()
        {
            _manager.AddSupportTicket("   ", "Subject", "Description");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Empty subject should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddSupportTicket_EmptySubject_ThrowsArgumentException()
        {
            _manager.AddSupportTicket(OtherUserID, "", "Description");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Subject longer than 255 characters should throw.
        ///                     Matches the nvarchar(255) column constraint.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddSupportTicket_SubjectOver255Chars_ThrowsArgumentException()
        {
            string tooLong = new string('A', 256);
            _manager.AddSupportTicket(OtherUserID, tooLong, "Description");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Empty description should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddSupportTicket_EmptyDescription_ThrowsArgumentException()
        {
            _manager.AddSupportTicket(OtherUserID, "Subject", "");
        }

        // =====================================================================
        // CRS-SYS-40 — GetTicketsByUser
        // =====================================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            A user with a seeded ticket should get exactly one
        ///                     ticket back from the seeded fake.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByUser_SeededUser_ReturnsOneTicket()
        {
            var results = _manager.GetTicketsByUser(SeededUserID);

            Assert.AreEqual(1, results.Count,
                "Seeded user 1 has exactly one ticket in the fake.");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            A user with no tickets should get an empty list,
        ///                     never null.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByUser_UserWithNoTickets_ReturnsEmptyList()
        {
            var results = _manager.GetTicketsByUser(OtherUserID);

            Assert.IsNotNull(results, "Should return an empty list, not null.");
            Assert.AreEqual(0, results.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            After AddSupportTicket, that ticket should appear
        ///                     in the GetTicketsByUser result for its owner.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByUser_AfterAdd_NewTicketAppears()
        {
            int newID = _manager.AddSupportTicket(
                OtherUserID,
                "New issue from user",
                "Something went wrong.");

            var results = _manager.GetTicketsByUser(OtherUserID);

            Assert.AreEqual(1, results.Count,
                "User should now have exactly one ticket after AddSupportTicket.");
            Assert.AreEqual(newID, results[0].TicketID);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            04/19/2026
        /// Summary:            Null userID should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       04/19/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetTicketsByUser_NullUserID_ThrowsArgumentException()
        {
            _manager.GetTicketsByUser(null);
        }
    }
}
