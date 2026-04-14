using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AIKnowledgeAssistant.Domain.Entities;

namespace AIKnowledgeAssistant.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Document> Documents => Set<Document>();
        public DbSet<DocumentChunk> DocumentChunks => Set<DocumentChunk>();

        public DbSet<ChunkEmbedding> ChunkEmbeddings => Set<ChunkEmbedding>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Document>()
                .HasMany(d => d.Chunks)
                .WithOne()
                .HasForeignKey(c => c.DocumentId);

            modelBuilder.Entity<ChunkEmbedding>()
                .HasKey(e => e.ChunkId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
