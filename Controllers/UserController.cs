using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SmartEventMVC.Models;

public class UserController : Controller
{
    private readonly HttpClient _httpClient;

    public UserController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7181/api/");
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _httpClient.PostAsJsonAsync("User/register", dto);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Login");

        var error = await response.Content.ReadAsStringAsync();
        ModelState.AddModelError("", error);

        return View(dto);
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        if (!ModelState.IsValid)
            return View(dto);

        var response = await _httpClient.PostAsJsonAsync("User/login", dto);

        if (response.IsSuccessStatusCode)
        {
            var user = await response.Content.ReadFromJsonAsync<User>();

            HttpContext.Session.SetString("UID", user.UserId.ToString());
            HttpContext.Session.SetString("UN", user.Name);
            HttpContext.Session.SetString("UR", user.Role);

            ViewBag.Role = user.Role;
            return RedirectToAction("Index", "Event");
        }

        ModelState.AddModelError("", "Invalid Login");
        return View(dto);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}