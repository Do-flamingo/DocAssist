namespace DocAssist.Ingestion
{
    public static class DecoupageTaille
    {
        private static readonly char[] Separateurs = [' ', '\n'];

        public static List<Morceau> Decouper(PageDoc page, int taille = 2000, int chevauchement = 500)
        {
            if (chevauchement < 0 || chevauchement >= taille)
                throw new ArgumentException("Il faut 0 ≤ chevauchement < taille.");

            string texte = page.Texte;
            List<Morceau> morceaux = [];
            int debut = 0;

            while (debut < texte.Length)
            {
                int fin = Math.Min(debut + taille, texte.Length);

                // Ne pas couper un mot : reculer jusqu'au dernier séparateur
                if (fin < texte.Length)
                {
                    int separateur = texte.LastIndexOfAny(Separateurs, fin, fin - debut);
                    if (separateur > debut)
                        fin = separateur;
                }

                string contenu = texte[debut..fin].Trim();
                if (contenu.Length > 0)
                    morceaux.Add(new Morceau(page.Chemin, page.Titre, page.Url, morceaux.Count, contenu));

                if (fin >= texte.Length)
                    break;

                // Reculer du chevauchement, en avançant toujours d'au moins un caractère
                int suivant = Math.Max(fin - chevauchement, debut + 1);
                // Ne pas commencer au milieu d'un mot
                while (suivant < fin && !char.IsWhiteSpace(texte[suivant - 1]))
                    suivant++;
                debut = suivant;
            }

            return morceaux;
        }
    }
}
