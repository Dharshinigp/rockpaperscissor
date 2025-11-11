using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using RockPaperScissorsApp.Models;
using Microsoft.Extensions.Options;

namespace RockPaperScissorsApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IMongoCollection<User> _users;

        public AccountController(IMongoClient client, IOptions<MongoDBSettings> settings)
        {
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _users = database.GetCollection<User>("Users");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username && u.Password == password).FirstOrDefault();

            if (user == null)
            {
                ViewBag.Error = "Invalid credentials";
                return View();
            }

            HttpContext.Session.SetString("Username", user.Username);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(string username, string password)
        {
            var existingUser = _users.Find(u => u.Username == username).FirstOrDefault();
            if (existingUser != null)
            {
                ViewBag.Error = "Username already exists";
                return View();
            }

            _users.InsertOne(new User { Username = username, Password = password });
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
