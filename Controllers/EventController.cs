using Microsoft.AspNetCore.Mvc;
using SmartEventMVC.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class EventController : Controller
{
    private readonly HttpClient _httpClient;

    public EventController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7181/api/");
    }

    private bool IsAdmin()
    {
        var role = HttpContext.Session.GetString("UR");
        return role != null && role.ToLower() == "admin";
    }


    public async Task<IActionResult> AdminDisplay()
    {
        var response = await _httpClient.GetAsync("Display");

        if (response.IsSuccessStatusCode)
        {
            var data = await response.Content.ReadFromJsonAsync<Admin>();

            return View(data); // ✅ pass model
        }

        return View(null);
    }
    public async Task<IActionResult> Index()
    {
        if (HttpContext.Session.GetString("UID") == null)
            return RedirectToAction("Login", "User");

        var res = await _httpClient.GetAsync("Events");
        var events = await res.Content.ReadFromJsonAsync<List<Event>>();

        return View(events);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!IsAdmin())
            return RedirectToAction("Index");

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Event ev)
    {
        var response = await _httpClient.PostAsJsonAsync("Events", ev);

        if (response.IsSuccessStatusCode)
            return RedirectToAction("Index");

        return View(ev);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var res = await _httpClient.GetAsync($"Events/{id}");
        var ev = await res.Content.ReadFromJsonAsync<Event>();
        return View(ev);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Event ev)
    {
        await _httpClient.PutAsJsonAsync($"Events/{ev.EventId}", ev);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var res = await _httpClient.GetAsync($"Events/{id}");
        var ev = await res.Content.ReadFromJsonAsync<Event>();
        return View(ev);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(int id)
    {
        await _httpClient.DeleteAsync($"Events/{id}");
        return RedirectToAction("Index");
    }
}