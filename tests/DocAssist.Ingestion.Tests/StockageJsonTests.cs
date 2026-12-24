namespace DocAssist.Ingestion.Tests
{
    public class StockageJsonTests
    {
        [Fact]
        public async Task Relit_exactement_ce_qui_a_ete_ecrit()
        {
            string chemin = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString(), "index.json");
            var morceau = new Morceau("pods.md", "Pods › Déploiement", "https://x", 3, "Texte « accentué »\n\"b\"");
            float[] vecteur = [0.1f, -0.25f, 1e-7f];

            await StockageJson.EcrireAsync(chemin, new IndexLocal("mon-modele", [new(morceau, vecteur)]));
            IndexLocal relu = await StockageJson.LireAsync(chemin);

            Assert.Equal("mon-modele", relu.Modele);
            Assert.Equal(morceau, relu.Morceaux[0].Morceau);
            Assert.Equal(vecteur, relu.Morceaux[0].Vecteur);
        }
    }
}
