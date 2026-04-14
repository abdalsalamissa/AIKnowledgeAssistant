using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Domain.Entities
{
    public class DocumentChunk
    {
        public Guid DocumentChunkId { get; private set; }
        public Guid DocumentId { get; private set; }
        public string Content { get; private set; }

        private DocumentChunk() { }

        public DocumentChunk(Guid documentId, string content)
        {
            DocumentChunkId = Guid.NewGuid();
            DocumentId = documentId;
            Content = content;
        }
    }
}
