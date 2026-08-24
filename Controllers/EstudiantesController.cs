using Microsoft.AspNetCore.Mvc;
using Parcial1.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Parcial1.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly HttpClient _httpClient;

        public EstudiantesController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();

            _httpClient.BaseAddress =
                new Uri("https://servicio-empleados.onrender.com/");
        }

        // =====================================================
        // OBTENER TOKEN
        // =====================================================
        private async Task<string?> ObtenerToken()
        {
            var datosLogin = new
            {
                usuario = "admin",
                password = "UmgDemo2026"
            };

            var respuesta = await _httpClient.PostAsJsonAsync(
                "auth/login",
                datosLogin
            );

            if (!respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            var contenido = await respuesta.Content.ReadAsStringAsync();

            using var json = JsonDocument.Parse(contenido);

            return json.RootElement
                .GetProperty("token")
                .GetString();
        }

        // =====================================================
        // MOSTRAR FORMULARIO
        // =====================================================
        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }

        // =====================================================
        // REGISTRAR ESTUDIANTE - POST
        // =====================================================
        [HttpPost]
        public async Task<IActionResult> Registrar(Estudiante estudiante)
        {
            if (!ModelState.IsValid)
            {
                return View(estudiante);
            }

            try
            {
                // Obtener token
                var token = await ObtenerToken();

                if (string.IsNullOrEmpty(token))
                {
                    TempData["Error"] =
                        "No se pudo obtener el token de acceso.";

                    return View(estudiante);
                }

                // Agregar Bearer Token
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        token
                    );

                // Enviar estudiante
                var respuesta =
                    await _httpClient.PostAsJsonAsync(
                        "estudiantes",
                        estudiante
                    );

                if (respuesta.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] =
                        "Estudiante registrado correctamente.";

                    return RedirectToAction("Registrar");
                }

                var detalle =
                    await respuesta.Content.ReadAsStringAsync();

                TempData["Error"] =
                    "No se pudo registrar el estudiante. " + detalle;
            }
            catch (Exception ex)
            {
                TempData["Error"] =
                    "Error al conectar con el servicio: " + ex.Message;
            }

            return View(estudiante);
        }

        // =====================================================
        // CONSULTAR ESTUDIANTES - GET
        // =====================================================
        [HttpGet]
        public async Task<IActionResult> Consultar()
        {
            try
            {
                // Obtener token
                var token = await ObtenerToken();

                if (string.IsNullOrEmpty(token))
                {
                    TempData["ErrorConsulta"] =
                        "No se pudo obtener el token de acceso.";

                    return View(new List<Estudiante>());
                }

                // Agregar Bearer Token
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer",
                        token
                    );

                // Consultar API
                var respuesta =
                    await _httpClient.GetAsync(
                        "estudiantes/ALL"
                    );

                if (respuesta.IsSuccessStatusCode)
                {
                    var estudiantes =
                        await respuesta.Content
                            .ReadFromJsonAsync<List<Estudiante>>();

                    return View(
                        estudiantes ?? new List<Estudiante>()
                    );
                }

                var detalle =
                    await respuesta.Content.ReadAsStringAsync();

                TempData["ErrorConsulta"] =
                    "No se pudieron consultar los estudiantes. " +
                    detalle;
            }
            catch (Exception ex)
            {
                TempData["ErrorConsulta"] =
                    "Error al conectar con el servicio: " +
                    ex.Message;
            }

            return View(new List<Estudiante>());
        }
    }
}