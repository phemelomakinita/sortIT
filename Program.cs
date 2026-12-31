using Microsoft.EntityFrameworkCore;
using sortIT.Data;
using sortIT.Services;
using sortIT.Configuration;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<GroqOptions>(builder.Configuration.GetSection("Groq"));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<INoteService, NoteService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAIProcessingService, GroqProcessingService>();
builder.Services.AddScoped<ISummaryService, SummaryService>();
builder.Services.AddScoped<INoteProcessingService, NoteProcessingService>();
builder.Services.AddScoped<IDueDateParser, DueDateParser>();


builder.Services.AddDbContext<ApplicationDbContext>(options =>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
