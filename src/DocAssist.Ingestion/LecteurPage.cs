// LecteurPage.cs
using System.Text.RegularExpressions;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace DocAssist.Ingestion;

public static class LecteurPage
{
    private const string UrlBase = "https://kubernetes.io/docs/concepts/";

    private static readonly IDeserializer Yaml = new DeserializerBuilder()
        .WithNamingConvention(UnderscoredNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    public static PageDoc Lire(string chemin, string markdown)
    {
        Match m = Regex.Match(markdown, @"^---\r?\n(.*?)\r?\n---\r?\n(.*)$", RegexOptions.Singleline);
        EnTete enTete = m.Success ? Yaml.Deserialize<EnTete>(m.Groups[1].Value) ?? new EnTete() : new EnTete();
        string corps = m.Success ? m.Groups[2].Value : markdown;

        return new PageDoc(
            chemin,
            enTete.Title ?? chemin,
            enTete.Description?.Trim(),
            enTete.ContentType,
            UrlPublique(chemin),
            NettoyageHugo.Nettoyer(corps));
    }

    private static string UrlPublique(string chemin)
    {
        string sansExtension = chemin[..^".md".Length];
        if (sansExtension.EndsWith("_index"))
            sansExtension = sansExtension[..^"_index".Length];
        return UrlBase + sansExtension.TrimEnd('/') + "/";
    }

    internal sealed class EnTete
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? ContentType { get; set; }
    }
}