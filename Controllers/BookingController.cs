using Microsoft.AspNetCore.Mvc;
using SmartEventMVC.Models;
using System.Net.Http.Json;

public class BookingController : Controller
{
    private readonly HttpClient _httpClient;

    public BookingController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7181/api/");
    }

    // ✅ INDEX (ONLY ONE)
    public async Task<IActionResult> Index()
    {
        var uid = HttpContext.Session.GetString("UID");

        List<Booking> data = new List<Booking>();

        if (!string.IsNullOrEmpty(uid))
        {
            var response = await _httpClient.GetAsync($"Booking/user/{uid}");

            if (response.IsSuccessStatusCode)
            {
                data = await response.Content.ReadFromJsonAsync<List<Booking>>();
            }
        }

        return View(data);
    }

    // ✅ CREATE GET
    [HttpGet]
    public IActionResult Create(int id)
    {
        return View(new Booking { EventId = id });
    }

    // ✅ CREATE POST
    [HttpPost]
    public async Task<IActionResult> Create(Booking dto)
    {
        var uid = HttpContext.Session.GetString("UID");

        if (uid == null)
        {
            return RedirectToAction("Login", "Account");
        }

        dto.UserId = Convert.ToInt32(uid);

        var response = await _httpClient.PostAsJsonAsync("Booking", dto);

        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction("Index");
        }

        ViewBag.Error = await response.Content.ReadAsStringAsync();
        return View(dto);
    }

    // ✅ DELETE
    public async Task<IActionResult> Delete(int id)
    {
        await _httpClient.DeleteAsync($"Booking/{id}");
        return RedirectToAction("Index");
    }
}