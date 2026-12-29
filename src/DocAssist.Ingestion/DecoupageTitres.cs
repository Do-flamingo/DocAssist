using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DocAssist.Ingestion
{
    public static partial class DecoupageTitres
    {
        [GeneratedRegex(@"^#{2,3} (?<titre>.+?)(?:\s*\{#(?<ancre>[^}\s]+)\})?\s*$")]
        private static partial Regex Titre();

        public static List<Morceau> Decouper(PageDoc page, int taille = 2000, int chevauchement = 500)
        {
            List<(string Titre, string Url, string Contenu)> sections = [];
            string titreCourant = "Introduction";
            string urlCourante = page.Url;
            List<string> lignes = [];
            bool dansCode = false;

            foreach (string ligne in page.Texte.Split('\n'))
            {
                if (ligne.TrimStart().StartsWith("```"))
                    dansCode = !dansCode;

                Match titre = dansCode ? Match.Empty : Titre().Match(ligne);
                if (titre.Success)
                {
                    sections.Add((titreCourant, urlCourante, string.Join('\n', lignes).Trim()));
                    titreCourant = titre.Groups["titre"].Value;
                    Group ancre = titre.Groups["ancre"];
                    urlCourante = ancre.Success ? $"{page.Url}#{ancre.Value}" : page.Url;
                    lignes = [];
                }
                else
                {
                    lignes.Add(ligne);
                }
            }
            sections.Add((titreCourant, urlCourante, string.Join('\n', lignes).Trim()));

            List<Morceau> morceaux = [];
            foreach (var (titreSection, url, contenu) in sections.Where(s => s.Contenu.Length > 0))
            {
                string titreComplet = $"{page.Titre} › {titreSection}";
                foreach (string texte in DecoupageTaille.DecouperTexte(contenu, taille, chevauchement))
                    morceaux.Add(new Morceau(page.Chemin, titreComplet, url, morceaux.Count,
                        $"{titreComplet}\n\n{texte}"));
            }
            return morceaux;
        }
    }
}
