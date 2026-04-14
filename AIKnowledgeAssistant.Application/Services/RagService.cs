using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AIKnowledgeAssistant.Application.Abstractions;
using Microsoft.EntityFrameworkCore;


namespace AIKnowledgeAssistant.Application.Services
{
    public class RagService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IVectorStore _vectorStore;
        private readonly IChunkRepository _chunkRepository;
        private readonly ILLMService _llmService;

        public RagService(
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            IChunkRepository chunkRepository,
            ILLMService llmService)
        {
            _embeddingService = embeddingService;
            _vectorStore = vectorStore;
            _chunkRepository = chunkRepository;
            _llmService = llmService;
        }

        public async Task<string> AskAsync(string question)
        {
            // 1️ Embed question
            var questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(question);

            // 2️ Get similar chunk IDs
            var similarChunkIds = await _vectorStore.SearchSimilarAsync(questionEmbedding, 3);

            // 3️ Fetch chunk content via repository
            var chunks = await _chunkRepository.GetChunksByIdsAsync(similarChunkIds);

            var contextText = string.Join("\n\n", chunks.Select(c => c.Content));

            // 4️ Build prompt
            var prompt = $"""
                You are an AI assistant.
                Answer the question using ONLY the provided context.
                If the answer is not in the context, say you don't know.

                Context:
                {contextText}

                Question:
                {question}
                """;

            // 5️ Call Gemini
            var answer = await _llmService.GenerateResponseAsync(prompt);

            return answer;
        }
    }
}
