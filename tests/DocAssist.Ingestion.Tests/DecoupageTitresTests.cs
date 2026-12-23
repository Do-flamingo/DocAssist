using System;
using System.Collections.Generic;
using System.Text;

namespace DocAssist.Ingestion.Tests
{
    public class DecoupageTitresTests
    {
        private static PageDoc Page(string texte)
        => new("workloads/pods/_index.md", "Pods", null, "concept",
               "https://kubernetes.io/docs/concepts/workloads/pods/", texte);


        private const string TroisSections = "Intro.\n\n## A\nTexte A.\n\n### B\nTexte B.";

        [Fact]
        public void Coupe_avant_chaque_titre_de_niveau_2_ou_3()
        => Assert.Equal(
            ["Pods › Introduction", "Pods › A", "Pods › B"],
            DecoupageTitres.Decouper(Page(TroisSections)).Select(m => m.Titre));

        [Fact]
        public void Le_texte_du_morceau_commence_par_son_titre()
        => Assert.Equal(
            "Pods › A\n\nTexte A.",
            DecoupageTitres.Decouper(Page(TroisSections))[1].Texte);

        [Fact]
        public void Les_titres_de_niveau_1_et_4_ne_coupent_pas()
        => Assert.Equal(
            ["Pods › Introduction"],
            DecoupageTitres.Decouper(Page("# Grand titre\nTexte.\n#### Petit\nSuite.")).Select(m => m.Titre));

        [Fact]
        public void Un_titre_dans_un_bloc_de_code_ne_coupe_pas()
        => Assert.Equal(
            ["Pods › Introduction", "Pods › Vrai"],
            DecoupageTitres.Decouper(Page("Avant.\n```yaml\n## pas un titre\n```\nAprès.\n## Vrai\nOk."))
                .Select(m => m.Titre));

        [Fact]
        public void Une_section_vide_est_ignoree()
        => Assert.Equal(
            ["Pods › B"],
            DecoupageTitres.Decouper(Page("## A\n## B\nTexte B.")).Select(m => m.Titre));

        [Fact]
        public void Une_section_trop_longue_est_redecoupee_avec_le_meme_titre()
            => Assert.Equal(
                ["Pods › A\n\na b c d", "Pods › A\n\nc d e f", "Pods › A\n\ne f g h"],
                DecoupageTitres.Decouper(Page("## A\na b c d e f g h"), 8, 4).Select(m => m.Texte));

        [Fact]
        public void Chaque_morceau_a_son_index_et_les_metadonnees_de_la_page()
        {
            List<Morceau> morceaux = DecoupageTitres.Decouper(Page(TroisSections));

            Assert.Equal([0, 1, 2], morceaux.Select(m => m.Index));
            Assert.All(morceaux, m =>
            {
                Assert.Equal("workloads/pods/_index.md", m.Source);
                Assert.Equal("https://kubernetes.io/docs/concepts/workloads/pods/", m.Url);
            });
        }
    }
}
