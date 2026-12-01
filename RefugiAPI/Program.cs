using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RefugiAPI.Data;
using RefugiAPI.Models;
using RefugiAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<RefugiContext>(o =>
    o.UseSqlite(builder.Configuration .GetConnectionString("Refugi")) .UseLazyLoadingProxies());

builder.Services.AddControllers().AddJsonOptions(o =>
{
    var j = o.JsonSerializerOptions;
    j.ReferenceHandler = ReferenceHandler.IgnoreCycles; // sense bucles
    j.Converters.Add(new JsonStringEnumConverter()); // "GOS", no 0
    j.PropertyNamingPolicy = null; // "Nom", com al model
    // [JsonIgnore] també amb lazy loading: es copia tal qual
    j.TypeInfoResolver = new DefaultJsonTypeInfoResolver
    {
        Modifiers =
        {
            t =>
            {
                foreach (var p in t.Properties.ToList())
                    if (p.AttributeProvider is MemberInfo m
                        && Attribute.IsDefined(m, typeof(JsonIgnoreAttribute), true))
                        t.Properties.Remove(p);
            }
        }
    };
});

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<AnimalService>();   // un per servei (bloc 2)
builder.Services.AddScoped<AdoptantService>(); 

// Text de la URL -> enum

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
app.UseSwagger();
app.UseAuthorization();
app.UseHttpsRedirection();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "v1"));  // /swagger 
}
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RefugiContext>();
    context.Database.EnsureCreated();     // si la BD ja existeix, no la toca
}
app.Run();