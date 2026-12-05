using TallerMecanicoWeb.Repositories;
using TallerMecanicoWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Agregar servicios al contenedor MVC
builder.Services.AddControllersWithViews();

// Inyección de dependencias (Repositorios y Servicios)
builder.Services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();

var app = builder.Build();

// Configurar el pipeline de solicitudes HTTP
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
	name: "default",
	pattern: "{controller=Mantenimientos}/{action=Index}/{id?}");

app.Run();