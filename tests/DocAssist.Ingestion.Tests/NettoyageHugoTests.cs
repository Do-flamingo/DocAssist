namespace DocAssist.Ingestion.Tests
{
    public class NettoyageHugoTests
    {
        [Fact]
        public void NettoyageHugo_avec_texte_garde_le_texte()
        {
            string resultat = NettoyageHugo.Nettoyer("one or more {{< glossary_tooltip text=\"containers\" term_id=\"container\" >}}, with");
            Assert.Equal("one or more containers, with", resultat);
        }

        [Fact]
        public void NettoyageHugo_sans_texte_garde_le_terme_sans_tirets()
        {
            string resultat = NettoyageHugo.Nettoyer("by a {{< glossary_tooltip term_id=\"replica-set\" >}} today");
            Assert.Equal("by a replica set today", resultat);
        }

        [Fact]
        public void NettoyageHugo_retire_les_balises_et_garde_le_contenu()
        {
            string resultat = NettoyageHugo.Nettoyer("{{< note >}}\nInstall a runtime.\n{{< /note >}}");
            Assert.Equal("Install a runtime.", resultat);
        }

        [Fact]
        public void feature_state_retire()
        {
            string resultat = NettoyageHugo.Nettoyer("{{< feature-state state=\"stable\" for_k8s_version=\"v1.25\" >}}");
            Assert.Equal("", resultat);
        }

        [Fact]
        public void shortcut_percent_retire()
        {
            string resultat = NettoyageHugo.Nettoyer("{{% code_sample file=\"pods/simple-pod.yaml\" %}}");
            Assert.Equal("", resultat);
        }

        [Fact]
        public void Commentaire_html_retire()
        {
            string resultat = NettoyageHugo.Nettoyer("<!-- body -->\nSuite");
            Assert.Equal("Suite", resultat);
        }

        [Fact]
        public void Ligne_vide_de_trop_remplace_par_une()
        {
            string resultat = NettoyageHugo.Nettoyer("A\n\n\n\nB");
            Assert.Equal("A\n\nB", resultat);
        }

        [Fact]
        public void Template_go_dans_un_exemple_de_code_reste_intact()
        {
            string resultat = NettoyageHugo.Nettoyer("kubectl get nodes -o go-template='{{range .items}}'");
            Assert.Equal("kubectl get nodes -o go-template='{{range .items}}'", resultat);
        }

        [Fact]
        public void Attribut_contenant_text_dans_son_nom_n_est_pas_confondu()
            => Assert.Equal("pod",
                NettoyageHugo.Nettoyer("{{< glossary_tooltip context=\"x\" term_id=\"pod\" >}}"));

        [Theory]
        [InlineData("install a [container runtime](/docs/setup/) first", "install a container runtime first")]
        [InlineData("use [`kubectl apply`](/docs/x#apply)", "use `kubectl apply`")]
        [InlineData("the [output](https://x.org/S#Standard_output_(stdout)) stream", "the output stream")]
        [InlineData("![Node level logging](/images/a.png)", "Node level logging")]
        [InlineData("tab[0] et f(x)", "tab[0] et f(x)")]
        public void Un_lien_ou_une_image_garde_seulement_son_texte(string markdown, string attendu)
            => Assert.Equal(attendu, NettoyageHugo.Nettoyer(markdown));

        [Fact]
        public void Les_fins_de_ligne_windows_sont_converties()
            => Assert.Equal("A\nB", NettoyageHugo.Nettoyer("A\r\nB"));
    }
}
