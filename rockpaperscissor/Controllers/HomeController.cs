using Microsoft.AspNetCore.Mvc;

namespace RockPaperScissorsApp.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
                return RedirectToAction("Login", "Account");

            // Initialize scores if not set
            if (HttpContext.Session.GetInt32("PlayerScore") == null)
                HttpContext.Session.SetInt32("PlayerScore", 0);
            if (HttpContext.Session.GetInt32("ComputerScore") == null)
                HttpContext.Session.SetInt32("ComputerScore", 0);

            return View();
        }

        [HttpPost]
        public IActionResult Play(string playerChoice)
        {
            string[] choices = { "Rock", "Paper", "Scissors" };
            Random rnd = new Random();
            string computerChoice = choices[rnd.Next(3)];

            int playerScore = HttpContext.Session.GetInt32("PlayerScore") ?? 0;
            int computerScore = HttpContext.Session.GetInt32("ComputerScore") ?? 0;

            string result = "";

            if (playerChoice == computerChoice)
                result = "Draw!";
            else if ((playerChoice == "Rock" && computerChoice == "Scissors") ||
                     (playerChoice == "Paper" && computerChoice == "Rock") ||
                     (playerChoice == "Scissors" && computerChoice == "Paper"))
            {
                result = "You Win!";
                playerScore++;
            }
            else
            {
                result = "You Lose!";
                computerScore++;
            }

            // Update session scores
            HttpContext.Session.SetInt32("PlayerScore", playerScore);
            HttpContext.Session.SetInt32("ComputerScore", computerScore);

            ViewBag.PlayerChoice = playerChoice;
            ViewBag.ComputerChoice = computerChoice;
            ViewBag.Result = result;
            ViewBag.PlayerScore = playerScore;
            ViewBag.ComputerScore = computerScore;

            return View("Index");
        }
    }
}
