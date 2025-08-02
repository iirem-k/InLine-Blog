var builder = WebApplication.CreateBuilder(args);

// Razor Pages ve Controller desteði ekleniyor
builder.Services.AddRazorPages();

// DbContext ve diðer servisler burada eklenmeli
builder.Services.AddDbContext<BlogDbContext>();

var app = builder.Build();


app.Run();

