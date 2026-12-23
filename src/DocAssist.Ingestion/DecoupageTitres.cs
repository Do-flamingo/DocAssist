using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DocAssist.Ingestion
{
    public static partial class DecoupageTitres
    {
        [GeneratedRegex(@"^#{2,3} (.+)$")]
        private static partial Regex Titre();

        public static List<Morceau> Decouper(PageDoc page, int taille = 2000, int chevauchement = 500)
        {
            List<(string Titre, string Contenu)> sections = [];
            string titreCourant = "Introduction";
            List<string> lignes = [];
            bool dansCode = false;

            foreach (string ligne in page.Texte.Replace("\r\n", "\n").Split('\n'))
            {
                if (ligne.TrimStart().StartsWith("```"))
                    dansCode = !dansCode;

                Match titre = dansCode ? Match.Empty : Titre().Match(ligne);
                if (titre.Success)
                {
                    sections.Add((titreCourant, string.Join('\n', lignes).Trim()));
                    titreCourant = titre.Groups[1].Value.Trim();
                    lignes = [];
                }
                else
                {
                    lignes.Add(ligne);
                }
            }
            sections.Add((titreCourant, string.Join('\n', lignes).Trim()));

            List<Morceau> morceaux = [];
            foreach (var (titreSection, contenu) in sections.Where(s => s.Contenu.Length > 0))
            {
                string titreComplet = $"{page.Titre} › {titreSection}";
                foreach (string texte in DecoupageTaille.DecouperTexte(contenu, taille, chevauchement))
                    morceaux.Add(new Morceau(page.Chemin, titreComplet, page.Url, morceaux.Count,
                        $"{titreComplet}\n\n{texte}"));
            }
            return morceaux;
        }
    }
}
