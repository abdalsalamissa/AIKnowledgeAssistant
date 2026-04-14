using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Infrastructure.Persistence
{
    public class ChunkEmbedding
    {
        public Guid ChunkId { get; set; }
        public string VectorJson { get; set; } = string.Empty;
    }
}
