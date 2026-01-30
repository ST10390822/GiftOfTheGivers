using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiftOfTheGivers.Controllers;
using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace TestProjectWebApp
{
    [TestClass]
    public class DisasterEditIntegrationTests
    {
        private static DbContextOptions<WebAppDbContext> CreateNewContextOptions()
        {
            return new DbContextOptionsBuilder<WebAppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [TestMethod]
        public async Task Edit_Get_NullId_ReturnsNotFound()
        {
            var options = CreateNewContextOptions();

            using var context = new WebAppDbContext(options);
            var controller = new DisasterReportsController(context);

            var result = await controller.Edit(null);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task Edit_Get_NotFound_ReturnsNotFound()
        {
            var options = CreateNewContextOptions();

            using var context = new WebAppDbContext(options);
            var controller = new DisasterReportsController(context);

            var result = await controller.Edit(999);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task Edit_Get_Found_ReturnsViewWithModel()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Edit",
                    LastName = "User",
                    EmailAddress = "edit@example.com",
                    PasswordHash = "hash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var disaster = new DisasterReport
                {
                    UserId = user.UserId,
                    Title = "Original",
                    Location = "Loc",
                    Date = new DateTime(2025, 2, 2)
                };
                context.DisasterReports.Add(disaster);
                await context.SaveChangesAsync();

                var controller = new DisasterReportsController(context);

                var result = await controller.Edit(disaster.DisasterId);

                Assert.IsInstanceOfType(result, typeof(ViewResult));
                var view = (ViewResult)result;
                Assert.IsNotNull(view.Model);
                Assert.IsInstanceOfType(view.Model, typeof(DisasterReport));
                var model = (DisasterReport)view.Model;
                Assert.AreEqual(disaster.DisasterId, model.DisasterId);
                Assert.AreEqual("Original", model.Title);
            }
        }

        [TestMethod]
        public async Task Edit_Post_IdMismatch_ReturnsNotFound()
        {
            var options = CreateNewContextOptions();

            using var context = new WebAppDbContext(options);
            var controller = new DisasterReportsController(context);

            var model = new DisasterReport { DisasterId = 1, UserId = 1, Title = "T", Location = "L", Date = DateTime.Today };

            var result = await controller.Edit(2, model);

            Assert.IsInstanceOfType(result, typeof(NotFoundResult));
        }

        [TestMethod]
        public async Task Edit_Post_InvalidModel_ReturnsViewWithModelAndDoesNotChangeDb()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Invalid",
                    LastName = "User",
                    EmailAddress = "invalid@example.com",
                    PasswordHash = "hash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var disaster = new DisasterReport
                {
                    UserId = user.UserId,
                    Title = "KeepMe",
                    Location = "KeepLoc",
                    Date = DateTime.Today
                };
                context.DisasterReports.Add(disaster);
                await context.SaveChangesAsync();

                var controller = new DisasterReportsController(context);

                // make model invalid
                controller.ModelState.AddModelError("Title", "Required");

                var updated = new DisasterReport
                {
                    DisasterId = disaster.DisasterId,
                    UserId = disaster.UserId,
                    Title = "", // invalid
                    Location = "Changed",
                    Date = disaster.Date
                };

                var result = await controller.Edit(disaster.DisasterId, updated);

                Assert.IsInstanceOfType(result, typeof(ViewResult));
                var view = (ViewResult)result;
                Assert.IsInstanceOfType(view.Model, typeof(DisasterReport));
                var returned = (DisasterReport)view.Model;
                Assert.AreEqual(updated.DisasterId, returned.DisasterId);

                // DB unchanged
                var fromDb = await context.DisasterReports.FindAsync(disaster.DisasterId);
                Assert.IsNotNull(fromDb);
                Assert.AreEqual("KeepMe", fromDb.Title);
                Assert.AreEqual("KeepLoc", fromDb.Location);
            }
        }

        [TestMethod]
        public async Task Edit_Post_ValidModel_UpdatesDbAndRedirectsToIndex()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Valid",
                    LastName = "User",
                    EmailAddress = "valid@example.com",
                    PasswordHash = "hash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var disaster = new DisasterReport
                {
                    UserId = user.UserId,
                    Title = "Before",
                    Location = "BeforeLoc",
                    Date = DateTime.Today
                };
                context.DisasterReports.Add(disaster);
                await context.SaveChangesAsync();

                var controller = new DisasterReportsController(context);

                var updated = new DisasterReport
                {
                    DisasterId = disaster.DisasterId,
                    UserId = disaster.UserId,
                    Title = "After",
                    Location = "AfterLoc",
                    Date = disaster.Date.AddDays(1)
                };

                var result = await controller.Edit(disaster.DisasterId, updated);

                Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
                var redirect = (RedirectToActionResult)result;
                Assert.AreEqual("Index", redirect.ActionName);

                var fromDb = await context.DisasterReports.FindAsync(disaster.DisasterId);
                Assert.IsNotNull(fromDb);
                Assert.AreEqual("After", fromDb.Title);
                Assert.AreEqual("AfterLoc", fromDb.Location);
                Assert.AreEqual(updated.Date.Date, fromDb.Date.Date);
            }
        }
    }
}