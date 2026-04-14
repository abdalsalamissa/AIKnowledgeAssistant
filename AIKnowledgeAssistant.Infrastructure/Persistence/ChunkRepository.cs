using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIKnowledgeAssistant.Application.Abstractions;
using AIKnowledgeAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIKnowledgeAssistant.Infrastructure.Persistence
{
    public class ChunkRepository : IChunkRepository
    {
        private readonly AppDbContext _context;
        public ChunkRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<List<DocumentChunk>> GetChunksByIdsAsync(IEnumerable<Guid> ids)
        {
            return _context.DocumentChunks
                .Where(c => ids.Contains(c.DocumentChunkId))
                .ToListAsync();
        }
    }
}
