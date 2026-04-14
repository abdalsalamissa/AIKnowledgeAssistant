using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Application.Abstractions
{
    public interface IVectorStore
    {
        Task StoreAsync(Guid chunkId, float[] vector);
        Task<List<Guid>> SearchSimilarAsync(float[] vector, int topK);
    }
}
