using System.Text.Json;

namespace DocAssist.Ingestion
{
    public static class StockageJson
    {
        // StockageJson
        public static async Task EcrireAsync(string chemin, IndexLocal index)
        {
            if (Path.GetDirectoryName(chemin) is { Length: > 0 } dossier)
                Directory.CreateDirectory(dossier);
            await using FileStream flux = File.Create(chemin);
            await JsonSerializer.SerializeAsync(flux, index);
        }

        public static async Task<IndexLocal> LireAsync(string chemin)
        {
            await using FileStream flux = File.OpenRead(chemin);
            return await JsonSerializer.DeserializeAsync<IndexLocal>(flux)
                ?? throw new InvalidDataException($"Index vide : {chemin}");
        }
    }
}
