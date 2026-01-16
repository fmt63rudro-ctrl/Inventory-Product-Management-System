using System.Linq;
using System.Web.Mvc;
using INVENTORY.Models;

public class AuthController : Controller
{
    InventoryEntities db = new InventoryEntities();

    // Login Page
    [HttpGet]
    public ActionResult Login()
    {
        return View();
    }

    // Login POST
    [HttpPost]
    public ActionResult Login(string username, string password)
    {
        var user = db.Users.FirstOrDefault(x => x.Username == username && x.Password == password);

        if (user != null)
        {
            Session["UserId"] = user.UserId;
            Session["Username"] = user.Username;
            return RedirectToAction("Index", "Dashboard"); // আপনার Dashboard Controller
        }

        ViewBag.Error = "Invalid username or password!";
        return View();
    }

    // Logout
    public ActionResult Logout()
    {
        Session.Clear();
        return RedirectToAction("Login");
    }
}
