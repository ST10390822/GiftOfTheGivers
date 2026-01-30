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
    public class VolunteerFunctionTest
    {
        private static DbContextOptions<WebAppDbContext> CreateNewContextOptions()
        {
            // Use a unique in-memory database for each test
            return new DbContextOptionsBuilder<WebAppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [TestMethod]
        public async Task Create_Post_ValidModel_AddsVolunteerAndRedirectsToIndex()
        {
            var options = CreateNewContextOptions();

            // Arrange - create context and add a user for FK
            using (var context = new WebAppDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Test",
                    LastName = "User",
                    EmailAddress = "test@example.com",
                    PasswordHash = "fakehash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var controller = new VolunteersController(context);

                var volunteer = new Volunteer
                {
                    UserId = user.UserId
                };

                // Act
                var result = await controller.Create(volunteer);

                // Assert - redirected to Index
                Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
                var redirect = (RedirectToActionResult)result;
                Assert.AreEqual("Index", redirect.ActionName);

                // Assert - volunteer saved
                var saved = context.Volunteers.SingleOrDefault();
                Assert.IsNotNull(saved);
                Assert.AreEqual(user.UserId, saved.UserId);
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
                    FirstName = "Test",
                    LastName = "User",
                    EmailAddress = "test2@example.com",
                    PasswordHash = "fakehash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var controller = new VolunteersController(context);

                // Force invalid model state
                controller.ModelState.AddModelError("UserId", "Required");

                var volunteer = new Volunteer
                {
                    UserId = user.UserId
                };

                // Act
                var result = await controller.Create(volunteer);

                // Assert - should return the same view with the model
                Assert.IsInstanceOfType(result, typeof(ViewResult));
                var view = (ViewResult)result;
                Assert.IsNotNull(view.Model);
                Assert.IsInstanceOfType(view.Model, typeof(Volunteer));
                var returned = (Volunteer)view.Model;
                Assert.AreEqual(volunteer.UserId, returned.UserId);

                // Ensure nothing was added to the database
                Assert.AreEqual(0, context.Volunteers.Count());
            }
        }

        // ----- Delete tests below -----

        [TestMethod]
        public async Task Delete_Get_NullId_ReturnsNotFound()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                var controller = new VolunteersController(context);

                // Act
                var result = await controller.Delete(null);

                // Assert
                Assert.IsInstanceOfType(result, typeof(NotFoundResult));
            }
        }

        [TestMethod]
        public async Task Delete_Get_NotFound_ReturnsNotFound()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                // No volunteers in DB
                var controller = new VolunteersController(context);

                // Act
                var result = await controller.Delete(123); // arbitrary id

                // Assert
                Assert.IsInstanceOfType(result, typeof(NotFoundResult));
            }
        }

        [TestMethod]
        public async Task Delete_Get_Found_ReturnsViewWithVolunteer()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                // Arrange: add user and volunteer
                var user = new User
                {
                    FirstName = "Del",
                    LastName = "User",
                    EmailAddress = "del@example.com",
                    PasswordHash = "hash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var volunteer = new Volunteer
                {
                    UserId = user.UserId
                };
                context.Volunteers.Add(volunteer);
                await context.SaveChangesAsync();

                var controller = new VolunteersController(context);

                // Act
                var result = await controller.Delete(volunteer.VolunteerId);

                // Assert
                Assert.IsInstanceOfType(result, typeof(ViewResult));
                var view = (ViewResult)result;
                Assert.IsNotNull(view.Model);
                Assert.IsInstanceOfType(view.Model, typeof(Volunteer));
                var model = (Volunteer)view.Model;
                Assert.AreEqual(volunteer.VolunteerId, model.VolunteerId);
                Assert.AreEqual(volunteer.UserId, model.UserId);
            }
        }

        [TestMethod]
        public async Task DeleteConfirmed_RemovesVolunteerAndRedirectsToIndex()
        {
            var options = CreateNewContextOptions();

            using (var context = new WebAppDbContext(options))
            {
                // Arrange: add user and volunteer
                var user = new User
                {
                    FirstName = "Rm",
                    LastName = "User",
                    EmailAddress = "rm@example.com",
                    PasswordHash = "hash"
                };
                context.Users.Add(user);
                await context.SaveChangesAsync();

                var volunteer = new Volunteer
                {
                    UserId = user.UserId
                };
                context.Volunteers.Add(volunteer);
                await context.SaveChangesAsync();

                var controller = new VolunteersController(context);

                // Act
                var result = await controller.DeleteConfirmed(volunteer.VolunteerId);

                // Assert redirect
                Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
                var redirect = (RedirectToActionResult)result;
                Assert.AreEqual("Index", redirect.ActionName);

                // Assert removed from DB
                Assert.AreEqual(0, context.Volunteers.Count());
            }
        }
    }
}
