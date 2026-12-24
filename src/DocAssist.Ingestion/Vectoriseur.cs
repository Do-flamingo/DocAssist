using Microsoft.Extensions.AI;

namespace DocAssist.Ingestion
{
    public static class Vectoriseur
    {
        public static Task<(List<MorceauVectorise> Morceaux, long Tokens)> VectoriserAsync(
            IReadOnlyList<Morceau> morceaux, IEmbeddingGenerator<string, Embedding<float>> generateur, int tailleLot = 100) 
                => throw new NotImplementedException();
    }
}
