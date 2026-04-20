using Microsoft.AspNetCore.Mvc;

namespace ITMCollege.Controllers
{
    /// <summary>Displays contact information for all ITM College branches.</summary>
    public class ContactController : Controller
    {
        /// <summary>Renders the contact page with branch addresses and maps.</summary>
        public IActionResult Index() => View();
    }
}
