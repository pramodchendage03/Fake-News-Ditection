var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

var app = builder.Build();

app.UseDeveloperExceptionPage(); // IMPORTANT

app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();

app.Run();
