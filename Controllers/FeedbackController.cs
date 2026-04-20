using ITMCollege.Data;
using ITMCollege.Models;
using ITMCollege.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ITMCollege.Controllers
{
    /// <summary>Handles the public feedback form submissions.</summary>
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _db;
        public FeedbackController(ApplicationDbContext db) { _db = db; }

        /// <summary>Displays the feedback form.</summary>
        public IActionResult Index() => View(new FeedbackViewModel());

        /// <summary>Saves submitted feedback and shows a thank-you message.</summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(FeedbackViewModel model)
        {
            if (!ModelState.IsValid) return View("Index", model);

            _db.Feedbacks.Add(new Feedback
            {
                Name        = model.Name,
                Email       = model.Email,
                Message     = model.Message,
                SubmittedAt = DateTime.Now
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Thank you for your feedback! We appreciate you taking the time to share your thoughts.";
            return RedirectToAction("Index");
        }
    }
}
