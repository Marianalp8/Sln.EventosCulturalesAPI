using EventosCulturalesAPI.Interfaces;
using ServiciosEventosCulturalesAPI.Interfaces;
using ServiciosEventosCulturalesAPI.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEvento, EventoServicio>();

builder.Services.AddScoped<IUsuario, UsuarioServicio>();

builder.Services.AddScoped<IReserva, ReservaServicio>();

builder.Services.AddScoped<IEntrada, EntradaServicio>();

builder.Services.AddScoped<IOrganizador, OrganizadorServicio>();

builder.Services.AddScoped<IMunicipio, MunicipioServicio>();

builder.Services.AddScoped<INotificacion, NotificacionServicio>();

builder.Services.AddScoped<IReporte, ReporteServicio>();

var app = builder.Build();

app.UseDefaultFiles();

app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();