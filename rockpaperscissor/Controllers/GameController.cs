using Microsoft.AspNetCore.Mvc;
using RockPaperScissorsWeb.Data;
using RockPaperScissorsWeb.Models;
using System;

namespace RockPaperScissorsWeb.Controllers
{
    public class GameController : Controller
    {
        private readonly AppDbContext _context;

        public GameController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Play(string playerChoice)
        {
            string[] choices = { "Rock", "Paper", "Scissors" };
            Random rand = new Random();
            string computerChoice = choices[rand.Next(choices.Length)];

            string result = (playerChoice == computerChoice) ? "Draw" :
                ((playerChoice == "Rock" && computerChoice == "Scissors") ||
                 (playerChoice == "Paper" && computerChoice == "Rock") ||
                 (playerChoice == "Scissors" && computerChoice == "Paper")) ? "Win" : "Lose";

            var gameResult = new GameResult
            {
                PlayerChoice = playerChoice,
                ComputerChoice = computerChoice,
                Result = result
            };

            // Save to database
            _context.GameResults.Add(gameResult);
            _context.SaveChanges();

            return Json(gameResult);
        }
    }
}
