using _2_maf_workflow.Infrastructure;
using _2_maf_workflow.Interfaces;
using _2_maf_workflow.Services;
using _2_maf_workflow.Workflow;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();

builder.Services.AddTransient<IEmailService, EmailService>();

builder.Services.AddScoped<ResumeTriageOrchestrator>();

builder.Services.AddHostedService<ResumeProcessingWorker>();

builder.Services.AddHttpClient<ResumeClassifierAgent>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
