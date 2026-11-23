namespace DocAssist.Ingestion.Tests;

public class DecoupageTailleTests
{
    private static PageDoc Page(string texte)
        => new("workloads/pods/_index.md", "Pods", null, "concept",
               "https://kubernetes.io/docs/concepts/workloads/pods/", texte);

    [Fact]
    public void Texte_court_donne_un_seul_morceau()
        => Assert.Equal(["court"], DecoupageTaille.Decouper(Page("court"), 100, 10).Select(m => m.Texte));

    [Fact]
    public void Texte_vide_ne_donne_aucun_morceau()
        => Assert.Empty(DecoupageTaille.Decouper(Page(""), 100, 10));

    [Fact]
    public void Fenetre_glissante_avec_chevauchement()
        => Assert.Equal(
            ["a b c d", "c d e f", "e f g h", "g h i j"],
            DecoupageTaille.Decouper(Page("a b c d e f g h i j"), 8, 4).Select(m => m.Texte));

    [Fact]
    public void Ne_coupe_jamais_un_mot()
        => Assert.Equal(
            ["un deux trois quatre", "quatre cinq six sept", "six sept huit neuf", "neuf dix"],
            DecoupageTaille.Decouper(Page("un deux trois quatre cinq six sept huit neuf dix"), 20, 8)
                .Select(m => m.Texte));

    // ── Les 3 tests manquants ──

    [Fact]
    public void Aucun_morceau_ne_depasse_la_taille()
    {
        string texteLong = string.Join(" ", Enumerable.Range(1, 200).Select(i => $"mot{i}"));

        List<Morceau> morceaux = DecoupageTaille.Decouper(Page(texteLong), 50, 10);

        Assert.True(morceaux.Count > 1);
        Assert.All(morceaux, m => Assert.True(m.Texte.Length <= 50, $"Morceau de {m.Texte.Length} caractères"));
    }

    [Fact]
    public void Chaque_morceau_garde_les_metadonnees_de_la_page_et_son_index()
    {
        List<Morceau> morceaux = DecoupageTaille.Decouper(Page("a b c d e f g h"), 8, 4);

        Assert.Equal([0, 1, 2], morceaux.Select(m => m.Index));
        Assert.All(morceaux, m =>
        {
            Assert.Equal("workloads/pods/_index.md", m.Source);
            Assert.Equal("Pods", m.Titre);
            Assert.Equal("https://kubernetes.io/docs/concepts/workloads/pods/", m.Url);
        });
    }

    [Theory]
    [InlineData(100, 100)]
    [InlineData(100, 150)]
    [InlineData(100, -1)]
    public void Parametres_invalides_levent_une_exception(int taille, int chevauchement)
        => Assert.Throws<ArgumentException>(() => DecoupageTaille.Decouper(Page("texte"), taille, chevauchement));
}