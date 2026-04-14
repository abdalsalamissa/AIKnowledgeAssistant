using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using AIKnowledgeAssistant.Application.Abstractions;
using AIKnowledgeAssistant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace AIKnowledgeAssistant.Infrastructure.Vector
{
    public class SqliteVectorStore : IVectorStore
    {
        private readonly AppDbContext _context;
        public SqliteVectorStore(AppDbContext context)
        {
            _context = context;
        }

        public async Task StoreAsync(Guid chunkId, float[] vector)
        {
            var embedding = new ChunkEmbedding
            {
                ChunkId = chunkId,
                VectorJson = JsonSerializer.Serialize(vector)
            };
            _context.ChunkEmbeddings.Add(embedding);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Guid>> SearchSimilarAsync(float[] vector, int topK)
        {
            var embeddings = await _context.ChunkEmbeddings.ToListAsync();
            var similarities = embeddings.Select(e =>
            {
                var storedVector = JsonSerializer.Deserialize<float[]>(e.VectorJson);
                var similarity = CosineSimilarity(vector, storedVector);
                return new { e.ChunkId, Similarity = similarity };
            })
            .OrderByDescending(x => x.Similarity)
            .Take(topK)
            .Select(x => x.ChunkId)
            .ToList();
            return similarities;
        }

        private static float CosineSimilarity(float[] v1, float[] v2)
        {
            float dot = 0f;
            float mag1 = 0f;
            float mag2 = 0f;

            for (int i = 0; i < v1.Length; i++)
            {
                dot += v1[i] * v2[i];
                mag1 += v1[i] * v1[i];
                mag2 += v2[i] * v2[i];
            }

            return dot / ((float)(Math.Sqrt(mag1) * Math.Sqrt(mag2)) + 1e-6f);
        }
    }
}
