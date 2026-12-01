using MidiMusicTheoryAnalyzer.Api.Infrastructure;
using MidiMusicTheoryAnalyzer.Api.Midi;
using MidiMusicTheoryAnalyzer.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<UploadExceptionHandler>();

builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection(UploadOptions.SectionName));
builder.Services.AddScoped<UploadSizeLimitFilter>();

builder.Services.AddSingleton<MidiParser>();
builder.Services.AddSingleton<UploadExtractor>();
builder.Services.AddSingleton<IDemoFileProvider, EmbeddedDemoFileProvider>();
builder.Services.AddSingleton<MidiUploadReader>();
builder.Services.AddSingleton<CounterpointAnalyzer>();
builder.Services.AddSingleton<CounterpointSummaryBuilder>();
builder.Services.AddSingleton<CounterpointService>();
builder.Services.AddSingleton<DissonanceAnalyzer>();
builder.Services.AddSingleton<DissonanceSummaryBuilder>();
builder.Services.AddSingleton<DissonanceService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.MapFallback("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
