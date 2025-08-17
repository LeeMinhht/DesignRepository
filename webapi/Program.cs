using webapi.Context;
using Microsoft.EntityFrameworkCore;
using webapi.Service;
using Microsoft.Extensions.FileProviders;
using webapi.Utills;
using webapi.Logging;
using webapi.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//Logger
Log.Logger = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.File("log/logger.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();


//Create Database
builder.Services.AddDbContext<MyDBContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultSQLConnection")).UseLoggerFactory(LoggerFactory.Create(builder => builder.AddFilter((category, level) => false)));
});




// Add services to the container.

//cấu hình Cross Origin
builder.Services.AddCors(option =>
{
    option.AddPolicy(name: "MyAllowSpecificOrigins",
        policy =>
        {
            policy
            //.AllowAnyOrigin()
            .WithOrigins("https://localhost:3000")
            .AllowAnyMethod()
            .AllowAnyHeader();
        });
});


//Add DI
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped(typeof(ICrudAppService<,,,>), typeof(CrudAppService<,,,>));

builder.Services.AddScoped<INewRepository, NewsRepository>();
builder.Services.AddScoped<INewService, NewService>();

builder.Services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();

builder.Services.AddScoped<IImageGalleryRepository, ImageGalleryRepositoty>();
builder.Services.AddScoped<IImageGalleryService, ImageGalleryService>();

builder.Services.AddScoped<IVideoGalleryRepository, VideoGalleryRepository>();
builder.Services.AddScoped<IVideoGalleryService, VideoGalleryService>();

builder.Services.AddScoped<IDocumentGalleryRepository, DocumentGalleryRepository>();
builder.Services.AddScoped<IDocumentGalleryService, DocumentGalleryService>();

builder.Services.AddScoped<IQuickLinkRepository, QuickLinkRepository>();
builder.Services.AddScoped<IQuickLinkService, QuickLinkService>();

builder.Services.AddScoped<IHowDoIRepository, HowDoIRepository>();
builder.Services.AddScoped<IHowDoIService, HowDoIService>();

builder.Services.AddScoped<IGalleryItemRepository, GalleryItemRepository>();
builder.Services.AddScoped<IGalleryItemService, GalleryItemService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();





//Inject Logger
builder.Services.AddSingleton<ILogging, Logging>();

//Add Automaper
builder.Services.AddAutoMapper(typeof(Program));
/*builder.Services.AddAutoMapper(typeof(ApplicationMapper).Assembly);*/

//Inject DateOnly
builder.Services.AddControllers().AddJsonOptions(options =>
{
    /*options.JsonSerializerOptions.Converters.Add(new DateOnlyJsonConverter());
    options.JsonSerializerOptions.Converters.Add(new TimeOnlyJsonConverter());*/
}); ;

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseFileServer(new FileServerOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Upload")),
    RequestPath = "/Upload",
    EnableDefaultFiles = true
});


app.UseHttpsRedirection();

app.UseCors("MyAllowSpecificOrigins");

app.UseAuthorization();

app.MapControllers();

app.Run();
