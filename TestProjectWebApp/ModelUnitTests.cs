using Microsoft.VisualStudio.TestTools.UnitTesting;
using GiftOfTheGivers.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace TestProjectWebApp
{
    [TestClass]
    public class ModelUnitTests
    {
        private static IList<ValidationResult> Validate(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, serviceProvider: null, items: null);
            Validator.TryValidateObject(model, context, results, validateAllProperties: true);
            return results;
        }

        // ---------- User model tests ----------

        [TestMethod]
        public void User_ValidModel_PassesValidation()
        {
            var model = new User
            {
                FirstName = "First",
                LastName = "Last",
                EmailAddress = "user@example.com",
                PasswordHash = "somehash"
            };

            var results = Validate(model);
            Assert.AreEqual(0, results.Count, $"Validation failed: {string.Join(", ", results.Select(r => r.ErrorMessage))}");
        }

        [TestMethod]
        public void User_MissingEmail_FailsValidation()
        {
            var model = new User
            {
                FirstName = "First",
                LastName = "Last",
                EmailAddress = "", // invalid per [Required]
                PasswordHash = "somehash"
            };

            var results = Validate(model);
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains(nameof(User.EmailAddress))));
        }

        [TestMethod]
        public void User_FirstName_TooLong_FailsValidation()
        {
            var longName = new string('A', 101);
            var model = new User
            {
                FirstName = longName,
                LastName = "Last",
                EmailAddress = "u@e.com",
                PasswordHash = "hash"
            };

            var results = Validate(model);
            Assert.IsTrue(results.Any(), "Expected validation errors for too-long FirstName.");
        }

        // ---------- DisasterReport model tests ----------

        [TestMethod]
        public void DisasterReport_ValidModel_PassesValidation()
        {
            var model = new DisasterReport
            {
                UserId = 1,
                Title = "Title",
                Location = "Location",
                Date = DateTime.Today
            };

            var results = Validate(model);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void DisasterReport_MissingTitle_FailsValidation()
        {
            var model = new DisasterReport
            {
                UserId = 1,
                Title = "", // invalid
                Location = "Location",
                Date = DateTime.Today
            };

            var results = Validate(model);
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains(nameof(DisasterReport.Title))));
        }

        // ---------- Donation model tests ----------

        [TestMethod]
        public void Donation_ValidModel_PassesValidation()
        {
            var model = new Donation
            {
                UserId = 1,
                Date = DateTime.Today,
                Amount = 100.00m,
                Type = "Monetary"
            };

            var results = Validate(model);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void Donation_MissingType_FailsValidation()
        {
            var model = new Donation
            {
                UserId = 1,
                Date = DateTime.Today,
                Amount = 50.00m,
                Type = "" // invalid
            };

            var results = Validate(model);
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains(nameof(Donation.Type))));
        }

        // ---------- Volunteer model tests ----------

        [TestMethod]
        public void Volunteer_ValidModel_PassesValidation()
        {
            var model = new Volunteer
            {
                UserId = 1
            };

            var results = Validate(model);
            Assert.AreEqual(0, results.Count);
        }

        // Note: UserId is an int (non-nullable); [Required] on value types is not enforced the same way.
        // We avoid testing "missing" numeric values because default(int)==0 may be considered valid by DataAnnotations.

        // ---------- ReliefEffort model tests ----------

        [TestMethod]
        public void ReliefEffort_ValidModel_PassesValidation()
        {
            var model = new ReliefEffort
            {
                DisasterId = 1,
                Title = "Relief",
                Time = new TimeSpan(10, 0, 0),
                Date = DateTime.Today
            };

            var results = Validate(model);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void ReliefEffort_MissingTitle_FailsValidation()
        {
            var model = new ReliefEffort
            {
                DisasterId = 1,
                Title = "", // invalid
                Time = new TimeSpan(10, 0, 0),
                Date = DateTime.Today
            };

            var results = Validate(model);
            Assert.IsTrue(results.Any(r => r.MemberNames.Contains(nameof(ReliefEffort.Title))));
        }
    }
}