using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AIKnowledgeAssistant.Domain.Entities;

namespace AIKnowledgeAssistant.Application.Abstractions
{
    public interface IChunkRepository
    {
        Task<List<DocumentChunk>> GetChunksByIdsAsync(IEnumerable<Guid> ids);
    }
}
