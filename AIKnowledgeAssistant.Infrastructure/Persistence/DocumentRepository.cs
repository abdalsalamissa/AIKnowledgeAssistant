using AIKnowledgeAssistant.Application.Abstractions;
using AIKnowledgeAssistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Infrastructure.Persistence
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly AppDbContext _context;

        public DocumentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Document document)
        {
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
        }

        public async Task AddChunkAsync(DocumentChunk chunk)
        {
            _context.DocumentChunks.Add(chunk);
            await _context.SaveChangesAsync();
        }
    }
}
