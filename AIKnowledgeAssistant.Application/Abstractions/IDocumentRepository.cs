using AIKnowledgeAssistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Application.Abstractions
{
    public interface IDocumentRepository
    {
        Task AddAsync(Document document);
        Task AddChunkAsync(DocumentChunk chunk);
    }
}
