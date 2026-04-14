using System;
using AIKnowledgeAssistant.Application.Abstractions;
using AIKnowledgeAssistant.Infrastructure.Persistence;
using AIKnowledgeAssistant.Infrastructure.Vector;
using Microsoft.EntityFrameworkCore;
using AIKnowledgeAssistant.Infrastructure.AI;
using AIKnowledgeAssistant.Application.Services;



namespace AIKnowledgeAssistant.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Database
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite("Data Source=AIKnowledgeAssistant.db"));

            // Controllers
            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Vector Store
            builder.Services.AddScoped<IVectorStore, SqliteVectorStore>();

            // HTTP Client
            builder.Services.AddHttpClient();

            // AI Services
            builder.Services.AddScoped<IEmbeddingService, GeminiEmbeddingService>();
            builder.Services.AddScoped<ILLMService, GeminiLLMService>();

            // RAG Service
            builder.Services.AddScoped<RagService>();
            builder.Services.AddScoped<IChunkRepository, ChunkRepository>();

            // Document Service
            builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
            builder.Services.AddScoped<DocumentIngestionService>();

            // Angular SPA
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyHeader()
                              .AllowAnyMethod();
                    });
            });


            var app = builder.Build();

            


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.UseCors("AllowAngular");
            app.MapControllers();

            app.Run();
        }
    }
}
