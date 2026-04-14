using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Domain.Entities
{
    public class Document
    {
        public Guid DocumentId { get; set; }
        public string FileName { get; set; }
        public DateTime UploadedAt { get; set; }

        private readonly List<DocumentChunk> _chunks = new();
        public IReadOnlyCollection<DocumentChunk> Chunks => _chunks;

        private Document() { }

        public Document(string fileName)
        {
            DocumentId = Guid.NewGuid();
            FileName = fileName;
            UploadedAt = DateTime.UtcNow;
        }

        public void AddChunk(DocumentChunk chunk)
        {
            _chunks.Add(chunk);
        }
    }
}
