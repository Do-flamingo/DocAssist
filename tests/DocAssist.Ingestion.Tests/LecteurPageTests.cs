using System;
using System.Collections.Generic;
using System.Text;

namespace DocAssist.Ingestion.Tests
{
    public class LecteurPageTests
    {
        private const string PageExemple = """
        ---
        title: Pods
        description: Pods are the smallest deployable units.
        content_type: concept
        weight: 10
        ---
        <!-- overview -->
        A Pod is a group of {{< glossary_tooltip text="containers" term_id="container" >}}.
        """;

        [Fact]
        public void Lire_extrait_le_titre()
        => Assert.Equal("Pods", LecteurPage.Lire("workloads/pods/_index.md", PageExemple).Titre);

        [Fact]
        public void Lire_extrait_la_description_et_le_type()
        {
            PageDoc page = LecteurPage.Lire("workloads/pods/_index.md", PageExemple);
            Assert.Equal("Pods are the smallest deployable units.", page.Description);
            Assert.Equal("concept", page.TypeContenu);
        }

        [Fact]
        public void Lire_retire_le_front_matter_et_nettoie_le_texte()
            => Assert.Equal("A Pod is a group of containers.",
                LecteurPage.Lire("workloads/pods/_index.md", PageExemple).Texte);

        [Theory]
        [InlineData("workloads/pods/_index.md", "https://kubernetes.io/docs/concepts/workloads/pods/")]
        [InlineData("workloads/controllers/deployment.md", "https://kubernetes.io/docs/concepts/workloads/controllers/deployment/")]
        public void Lire_calcule_l_url_publique(string chemin, string urlAttendue)
            => Assert.Equal(urlAttendue, LecteurPage.Lire(chemin, PageExemple).Url);

        [Fact]
        public void Lire_page_sans_front_matter_utilise_le_chemin_comme_titre()
        {
            PageDoc page = LecteurPage.Lire("divers/page.md", "Juste du texte.");
            Assert.Equal("divers/page.md", page.Titre);
            Assert.Null(page.Description);
            Assert.Equal("Juste du texte.", page.Texte);
        }
    }
}