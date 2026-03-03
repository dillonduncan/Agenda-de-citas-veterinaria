using Microsoft.EntityFrameworkCore;
using Veterinaria.BLL.Service.ClasesService;
using Veterinaria.BLL.Service.InterfacesService;
using Veterinaria.DAL.DataContext;
using Veterinaria.DAL.Repositories;
using Veterinaria.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CitasVeterinariaContext>(opc =>
{
    opc.UseSqlServer(builder.Configuration.GetConnectionString("cadenaSQL"));
});

builder.Services.AddScoped<IGenericRepository<Cita>, CitaRepository>();
builder.Services.AddScoped<IGenericRepository<Cliente>, ClienteRepository>();
builder.Services.AddScoped<IGenericRepository<Mascota>, MascotaRepository>();
builder.Services.AddScoped<IGenericRepository<Veterinario>, VeterinarioRepository>();
builder.Services.AddScoped<IGenericRepository<Servicio>, ServicioRepository>();
builder.Services.AddScoped<IGenericRepository<Estado>, EstadoRepository>();

builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<IMascotaService, MascotaService>();
builder.Services.AddScoped<IVeterinarioService,VeterinarioService>();
builder.Services.AddScoped<IServiciosService,ServiciosService>();
builder.Services.AddScoped<IEstadoService,EstadoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Citas}/{action=Index}/{id?}");

app.Run();
