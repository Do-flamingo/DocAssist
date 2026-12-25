using Azure.AI.OpenAI;
using Azure.Identity;
using CommunityToolkit.VectorData.InMemory;
using DocAssist.Ingestion;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.VectorData;

const string dossierCorpus = "data/website/content/en/docs/concepts";

string[] pages =
[
    "overview/components.md",
    "overview/working-with-objects/labels.md",
    "overview/working-with-objects/namespaces.md",
    "workloads/pods/_index.md",
    "workloads/pods/pod-lifecycle.md",
    "workloads/pods/init-containers.md",
    "workloads/controllers/deployment.md",
    "workloads/controllers/replicaset.md",
    "workloads/controllers/statefulset.md",
    "workloads/controllers/daemonset.md",
    "workloads/controllers/job.md",
    "workloads/autoscaling/horizontal-pod-autoscale.md",
    "services-networking/service.md",
    "services-networking/ingress.md",
    "services-networking/network-policies.md",
    "storage/volumes.md",
    "storage/persistent-volumes.md",
    "configuration/configmap.md",
    "configuration/secret.md",
    "containers/images.md"
];

if (!Directory.Exists(dossierCorpus))
{
    Console.Error.WriteLine($"Corpus introuvable : {dossierCorpus}. Lance la console depuis la racine du dépôt.");
    Environment.ExitCode = 1;
    return;
}

