var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return "Hello from Kubernetes!";
});

app.MapGet("/hello", () =>
{
    return new
    {
        Message = "Hello from Kubernetes!",
        Time = DateTime.UtcNow,
        Machine = Environment.MachineName
    };
});

app.Run();