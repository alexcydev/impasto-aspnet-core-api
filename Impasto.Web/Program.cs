using Impasto.Web.Filtros;
using Impasto.Web.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(opciones =>
{
    opciones.Filters.Add<FiltroSesion>();
    opciones.Filters.Add<FiltroExcepciones>();

});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opciones =>
{
    opciones.IdleTimeout = TimeSpan.FromMinutes(60);
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.IsEssential = true;
});

var urlApi = builder.Configuration["ApiImpasto:UrlBase"]
    ?? throw new InvalidOperationException("Falta la configuración ApiImpasto:UrlBase.");

builder.Services.AddHttpClient<IServicioAutenticacion, ServicioAutenticacion>(cliente =>
{
    cliente.BaseAddress = new Uri(urlApi);
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ManejadorToken>();

builder.Services.AddHttpClient<IServicioProductos, ServicioProductos>(cliente =>
{
    cliente.BaseAddress = new Uri(urlApi);
})
.AddHttpMessageHandler<ManejadorToken>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession(); //    

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}") // 
    .WithStaticAssets();


app.Run();
