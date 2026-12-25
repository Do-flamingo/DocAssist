using Microsoft.Extensions.AI;

namespace DocAssist.Ingestion
{
    public static class Vectoriseur
    {
        public static async Task<(List<MorceauVectorise> Morceaux, long Tokens)> VectoriserAsync(
            IReadOnlyList<Morceau> morceaux, IEmbeddingGenerator<string, Embedding<float>> generateur, int tailleLot = 100)
        {
            List<MorceauVectorise> resultat = [];
            long tokens = 0;

            foreach (Morceau[] lot in morceaux.Chunk(tailleLot))
            {
                var vecteurs = await generateur.GenerateAsync(lot.Select(m => m.Texte));
                for (int i = 0; i < lot.Length; i++)
                    resultat.Add(new MorceauVectorise(lot[i], vecteurs[i].Vector.ToArray()));
                tokens += vecteurs.Usage?.InputTokenCount ?? 0;
            }
            return (resultat, tokens);
        }
    }
}