if (args is ["stats"])
{
    List<PageDoc> docs = Directory
        .EnumerateFiles(dossierCorpus, "*.md", SearchOption.AllDirectories)
        .Select(f => LecteurPage.Lire(
            Path.GetRelativePath(dossierCorpus, f).Replace('\\', '/'), File.ReadAllText(f)))
        .ToList();

    Console.WriteLine($"Pages             : {docs.Count}");
    foreach (var groupe in docs.GroupBy(d => d.TypeContenu ?? "(aucun)"))
        Console.WriteLine($"  {groupe.Key,-10}      : {groupe.Count()}");
    Console.WriteLine($"Sans description  : {docs.Count(d => d.Description is null)}");
    Console.WriteLine($"Balises restantes : {docs.Count(d => d.Texte.Contains("{{<") || d.Texte.Contains("{{%"))}");
    Console.WriteLine($"Caractères        : {docs.Sum(d => (long)d.Texte.Length):N0}");
    return;
}

if (args is ["decoupage", var t, var c])
{
    int taille = int.Parse(t), chevauchement = int.Parse(c);
    List<Morceau> morceaux = Directory
        .EnumerateFiles(dossierCorpus, "*.md", SearchOption.AllDirectories)
        .Select(f => LecteurPage.Lire(Path.GetRelativePath(dossierCorpus, f).Replace('\\', '/'), File.ReadAllText(f)))
        .SelectMany(p => DecoupageTaille.Decouper(p, taille, chevauchement))
        .ToList();

    long caracteres = morceaux.Sum(m => (long)m.Texte.Length);
    Console.WriteLine($"Morceaux          : {morceaux.Count}");
    Console.WriteLine($"Taille moyenne    : {caracteres / morceaux.Count}");
    Console.WriteLine($"Taille maximale   : {morceaux.Max(m => m.Texte.Length)}");
    Console.WriteLine($"Tokens estimés    : {caracteres / 4:N0}");

    Morceau exemple = morceaux.First(m => m.Source == "workloads/pods/_index.md" && m.Index == 1);
    Console.WriteLine($"\nDébut du morceau 1 de la page Pods :\n{exemple.Texte[..300]}");
    return;
}

if (args is ["titres", var tt, var cc])
{
    int taille = int.Parse(tt), chevauchement = int.Parse(cc);
    List<Morceau> morceaux = Directory
        .EnumerateFiles(dossierCorpus, "*.md", SearchOption.AllDirectories)
        .Select(f => LecteurPage.Lire(Path.GetRelativePath(dossierCorpus, f).Replace('\\', '/'), File.ReadAllText(f)))
        .SelectMany(p => DecoupageTitres.Decouper(p, taille, chevauchement))
        .ToList();

    long caracteres = morceaux.Sum(m => (long)m.Texte.Length);
    Console.WriteLine($"Morceaux          : {morceaux.Count}");
    Console.WriteLine($"Morceaux moins de 150 caractères        : {morceaux.Where(m => m.Texte.Length <= 150).Count()}");
    Console.WriteLine($"Taille moyenne    : {caracteres / morceaux.Count}");
    Console.WriteLine($"Taille maximale   : {morceaux.Max(m => m.Texte.Length)}");
    Console.WriteLine($"Tokens estimés    : {caracteres / 4:N0}");

    Morceau exemple = morceaux.First(m => m.Source == "workloads/pods/_index.md" && m.Index == 1);
    Console.WriteLine($"\nDébut du morceau 1 de la page Pods :\n{exemple.Texte[..300]}");
    return;
}

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();
string endpoint = config["AZURE_OPENAI_ENDPOINT"]
    ?? throw new InvalidOperationException("Secret AZURE_OPENAI_ENDPOINT manquant");
string deployment = config["AZURE_OPENAI_EMBEDDING_NAME"]
    ?? throw new InvalidOperationException("Secret AZURE_OPENAI_EMBEDDING_NAME manquant");

IEmbeddingGenerator<string, Embedding<float>> generateur =
    new AzureOpenAIClient(new Uri(endpoint), new AzureCliCredential())
        .GetEmbeddingClient(deployment)
        .AsIEmbeddingGenerator();

// 1. Découper les pages en passages
// 2. Calculer les embeddings par lots et les ranger dans le magasin de vecteurs
const string cheminIndex = "data/index/concepts.json";

if (args is ["indexer", ..])
{
    List<Morceau> morceaux = Directory
        .EnumerateFiles(dossierCorpus, "*.md", SearchOption.AllDirectories)
        .Select(f => LecteurPage.Lire(Path.GetRelativePath(dossierCorpus, f).Replace('\\', '/'), File.ReadAllText(f)))
        .SelectMany(p => DecoupageTitres.Decouper(p))
        .ToList();
    if (args is [_, var limite])
        morceaux = morceaux.Take(int.Parse(limite)).ToList();

    var (vectorises, total) = await Vectoriseur.VectoriserAsync(morceaux, generateur);
    await StockageJson.EcrireAsync(cheminIndex, new IndexLocal(deployment, vectorises));
    Console.WriteLine($"{vectorises.Count} morceaux, {total:N0} tokens, "
        + $"{new FileInfo(cheminIndex).Length / 1_000_000} Mo");
    return;
}

if (!File.Exists(cheminIndex))
{
    Console.Error.WriteLine("Index introuvable : lance d'abord la commande « indexer ».");
    Environment.ExitCode = 1;
    return;
}

IndexLocal index = await StockageJson.LireAsync(cheminIndex);
if (index.Modele != deployment)
    throw new InvalidOperationException($"Index créé avec {index.Modele}, pas avec {deployment} : réindexe.");

Console.WriteLine($"Index : {index.Morceaux.Count} morceaux, modèle {index.Modele}");

var magasin = new InMemoryVectorStore();
VectorStoreCollection<int, Passage> collection = magasin.GetCollection<int, Passage>("passages");
await collection.EnsureCollectionExistsAsync();
await collection.UpsertAsync(index.Morceaux.Select((m, i) => new Passage
{
    Cle = i,
    Source = m.Morceau.Source,
    Titre = m.Morceau.Titre,
    Url = m.Morceau.Url,
    Texte = m.Morceau.Texte,
    Vecteur = m.Vecteur
}));

// 3. Chercher les 3 passages les plus proches de chaque question
while (true)
{
    Console.Write("\nQuestion (vide pour quitter) : ");
    string? question = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(question))
        break;

    ReadOnlyMemory<float> vecteurQuestion = await generateur.GenerateVectorAsync(question);
    await foreach (VectorSearchResult<Passage> resultat in collection.SearchAsync(vecteurQuestion, top: 3))
    {
        string apercu = resultat.Record.Texte.ReplaceLineEndings(" ");
        if (apercu.Length > 160)
            apercu = apercu[..160] + "…";

        Console.WriteLine($"  {resultat.Score:F3}  {resultat.Record.Source} › {resultat.Record.Titre}");
        Console.WriteLine($"         {apercu}");
    }
}