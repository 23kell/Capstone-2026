using System;
using System.Collections.Generic;
using DataAccessFakes;
using DataDomain;
using LogicLayer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogicLayerTests
{
    /// <summary>
    /// Creator: Mouftaou Orou Dramani
    /// Created: 04/23/2026
    /// Summary: Unit tests for the four new VolunteerTaskManager methods added for
    ///          CRS-VT-81 (View Upcoming Tasks), CRS-VT-23 (Filter Tasks By Type),
    ///          and CRS-VT-24 (View Task Requirements / Get All Task Types).
    ///          All tests use TaskAccessorFake to avoid database dependencies.
    /// Last Updated By: Mouftaou Orou Dramani
    /// Last Updated: 04/23/2026
    /// What Was Changed: Initial Creation.
    /// </summary>
    [TestClass]
    public class VolunteerTaskManagerTests
    {
        private VolunteerTaskManager _manager = null!;

        [TestInitialize]
        public void Setup()
        {
            _manager = new VolunteerTaskManager(new TaskAccessorFake());
        }

        // ── GetUpcomingActiveTasks ──────────────────────────────────────────

        [TestMethod]
        public void GetUpcomingActiveTasks_ReturnsOnlyActiveAndFutureTasks()
        {
            List<VolunteerOpportunity> results = _manager.GetUpcomingActiveTasks();

            // Fake has 2 Active tasks with future dates and 1 Closed task.
            Assert.AreEqual(2, results.Count);
            foreach (var task in results)
            {
                Assert.AreEqual("Active", task.TaskStatus);
                Assert.IsTrue(task.TaskDate!.Value.Date >= DateTime.Today);
            }
        }

        [TestMethod]
        public void GetUpcomingActiveTasks_ResultsAreOrderedByDateAscending()
        {
            List<VolunteerOpportunity> results = _manager.GetUpcomingActiveTasks();

            Assert.IsTrue(results.Count >= 2);
            Assert.IsTrue(results[0].TaskDate <= results[1].TaskDate);
        }

        [TestMethod]
        public void GetUpcomingActiveTasks_TasksIncludeNewFields()
        {
            List<VolunteerOpportunity> results = _manager.GetUpcomingActiveTasks();

            Assert.IsTrue(results.Count > 0);
            Assert.IsFalse(string.IsNullOrWhiteSpace(results[0].TaskType));
            Assert.IsFalse(string.IsNullOrWhiteSpace(results[0].Difficulty));
        }

        // ── GetTasksByType ──────────────────────────────────────────────────

        [TestMethod]
        public void GetTasksByType_ReturnsMatchingActiveTasks()
        {
            List<VolunteerOpportunity> results = _manager.GetTasksByType("Food Distribution");

            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("Food Distribution", results[0].TaskType);
        }

        [TestMethod]
        public void GetTasksByType_ReturnsEmptyForUnknownType()
        {
            List<VolunteerOpportunity> results = _manager.GetTasksByType("NonExistentType");

            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetTasksByType_ThrowsOnEmptyType()
        {
            _manager.GetTasksByType("");
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetTasksByType_ThrowsOnWhiteSpaceType()
        {
            _manager.GetTasksByType("   ");
        }

        // ── GetTasksByLocation ──────────────────────────────────────────────

        [TestMethod]
        public void GetTasksByLocation_ReturnsTasksContainingSearchTerm()
        {
            List<VolunteerOpportunity> results = _manager.GetTasksByLocation("Cedar Rapids");

            Assert.AreEqual(2, results.Count);
        }

        [TestMethod]
        public void GetTasksByLocation_ReturnsEmptyForNoMatch()
        {
            List<VolunteerOpportunity> results = _manager.GetTasksByLocation("Nonexistent City");

            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void GetTasksByLocation_ThrowsOnEmptyLocation()
        {
            _manager.GetTasksByLocation("");
        }

        // ── GetAllTaskTypes ─────────────────────────────────────────────────

        [TestMethod]
        public void GetAllTaskTypes_ReturnsDistinctActiveTypes()
        {
            List<string> types = _manager.GetAllTaskTypes();

            // Fake has 2 active tasks with types "Food Distribution" and "Administrative".
            Assert.AreEqual(2, types.Count);
        }

        [TestMethod]
        public void GetAllTaskTypes_DoesNotIncludeClosedTaskTypes()
        {
            List<string> types = _manager.GetAllTaskTypes();

            // "Cleanup" belongs to the Closed task and must not appear.
            Assert.IsFalse(types.Contains("Cleanup"));
        }

        [TestMethod]
        public void GetAllTaskTypes_ReturnsNonEmptyStrings()
        {
            List<string> types = _manager.GetAllTaskTypes();

            foreach (string t in types)
                Assert.IsFalse(string.IsNullOrWhiteSpace(t));
        }
    }
}
