
using Chatbot.Interfaces;
using Chatbot.Models;
using Chatbot.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<OpenAIOptions>(builder.Configuration.GetSection("OpenAI"));

// Services
builder.Services.AddSingleton<IOpenAIClient, OpenAIClient>();
builder.Services.AddSingleton<IChunker, SimpleChunker>();
builder.Services.AddSingleton<IEmbeddingService, EmbeddingService>();
builder.Services.AddSingleton<IAnswerService, AnswerService>();
builder.Services.AddSingleton<IKnowledgeIndex, InMemoryKnowledgeIndex>();
builder.Services.AddSingleton<IRetriever, Retriever>();

// Hosted service to build the in-memory index at startup
builder.Services.AddHostedService<IndexBuildHostedService>();

var app = builder.Build();

//app.UseSwagger();
//app.UseSwaggerUI();

app.UseDefaultFiles();  // looks for wwwroot/index.html
app.UseStaticFiles();   // serves files inside wwwroot


app.MapControllers();
app.Run();
