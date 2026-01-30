using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GiftOfTheGivers.Controllers;
using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace TestProjectWebApp
{
    [TestClass]
    public class DisasterTests
    {
        private static DbContextOptions<WebAppDbContext> CreateNewContextOptions()
        {
            // Use a unique in-memory database for each test
            return new DbContextOptionsBuilder<WebAppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [TestMethod]
        public async Task Create_Post_ValidModel_AddsDisasterAndRedirectsToIndex()
        {
            var options = CreateNewContextOptions();

            // Arrange - create context and add a user for FK
            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Dis",
                    LastName = "Tester",
                    EmailAddress = "disaster@example.com",
                    PasswordHash = "fakehash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var controller = new DisasterReportsController(context);

                var disaster = new DisasterReport
                {
                    UserId = user.UserId,
                    Title = "Flood in Testville",
                    Location = "Testville",
                    Date = new DateTime(2025, 1, 1)
                };

                // Act
                var result = await controller.Create(disaster);

                // Assert - redirected to Index
                Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
                var redirect = (RedirectToActionResult)result;
                Assert.AreEqual("Index", redirect.ActionName);

                // Assert - disaster saved
                var saved = context.DisasterReports.SingleOrDefault();
                Assert.IsNotNull(saved);
                Assert.AreEqual(user.UserId, saved.UserId);
                Assert.AreEqual("Flood in Testville", saved.Title);
                Assert.AreEqual("Testville", saved.Location);
                Assert.AreEqual(new DateTime(2025, 1, 1).Date, saved.Date.Date);
            }
        }

        [TestMethod]
        public async Task Create_Post_InvalidModel_ReturnsViewWithModel()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Bad",
                    LastName = "Input",
                    EmailAddress = "badinput@example.com",
                    PasswordHash = "fakehash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var controller = new DisasterReportsController(context);

                // Force invalid model state (missing Title)
                controller.ModelState.AddModelError("Title", "Required");

                var disaster = new DisasterReport
                {
                    UserId = user.UserId,
                    Title = "", // invalid
                    Location = "Nowhere",
                    Date = DateTime.Today
                };

                // Act
                var result = await controller.Create(disaster);

                // Assert - should return the same view with the model
                Assert.IsInstanceOfType(result, typeof(ViewResult));
                var view = (ViewResult)result;
                Assert.IsNotNull(view.Model);
                Assert.IsInstanceOfType(view.Model, typeof(DisasterReport));
                var returned = (DisasterReport)view.Model;
                Assert.AreEqual(disaster.UserId, returned.UserId);

                // Ensure nothing was added to the database
                Assert.AreEqual(0, context.DisasterReports.Count());
            }
        }
    }
}
