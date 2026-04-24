/// <summary>
/// Creator:            Edward McKeown
/// Created:            03/29/2026
/// Summary:            Unit tests for SupportTicketManager.
///                     Uses SupportTicketAccessorFake for isolation.
///                     CRS-SYS-111 — View All Support Tickets
///                     CRS-SYS-112 — Update Support Ticket Status
///                     CRS-SYS-113 — Close a Resolved Support Ticket
/// Last Updated By:    Edward McKeown
/// Last Updated:       03/29/2026
/// What Was Changed:   Initial Creation.
/// </summary>
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using LogicLayerInterfaces;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{

    [TestClass]
    public class SupportTicketManagerTests
    {
        private ISupportTicketManager _manager;

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Wires up a fresh fake and manager before each test.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestInitialize]
        public void TestSetup()
        {
            _manager = new SupportTicketManager(new SupportTicketAccessorFake());
        }

        // =========================================================
        // CRS-SYS-111 — GetTicketsByStatus
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Null status should return all three seeded tickets.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByStatus_NullStatus_ReturnsAllThreeTickets()
        {
            var results = _manager.GetTicketsByStatus(null);

            Assert.AreEqual(3, results.Count);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Filtering by Open should return exactly one ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByStatus_OpenStatus_ReturnsOneTicket()
        {
            var results = _manager.GetTicketsByStatus("Open");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Open", results[0].TicketStatus);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Filtering by a status with no matches returns empty list.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketsByStatus_ClosedStatus_ReturnsEmptyList()
        {
            var results = _manager.GetTicketsByStatus("Closed");

            Assert.AreEqual(0, results.Count);
        }

        // =========================================================
        // CRS-SYS-111 — GetTicketByID
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Valid ID 1 should return the Open ticket.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketByID_ValidID_ReturnsCorrectTicket()
        {
            var result = _manager.GetTicketByID(1);

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.TicketID);
            Assert.AreEqual("Cannot log in to my account", result.TicketSubject);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Nonexistent ID should return null.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void GetTicketByID_InvalidID_ReturnsNull()
        {
            var result = _manager.GetTicketByID(9999);

            Assert.IsNull(result);
        }

        // =========================================================
        // CRS-SYS-112 — UpdateTicketStatus
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updating Open ticket to In Progress should return true.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void UpdateTicketStatus_ValidTransition_ReturnsTrue()
        {
            bool result = _manager.UpdateTicketStatus(1, "In Progress", "admin-001");

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            After update the status should reflect the new value.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void UpdateTicketStatus_ValidTransition_StatusIsUpdated()
        {
            _manager.UpdateTicketStatus(1, "In Progress", "admin-001");

            var updated = _manager.GetTicketByID(1);
            Assert.AreEqual("In Progress", updated.TicketStatus);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Invalid status value should throw ArgumentException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void UpdateTicketStatus_InvalidStatus_ThrowsArgumentException()
        {
            _manager.UpdateTicketStatus(1, "Pending");
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Updating a nonexistent ticket should throw InvalidOperationException.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void UpdateTicketStatus_NonexistentTicket_ThrowsInvalidOperationException()
        {
            _manager.UpdateTicketStatus(9999, "In Progress");
        }

        // =========================================================
        // CRS-SYS-113 — CloseTicket
        // =========================================================

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closing an open ticket should return true.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void CloseTicket_OpenTicket_ReturnsTrue()
        {
            bool result = _manager.CloseTicket(1);

            Assert.IsTrue(result);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            After closing, ticket status should be Closed.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        public void CloseTicket_OpenTicket_StatusBecomeClosed()
        {
            _manager.CloseTicket(1);

            var updated = _manager.GetTicketByID(1);
            Assert.AreEqual("Closed", updated.TicketStatus);
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closing an already-Closed ticket should throw.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CloseTicket_AlreadyClosed_ThrowsInvalidOperationException()
        {
            _manager.CloseTicket(1);
            _manager.CloseTicket(1); // second close should throw
        }

        /// <summary>
        /// Creator:            Edward McKeown
        /// Created:            03/29/2026
        /// Summary:            Closing a nonexistent ticket should throw.
        /// Last Updated By:    Edward McKeown
        /// Last Updated:       03/29/2026
        /// What Was Changed:   Initial Creation.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void CloseTicket_NonexistentTicket_ThrowsInvalidOperationException()
        {
            _manager.CloseTicket(9999);
        }
    }
}