namespace DocAssist.Ingestion;

public record PageDoc(
    string Chemin,
    string Titre,
    string? Description,
    string? TypeContenu,
    string Url,
    string Texte);