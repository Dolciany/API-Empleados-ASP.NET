var builder = WebApplication.CreateBuilder(args);

// Agrega soporte para Controllers + Views
builder.Services.AddControllersWithViews();

// Agrega HttpClient para consumir la API externa
builder.Services.AddHttpClient();

var app = builder.Build();

// Configuración de errores
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Redirección HTTPS
app.UseHttpsRedirection();

// Permite usar archivos estáticos: CSS, JS, imágenes, etc.
app.UseStaticFiles();

app.UseRouting();

// Autorización
app.UseAuthorization();

// Ruta principal del proyecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Estudiantes}/{action=Registrar}/{id?}");

app.Run();