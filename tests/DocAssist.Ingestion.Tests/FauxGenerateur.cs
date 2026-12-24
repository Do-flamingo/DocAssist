using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace DocAssist.Ingestion.Tests
{
    public class FauxGenerateur : IEmbeddingGenerator<string, Embedding<float>>
    {
        public List<int> TaillesDesLots { get; } = [];

        public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(
            IEnumerable<string> values,
            EmbeddingGenerationOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            List<string> textes = values.ToList();
            TaillesDesLots.Add(textes.Count);

            var vecteurs = new GeneratedEmbeddings<Embedding<float>>(
                textes.Select(t => new Embedding<float>(new float[] { t.Length })))
            {
                Usage = new UsageDetails { InputTokenCount = textes.Count * 10 }
            };
            return Task.FromResult(vecteurs);
        }

        public object? GetService(Type serviceType, object? serviceKey = null) => null;
        public void Dispose() { }
    }
}
