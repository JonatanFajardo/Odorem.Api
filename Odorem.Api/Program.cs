using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Odorem.Api;
using Odorem.Api.Feature;
using Odorem.Api.Feature.Auth;
using Odorem.Api.Helpers.FileFtp;
using Odorem.Api.Odorem;

var builder = WebApplication.CreateBuilder(args);
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
// Add services to the container.
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("ODOREM");
builder.Services.AddDbContext<DB_OdoremContext>(options => options.UseSqlServer(connectionString,
     options => options.EnableRetryOnFailure()));
//builder.Services.AddAutoMapper(typeof(MapProfile));

builder.Services.AddScoped<ProductosServices>();
builder.Services.AddTransient<LogninService>();
builder.Services.AddTransient<MarcasService>();
builder.Services.AddTransient<FaqServices>();
builder.Services.AddTransient<NoticiasFraganciasServices>();
builder.Services.AddTransient<IFileFtp, FileFtpWebRequest>();

// Auto Mapper Configurations
var mapperConfig = new MapperConfiguration(mc =>
{
    mc.AddProfile(new MapProfile());
});
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
//builder.Services.AddDbContext<LogisticDbContext>(o => o.UseSqlServer(
//                builder._Configuration.GetConnectionStringFromENV("LOGISTIC")

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(MyAllowSpecificOrigins);

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();