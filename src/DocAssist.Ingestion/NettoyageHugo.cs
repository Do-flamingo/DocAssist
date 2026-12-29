using System.Text.RegularExpressions;

namespace DocAssist.Ingestion
{
    public class NettoyageHugo
    {
        public static string Nettoyer(string texte)
        {
            texte = texte.Replace("\r\n", "\n");

            // ① Infobulle avec texte : on garde le texte
            texte = Regex.Replace(texte,
                @"\{\{<\s*glossary_tooltip[^>]*?\stext=""([^""]*)""[^>]*>\}\}", "$1");

            // ② Infobulle sans texte : on garde le terme, tirets remplacés par des espaces
            texte = Regex.Replace(texte,
                @"\{\{<\s*glossary_tooltip[^>]*?\sterm_id=""([^""]*)""[^>]*>\}\}",
                m => m.Groups[1].Value.Replace('-', ' '));

            // ③ Toutes les autres balises : retirées
            texte = Regex.Replace(texte, @"\{\{[<%].*?[%>]\}\}", "", RegexOptions.Singleline);

            // ④ Commentaires HTML : retirés
            texte = Regex.Replace(texte, @"<!--.*?-->", "", RegexOptions.Singleline);
            texte = Regex.Replace(texte, @"!?\[([^\]]+)\]\((?:[^()]|\([^()]*\))*\)", "$1");
            texte = Regex.Replace(texte, @"\n{3,}", "\n\n");

            // ⑤ Trois sauts de ligne ou plus → un seul saut de ligne vide
            texte = Regex.Replace(texte, @"(\r?\n){3,}", "\n\n");

            return texte.Trim();
        }
    }
}
