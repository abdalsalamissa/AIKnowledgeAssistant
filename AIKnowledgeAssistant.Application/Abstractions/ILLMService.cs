using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIKnowledgeAssistant.Application.Abstractions
{
    public interface ILLMService
    {
        Task<string> GenerateResponseAsync(string prompt);
    }
}
