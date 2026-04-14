using AIKnowledgeAssistant.Application.Abstractions;
using AIKnowledgeAssistant.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Application.Services
{
    public class DocumentIngestionService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly IChunkRepository _chunkRepository;
        private readonly IDocumentRepository _documentRepository;

        public DocumentIngestionService(
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            IChunkRepository chunkRepository,
            IDocumentRepository documentRepository)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _chunkRepository = chunkRepository;
            _documentRepository = documentRepository;
        }

        public async Task IngestAsync(string title, string content)
        {
            // 1️ Create document
            var document = new Document(title);
            await _documentRepository.AddAsync(document);

            // 2️ Split into chunks
            var chunks = SplitIntoChunks(content, 500);

            foreach (var chunkText in chunks)
            {
                var chunk = new DocumentChunk(document.DocumentId, chunkText);
                await _documentRepository.AddChunkAsync(chunk);

                // 3️ Generate embedding
                var embedding = await _embeddingService.GenerateEmbeddingAsync(chunkText);

                // 4️ Store vector
                await _vectorStore.StoreAsync(chunk.DocumentChunkId, embedding);
            }
        }

        private static List<string> SplitIntoChunks(string text, int maxLength)
        {
            var chunks = new List<string>();

            for (int i = 0; i < text.Length; i += maxLength)
            {
                var length = Math.Min(maxLength, text.Length - i);
                chunks.Add(text.Substring(i, length));
            }

            return chunks;
        }
    }
}
