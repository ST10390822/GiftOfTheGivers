using GiftOfTheGivers.Controllers;
using GiftOfTheGivers.Data;
using GiftOfTheGivers.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace TestProjectWebApp
{
    [TestClass]
    public class DonationControllerCreateTests
    {
        private DonationsController _controller;
        private WebAppDbContext _context;          // ← corrected

        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<WebAppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new WebAppDbContext(options);

            // Seed test users (adjust table name if different)
            _context.Users.AddRange(
                new User {  EmailAddress = "test1@example.com", FirstName = "test1",LastName="",PasswordHash="" },
                new User {  EmailAddress = "test2@example.com", FirstName = "test2", LastName = "", PasswordHash = "" }
            );
            _context.SaveChanges();

            _controller = new DonationsController(_context);
        }

        [TestCleanup]
        public void Cleanup()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [TestMethod]
        public async Task Create_ValidDonation_RedirectsToIndex()
        {
            var donation = new Donation
            {
                UserId = 1,
                Date = DateTime.Today,
                Amount = 750.00m,
                Type = "Cash"
            };

            var result = await _controller.Create(donation) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual(nameof(DonationsController.Index), result.ActionName);

            var saved = await _context.Donations.FirstOrDefaultAsync();
            Assert.IsNotNull(saved);
            Assert.AreEqual(750.00m, saved.Amount);
        }

        // ────────────────────────────────────────────────
        // 2. Invalid model → should return view with same model
        // ────────────────────────────────────────────────
        [TestMethod]
        public async Task Create_InvalidModel_ReturnsViewWithModel()
        {
            // Arrange
            var donation = new Donation
            {
                UserId = 1,
                Date = DateTime.Now.Date,
                Amount = -100m,           // invalid: negative amount
                Type = "Cash"
            };

            _controller.ModelState.AddModelError("Amount", "Amount must be positive.");

            // Act
            var result = await _controller.Create(donation) as ViewResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(donation, result.Model);

            var viewData = _controller.ViewData["UserId"] as SelectList;
            Assert.IsNotNull(viewData);
            Assert.AreEqual(1, donation.UserId);
        }

        // ────────────────────────────────────────────────
        // 3. Missing / empty required fields → ModelState invalid
        // ────────────────────────────────────────────────
        [TestMethod]
        public async Task Create_MissingRequiredFields_ReturnsView()
        {
            // Arrange
            var donation = new Donation
            {
                UserId = 1,           // required
                Date = default,        // required in most cases
                Amount = 0,            // usually invalid
                Type = ""            // required
            };

            // Act
            var result = await _controller.Create(donation) as ViewResult;

            // Assert
            
            Assert.IsFalse(_controller.ModelState.IsValid);
            Assert.IsTrue(_controller.ModelState.ContainsKey("UserId"));
            Assert.IsTrue(_controller.ModelState.ContainsKey("Type"));
        }

        // ────────────────────────────────────────────────
        // 4. Invalid UserId (not in database) → still saves (if no FK check)
        //    or fails validation depending on your model configuration
        // ────────────────────────────────────────────────
        [TestMethod]
        public async Task Create_InvalidUserId_SavesIfNoValidation()
        {
            // Arrange
            var donation = new Donation
            {
                UserId = 0,
                Date = DateTime.Now.Date,
                Amount = 250.00m,
                Type = "Food"
            };

            // Act
            var result = await _controller.Create(donation) as RedirectToActionResult;

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(nameof(DonationsController.Index), result.ActionName);

            // Note: If you have [ForeignKey] + validation in model or DbContext,
            // this would fail. Here we assume no automatic validation.
        }

        // ────────────────────────────────────────────────
        // 5. ViewData["UserId"] is populated correctly
        // ────────────────────────────────────────────────
        [TestMethod]
        public async Task Create_Get_ReturnsViewWithUserSelectList()
        {
            // Act (simulate GET request)
            var result = _controller.Create() as ViewResult;

            // Assert
            Assert.IsNotNull(result);

            var selectList = result.ViewData["UserId"] as SelectList;
            Assert.IsNotNull(selectList);
            Assert.AreEqual(2, selectList.Count()); // we seeded 2 users
            Assert.AreEqual("EmailAddress", selectList.DataValueField);
        }
    }
}
