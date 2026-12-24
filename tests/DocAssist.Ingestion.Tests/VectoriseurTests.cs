namespace DocAssist.Ingestion.Tests
{
    public class VectoriseurTests
    {
        // 5 morceaux de 1, 2, 3, 4 et 5 caractères
        private static List<Morceau> Morceaux(int nombre) => Enumerable.Range(1, nombre)
            .Select(i => new Morceau("a.md", "Pods › A", "https://x", i - 1, new string('x', i)))
            .ToList();

        [Fact]
        public async Task Envoie_les_morceaux_par_lots()
        {
            var faux = new FauxGenerateur();
            await Vectoriseur.VectoriserAsync(Morceaux(5), faux, tailleLot: 2);
            Assert.Equal(new[] { 2, 2, 1 }, faux.TaillesDesLots);
        }

        [Fact]
        public async Task Chaque_morceau_garde_son_propre_vecteur()
        {
            var (resultat, _) = await Vectoriseur.VectoriserAsync(Morceaux(5), new FauxGenerateur(), tailleLot: 2);
            Assert.Equal(new[] { 1f, 2f, 3f, 4f, 5f }, resultat.Select(m => m.Vecteur[0]));
        }

        [Fact]
        public async Task Additionne_les_tokens_de_tous_les_lots()
        {
            var (_, tokens) = await Vectoriseur.VectoriserAsync(Morceaux(5), new FauxGenerateur(), tailleLot: 2);
            Assert.Equal(50, tokens);
        }
    }
}
