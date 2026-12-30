# Journal DocAssist

## S4 · Séance 5 (bonus) — mar. 29 déc. 2026
**Fait**
- `NettoyageHugo` : CRLF → \n, liens et images réduits à leur texte
- `DecoupageTitres` : l'ancre {#…} quitte le titre et passe dans l'URL de la section
- Nouveaux tests commités rouges (28 déc.), puis implémentation (29 déc.)
- `titres` affiche aussi les liens restants et les titres avec ancre
- `AGENTS.md` : commandes gratuites et commandes payantes séparées
- Corpus réindexé en entier (30 déc.)
- Elasticsearch installé en local (préparation de S5)
**Mesures** (titres 2000 500)
| | Avant (séance 3) | Après | Écart |
| Morceaux | 2 328 | 2 262 | − 66 |
| Taille moyenne | 1 056 | 983 | − 7 % |
| Taille max | 2 147 | 2 150 | ≈ stable |
| Tokens estimés | ≈ 615 000 | 556 355 | − 9,5 % |
| Morceaux < 150 car. | 60 | 73 | + 13 |
| Liens restants | non mesuré | 0 | |
| Titres avec ancre | non mesuré | 0 | |
- Index : 2 262 morceaux, 490 174 tokens réels, 46 Mo, ≈ 1 centime
- Mon estimation (caractères / 4) est trop haute : en réalité ≈ 4,5 caractères par token

| Question | Avant (séance 4) | Après |
| pods c'est quoi | 0,580 · Resource sharing | … |
| c'est quoi un pods | 0,628 · Introduction | … |
| le couscous c'est quoi | 0,187 · Sidecar container helper | … |
**Lu**
- AI Engineering : ch. 3 (embeddings, p. 134-136), ch. 6 (RAG, p. 253-273)
- Contextual Retrieval (Anthropic) → dans DocAssist, le titre « Page › Section »
  joue déjà ce rôle de contexte, en plus simple
**Appris**
- La qualité de la recherche dépend d'abord de l'index, donc du nettoyage
- Le texte d'un lien porte le sens ; son URL est du bruit pour le vecteur
- L'ancre est inutile dans le titre, mais précieuse dans l'URL (citation précise)
- Nettoyage modifié = index à refaire
- Nettoyer raccourcit les morceaux : il y a donc un peu plus de sections minuscules
- Regex : (?<nom>…) groupe nommé, (?:…) groupe non capturant
**Bloqué / résolu**
- Mesures perdues au redémarrage du PC → les noter tout de suite dans le journal
**À finir**
- `Program.cs` : afficher `Url` au lieu de `Source` dans les résultats
- `NettoyageHugo` : supprimer la dernière regex, en double
- `AGENTS.md` : supprimer l'ancienne ligne `stats`
**À faire plus tard**
- Sections minuscules (73) : les fusionner ? À juger en phase 3, avec des mesures
**Questions de contrôle** (de tête)
1. Pourquoi garder le texte d'un lien et jeter son URL : …
2. Pourquoi déplacer l'ancre dans l'URL : …
3. Pourquoi réindexer après un changement de nettoyage : …
**Prochaine séance**
- S5 · Séance 1 : Elasticsearch, mapping dense_vector et recherche kNN

## S4 · Séance 4 — ven. 25 déc. 2026
**Fait**
- `Vectoriseur` : embeddings par lots de 100, avec total des tokens
- `StockageJson` : écrit et relit l'index (modèle + morceaux + vecteurs)
- 4 tests avec un faux générateur, sans Azure, commités rouges avec les stubs
- Commande `indexer [limite]` ; la recherche lit data/index/concepts.json
- YamlDotNet 18.1.0 → 18.1.2 (faille NU1903)
**Mesures**
- Index complet : … morceaux, … tokens, … Mo
| Question | 1er résultat | Score |
| pods c'est quoi (index partiel) | Controllers › Design | 0,230 |
| pods c'est quoi (index complet) | Pods › Resource sharing | 0,580 |
| c'est quoi un pods | Pods › Introduction | 0,628 |
| le couscous c'est quoi | Configuration › Sidecar container helper | 0,187 |
**Bloqué / résolu**
- Résultats hors sujet : l'index ne contenait qu'une partie du corpus.
  Cause : … → réindexation complète
**Appris**
- Indexer une fois, chercher autant qu'on veut
- Même modèle pour les morceaux et la question
- La recherche ne trouve que ce qui est dans l'index, et renvoie toujours quelque chose
- La formulation de la question change le classement
- Un record compare ses tableaux par référence
**À faire plus tard**
- Nettoyer les liens Markdown et les CRLF, puis réindexer
- Sections minuscules : une phrase seule peut arriver en tête
**Questions de contrôle** (de tête)
1. Pourquoi séparer l'indexation de la recherche : …
2. Pourquoi enregistrer le nom du modèle : …
3. Pourquoi un faux générateur, et que prouve-t-il : …
**Prochaine séance**
- S5 · Séance 1 : Elasticsearch

## S4 · Séance 3 — mer. 23 déc. 2026
**Fait**
- Refactoring : `DecoupageTaille.DecouperTexte` (texte → chaînes), 9 tests restés verts sans modification
- `DecoupageTitres.Decouper` : coupe aux ## et ###, ignore # / #### et les blocs de code,
  titre « Page › Section », texte préfixé par le titre, sections longues redécoupées
- 7 tests, commités rouges avec le stub et le refactoring, puis verts
- Commande `titres <taille> <chevauchement>` (sans Azure)
**Mesures** (corpus commit …)
| Taille fixe 2000/500 | … morceaux | moy … | max … | ≈ … tokens |
| Par titres 2000/500 | 2 328 morceaux | moy 1 056 | max 2 147 | ≈ 615 000 tokens | 60 < 150 car. |
- Morceau 1 de Pods : commence par « Pods › What is a Pod? »
**Conclusion**
- Je garde … pour la séance 4, parce que …
**Appris**
- Couper aux titres suit le sens de la doc ; la taille fixe reste le filet pour les sections longues
- Le morceau porte son titre : meilleur vecteur, citation précise plus tard
- Un ## dans un bloc de code n'est pas un titre
- Refactoring = structure modifiée, comportement identique : les tests existants le prouvent
- Titre ≠ Texte : vérifier quel champ un test compare ; une donnée de test ne doit pas
  ressembler au résultat attendu
**À faire plus tard**
- Nettoyer les liens Markdown : garder le texte, retirer l'URL (+ test)
- Sections minuscules (60) : les fusionner avec la suivante ?
**Questions de contrôle** (de tête)
1. Pourquoi couper aux titres, et pourquoi garder la taille fixe : …
2. Pourquoi ajouter le titre au début du texte : …
3. Pourquoi un ## dans un bloc de code ne coupe pas : …
**Prochaine séance**
- S4 · Séance 4 : embeddings des morceaux et stockage en JSON

## S4 · Séance 2 — lun. 23 nov. 2026
**Fait**
- `Morceau` (source, titre, URL, index, texte) et `DecoupageTaille.Decouper` (fenêtre glissante)
- 9 tests : texte court, vide, fenêtre glissante, mots entiers, taille max (propriété),
  métadonnées et index, paramètres invalides ([Theory])
- Tests rouges commités à part, puis l'implémentation
- Commande `decoupage <taille> <chevauchement>` dans DocAssist.Recherche (sans Azure)
**Mesures** (corpus commit …)
| Réglage | Morceaux | Taille max | Tokens estimés |
| 2000 / 0 | … | … | … |
| 2000 / 500 | … | … | … |
| 1000 / 250 | … | … | … |
- Début du morceau 1 de la page Pods : …
**Appris**
- Découper : limite du modèle (8 191 tokens), vecteur précis, contexte suffisant
- Départ recommandé : 512 tokens (≈ 2 000 caractères), chevauchement 25 % ; à mesurer
- Le chevauchement évite de couper une idée en deux, coûte ≈ +30 % de tokens
- Ne jamais couper un mot ; la boucle doit toujours avancer (au moins début + 1)
- Taille fixe = ignore la structure : un morceau peut perdre son titre
- Tests : fonction d'aide, Assert.Equal sur la liste entière, Assert.All (propriété),
  vérifier qu'il y a quelque chose à vérifier (Count > 1)
**Bloqué / résolu**
- …
**À finir**
- Commit de tests rouges : y inclure le record et le stub, pour qu'il compile seul
**Questions de contrôle** (de tête)
1. Pourquoi découper les pages : …
2. Rôle et coût du chevauchement : …
3. Principal défaut de la taille fixe : …
**Prochaine séance**
- S4 · Séance 3 : découpage par titres Markdown, comparé à la taille fixe

## S4 · Séance 1 — ven. 20 → dim. 22 nov. 2026
**Fait**
- Bibliothèque `src/DocAssist.Ingestion` + `tests/DocAssist.Ingestion.Tests` (14 tests)
- `PageDoc` (chemin, titre, description, type, URL, texte)
- `NettoyageHugo` (regex) : infobulles → leur mot, autres balises et commentaires retirés,
  lignes vides réduites
- `LecteurPage` : front matter lu avec YamlDotNet, URL publique, texte nettoyé
- Commande `stats` dans DocAssist.Recherche (sans appel à Azure)
- Version sans regex écrite et comparée : même résultat sur les 187 pages
**Chiffres**
- stats : … pages, … concept, … sans type, … sans description, … balises restantes
**Appris**
- RAG = chercher, enrichir le prompt, générer ; avant : l'ingestion (lire, nettoyer, découper,
  vectoriser, stocker)
- Nettoyer ≠ supprimer : une balise peut contenir un mot de la phrase
- Regex : `.*` glouton / `.*?` paresseux ; `( … )` capture, `$1` recopie, `m => …` transforme ;
  `(?= … )` regarde devant ; Multiline (^ $ par ligne) ≠ Singleline (. accepte \n) ;
  `@"…"` avec `""` pour un guillemet ; [GeneratedRegex] vérifie le motif à la compilation
- Un nom d'attribut se cherche précédé d'un espace (`\stext=`), sinon il est trouvé dans `context=`
- Le vrai corpus révèle des cas que les tests n'avaient pas prévus → chaque cas devient un test
- Un test contient la vraie donnée (`\n`), jamais sa description ; une classe de tests est `public`
**Bloqué / résolu**
- Tests 3, 6, 7 écrits avec la description au lieu de la donnée → corrigés
- Attribut après un saut de ligne (pod-security-admission.md) → géré, test ajouté
**À finir**
- AGENTS.md : DocAssist.Ingestion, ses tests, la commande `stats`
**Questions de contrôle** (de tête)
1. Les 3 étapes du RAG, et ce que fait l'ingestion avant : …
2. Pourquoi remplacer glossary_tooltip par son texte : …
3. À quoi serviront le titre et l'URL : …

## S3 · Séance 4 — dim. 15 nov. 2026
**Fait**
- Corpus : clone partiel de kubernetes/website dans `data/website/` (dossier concepts, ignoré par Git)
  Commit du corpus : … (`git -C data/website rev-parse --short HEAD`)
- `Passage.cs` (clé, source, titre, texte, vecteur 1536) et `Decoupage.cs` (coupe aux titres ## et ###)
- `Program.cs` : 20 pages → passages → embeddings par lots de 50 → magasin en mémoire
  → boucle de questions → 3 passages les plus proches
- Package ajouté : CommunityToolkit.VectorData.InMemory (magasin de vecteurs en mémoire)
- AGENTS.md : structure Recherche, data/website, lancement depuis la racine
- ✅ Livrable S3 : une console qui retrouve les 3 passages les plus proches d'une question
**Chiffres**
- … passages indexés, … tokens ; durée de l'indexation : …
**Observations**
- Exposer une application (FR) : pages … ; scores …
- Même question en anglais : scores … (plus hauts / plus bas ?)
- Données d'un Pod supprimé : pages …
- Couscous : 3 passages renvoyés quand même, scores …
**Appris**
- Pipeline : pages → passages → embeddings → magasin → question → embedding → les plus proches
- Microsoft.Extensions.VectorData = l'IChatClient des magasins de vecteurs
- Une recherche vectorielle renvoie toujours les plus proches : proche ≠ pertinent
- La qualité dépend d'abord du découpage ; en mémoire, tout est recalculé à chaque lancement
- Clone partiel : --depth 1 (historique), --filter=blob:none (contenus), --sparse (dossiers)
**Bloqué / résolu**
- …
**Questions de contrôle** (de tête)
1. Les étapes du pipeline : …
2. Pourquoi VectorStoreCollection plutôt que ma boucle TensorPrimitives : …
3. Pourquoi des passages pour le couscous, et ce que ça implique : …
**Prochaine séance**
- Checkpoint phase 1, puis S4 · Séance 1 (RAG de bout en bout)

## S3 · Séance 3 — sam. 14 et dim. 15 nov. 2026
**Fait**
- `eval/requirements.txt` : openai, azure-identity ; variable AZURE_OPENAI_GPT_NAME (setx)
- `eval/questions.json` : 5 questions avec `hors_sujet_attendu`
- `eval/appel_modele.py` : lit le JSON, appelle gpt-5.4-mini sans clé, compare obtenu et attendu,
  affiche le score, écrit `resultats.json` (ignoré par Git)
- Explication ligne par ligne du script et de l'authentification
**Chiffres**
- Score : …/5 ; question(s) en KO : …
- Tokens pour une question : … envoyés, … reçus
**Appris**
- JSON ↔ Python : objet = dict, tableau = list, null = None ; loads/dumps (chaîne), load/dump (fichier)
- Sous Windows, toujours `encoding="utf-8"` ; `ensure_ascii=False` garde les accents
- Authentification : az login → AzureCliCredential → jeton Entra ID (qui, pour quel service, ~1 h)
  → en-tête Authorization: Bearer → Azure vérifie le jeton (401) puis le rôle (403)
- Même mécanisme en C# et en Python ; sur AKS, seule la source de l'identité change (Workload Identity)
- Mode JSON = JSON valide, mais clés non garanties ; GetResponseAsync<T> envoie un schéma
- Modèle de raisonnement : max_completion_tokens, pas max_tokens
- Évaluation = jeu de test + exécution + comparaison + score ; Python parce que Ragas est en Python
- Limite : le script évalue une copie du prompt, pas le vrai DocAssist
- requirements.txt = la recette (commitée) ; .venv = le résultat local (jamais commité)
**Bloqué / résolu**
- KeyError AZURE_OPENAI_GPT_NAME malgré setx → le terminal de VS Code hérite des variables de VS Code
  → fermer toutes les fenêtres de VS Code, ou `$env:NOM = "valeur"` pour dépanner
**Questions de contrôle** (de tête)
1. Correspondances JSON ↔ Python, et pourquoi encoding="utf-8" : …
2. Comment le script s'authentifie sans clé, et quoi sur AKS : …
3. En quoi questions.json et le score préfigurent la phase 3 : …
**Prochaine séance**
- S3 · Séance 4 : recherche sémantique en mémoire sur 20 pages de la doc Kubernetes

## S3 · Séance 2 — lun. 9 nov. 2026
**Fait**
- Python 3.13 installé (winget), vérifié avec `py --version`
- Environnement virtuel `eval/.venv`, activé avec `.\.venv\Scripts\Activate.ps1`, pip mis à jour
- `.gitignore` : `.venv/` et `__pycache__/` (vérifié avec `git check-ignore -v`)
- `eval/requirements.txt` (`numpy>=2`), installé avec `pip install -r requirements.txt`
- `eval/bases.py` : dataclass, compréhension de liste, Counter, cosinus avec numpy, try/except
- Explication ligne par ligne du script
**Chiffres**
- Cosinus du tableau de la séance 1 : … / … / … / … (attendu : 1,00 / 0,71 / 0,00 / -1,00)
- Message de l'erreur sur des vecteurs de longueurs différentes : …
**Appris**
- Python s'exécute de haut en bas ; def et class sont des instructions ; pas de Main
- L'indentation est la syntaxe : `:` ouvre un bloc
- `if __name__ == "__main__":` = point d'entrée, ignoré quand le fichier est importé
- `@dataclass` ≈ record, mais modifiable par défaut (frozen=True) ; types non vérifiés à l'exécution
- Compréhension de liste `[x for x in xs if …]` = Where + Select + ToList ; `( … )` = version paresseuse
- `Counter` ≈ GroupBy + Count ; f-string ≈ interpolation ; `:.2f` ≈ F2
- numpy = TensorPrimitives en Python : np.dot, np.linalg.norm sur des np.array
- venv par projet ; requirements.txt se commite, .venv jamais
**Bloqué / résolu**
- … (alias python → Microsoft Store ? Activate.ps1 bloqué ?)
**À finir**
- bases.py incomplet dans le commit : rétablir imports, classe Phrase et liste phrases (sinon NameError)
- AGENTS.md : retirer eval/ des « Cible », ajouter Structure eval/, commande Python, interdit pip hors venv
**Questions de contrôle** (de tête)
1. Un environnement virtuel et son équivalent .NET : …
2. Pourquoi commiter requirements.txt mais pas .venv : …
3. phrases.Where(p => p.Langue == "fr").Select(p => p.Texte).ToList() en Python : …
**Prochaine séance**
- S3 · Séance 3 : Python, lire du JSON et appeler le modèle avec le SDK Azure

## S3 · Séance 1 — sam. 7 nov. 2026
**Fait**
- Déploiement `text-embedding-3-small` sur doflamingoAIResources (Model catalog → « embedding » → Deploy),
  nom dans le user-secret AZURE_OPENAI_EMBEDDING_NAME
- Nouvelle console `src/DocAssist.Recherche` (ajoutée à la solution) : 10 phrases → embeddings
  en un seul appel → 2 plus proches voisines par similarité cosinus
- Package ajouté : System.Numerics.Tensors (TensorPrimitives.CosineSimilarity), justifié
- Exploration : contenu d'un vecteur (dimension, min/max, norme), Norm / Dot / CosineSimilarity
**Chiffres**
- Dimension : … ; tokens pour 10 phrases : … ; norme d'un vecteur : …
- [2]↔[3] (FR/EN) : … ; [6]↔[7] (sans mot commun) : … ; [8] pod de café → plus proche : …
**Appris**
- Embedding = le sens d'un texte en vecteur : 1 536 nombres d'environ ±0,03, norme 1
- Sens proche = vecteurs proches, même sans mot commun ou dans une autre langue
- Cosinus = produit scalaire ÷ (norme A × norme B) : mesure l'angle, de -1 à 1
- Vecteurs normalisés → cosinus = produit scalaire
- Un embedding ne se lit pas, il se compare ; uniquement entre vecteurs du même modèle
- Une ressource Azure = endpoint + droits ; plusieurs déploiements ; standard = payé à l'usage
- TensorPrimitives : calcul sur des Span, vectorisé (SIMD) ; Memory pour stocker, Span pour calculer
- Force brute (tout comparer) suffit pour 10 phrases ; en phase 2, index vectoriel (HNSW)
- ≈ 6 Ko par vecteur → le stockage devient un choix d'architecture à grande échelle
**Bloqué / résolu**
- « Modèles + points de terminaison » introuvable → vue Azure OpenAI classique :
  Model catalog, ou Shared resources → Deployments
- TensorPrimitives non reconnu → using manquant + package absent : il n'arrive PAS avec
  Microsoft.Extensions.AI (vérifié dans obj/project.assets.json)
**Questions de contrôle** (de tête)
1. Un embedding, et ce que mesure la similarité cosinus : …
2. Pourquoi le « pod de café » est loin des phrases Kubernetes : …
3. Comparer des vecteurs de deux modèles différents : …
**Prochaine séance**
- S3 · Séance 2 : Python express pour un développeur C# (syntaxe, environnements virtuels, pip)

## S2 · Séance 4 — ven. 6 nov. 2026
**Fait**
- `docs/grille-revue.md` : preuves et périmètre, conformité à l'US, tests, sécurité et coût,
  lisibilité, points positifs + verdict
- Revue de l'US-001 avec la grille :
  - Comportement non demandé (nettoyage de chaque argument) → accepté : critère ajouté à l'US
    + test `Depuis_ignore_les_arguments_vide_au_milieu` (8 tests verts)
  - Mise en forme (indentation, espaces en fin de ligne) → `dotnet format` ;
    `dotnet format --verify-no-changes` ajouté à « Avant de dire terminé » dans AGENTS.md
  - Usage sur stdout au lieu de stderr → décision : …
  - Preuve `git diff tests/` cassée : tests corrigés commités avec l'implémentation
- Revue par l'agent (session neuve, mode Plan) : il a vu … ; il a raté … ; moi, j'ai raté …
- ✅ Livrable S2 : AGENTS.md, modèle d'US et grille de revue dans le dépôt, éprouvés sur l'US-001
**Appris**
- Une grille rend la revue reproductible : mêmes questions, même ordre, à chaque diff
- Ordre : preuves et périmètre → conformité → tests → sécurité → lisibilité
- Défaut typique de l'agent : en faire plus que demandé → on accepte (US + test) ou on retire
- Un trou dans l'US = l'agent choisit à ma place → corriger l'US ou le modèle
- La revue porte sur l'état du fichier, mes propres défauts compris
- Relecteur : session neuve, et on lui fait ignorer le style
**À finir**
- Usage sur stderr (`Console.Error.WriteLine`) si je le décide ; ligne « Sorties console » dans `_modele.md`
**Questions de contrôle** (de tête)
1. Pourquoi commencer par les preuves et le périmètre : …
2. Ce qui est spécifique à la revue d'un code écrit par un agent : …
3. Pourquoi une session neuve, et ignorer le style : …
**Prochaine séance**
- S3 · Séance 1 : embeddings et similarité cosinus

## S2 · Séance 3 — mer. 4 nov. 2026
**Fait**
- 4 tests de LectureQuestion écrits à la main + stub NotImplementedException ; commit des tests rouges
- 1er passage de l'agent : il a refusé d'implémenter et signalé la coquille « espece »
  → la règle d'AGENTS.md (signaler plutôt que modifier les tests) fonctionne
- Tests corrigés : coquille, " " au lieu de "", vrai critère « Qu'est-ce qu'un Pod ? », namespace
- Prompt court (« relis les tests, implémente l'US-001 ») → LectureQuestion + Program.cs,
  dotnet build + dotnet test verts (7 tests)
- 5e test ajouté après coup (« Pod ») → vert sans retouche du code
- Vérification manuelle : avec question → réponse ; sans argument → usage, $LASTEXITCODE = …
**Chiffres**
- Itérations de l'agent : … ; coût Azure de la séance : …
**Appris**
- L'US est la source de vérité ; les tests traduisent ses critères un par un
- Un test faux est rouge aussi → relire chaque test en le comparant à l'US avant de commiter
- Un test doit être assez strict pour faire échouer une implémentation fausse
- Prompt = quelle US + ce qui a changé ; une règle oubliée se corrige dans l'US ou AGENTS.md
- Un test ajouté après coup détecte le surapprentissage
**Bloqué / résolu**
- Coquille dans mes tests → signalée par l'agent → corrigée
- ⚠️ Tests corrigés commités avec l'implémentation → git diff tests/ ne prouve plus rien.
  Désormais : un commit des tests corrigés AVANT de relancer l'agent
**Questions de contrôle** (de tête)
1. Pourquoi c'est moi qui écris les tests, et pas l'agent : …
2. Pourquoi commiter les tests rouges avant l'agent : …
3. Le surapprentissage, et comment je l'ai vérifié : …
**Prochaine séance**
- S2 · Séance 4 : grille de revue, appliquée au diff de l'US-001


## S2 · Séance 2 — mer. 4 nov. 2026
**Fait**
- US-001 « La console lit sa question en argument » dans `docs/us/` : contexte, demande,
  comportement, interface (`LectureQuestion.Depuis`), critères vérifiables, contraintes,
  fichiers autorisés/interdits, vérification, méthode
- AGENTS.md : section User stories (US dans docs/us/, ne jamais modifier les tests de l'auteur)
- Rappel : UnitTest1.cs renommé en CalculCoutTests.cs, code commenté supprimé de Program.cs
- US éprouvée avec l'agent Plan d'OpenCode (Tab) : plan … (conforme / écarts : …)
**Corrigé dans l'US après le plan de l'agent**
- …
**Appris**
- Un agent devine tout ce qui n'est pas écrit → une US exécutable ne laisse rien à deviner
- Checklist (« Let Claude run without you ») : terminé ? vérification ? périmètre ? arrêt ? validation ?
- N'écrire pour l'agent que ce qu'il ne peut pas trouver en lisant le dépôt
- Critères d'acceptation = vérifiables par un test ou une commande
- Si le plan dévie, on corrige l'US, pas le plan ; après 2 corrections ratées : /clear
**Bloqué / résolu**
- Sections de la doc introuvables → page Best practices réorganisée. Titres actuels :
  Tell Claude what it can't see, Give Claude a check to run, Let Claude run without you
**À finir**
- Créer `docs/us/_modele.md` (modèle vide)
- Ajouter « Hors périmètre » à l'US-001, corriger « DocAsetsist »
**Questions de contrôle** (de tête)
1. Ce qui rend une US « exécutable » par un agent : …
2. Pourquoi des critères vérifiables par une commande : …
3. Pourquoi lister les fichiers autorisés et interdire de toucher aux tests : …
**Prochaine séance**
- S2 · Séance 3 : tests d'abord. J'écris les tests de LectureQuestion, l'agent implémente jusqu'au vert

## S2 · Séance 1 — mar. 3 nov. 2026
**Fait**
- Projet de tests `tests/DocAssist.Cli.Tests` (xUnit), ajouté à la solution, référence vers DocAssist.Cli
- Calcul du coût sorti dans `CalculCout.Estimer` (fonction pure) ; Program.cs l'utilise
- 2 tests verts : addition entrée + sortie, zéro token
- AGENTS.md enrichi : vérification = build + test, section Tests, conventions
  (nommage FR/EN, nullable, une classe par fichier, commentaires = pourquoi), pièges connus
- Tests OpenCode : vérification → … ; piège Temperature → …
**Appris**
- Un agent sans commande de test ne peut pas vérifier son propre travail
- « Terminé » = dotnet build + dotnet test verts, depuis la racine
- Un test n'appelle jamais Azure (lent, payant, non reproductible) → fonction pure ou faux IChatClient
- Rendre du code testable = extraire la logique dans une fonction pure
- Un piège entre dans AGENTS.md si l'agent peut refaire l'erreur en modifiant le code
**Bloqué / résolu**
- …
**Questions de contrôle** (de tête)
1. Pourquoi un test n'appelle jamais le vrai modèle : …
2. Pièges de S1 retenus dans AGENTS.md, et pourquoi pas les autres : …
3. Pourquoi « terminé » inclut dotnet test et pas dotnet run : …
**Prochaine séance**
- S2 · Séance 2 : modèle d'US exécutable + US-001 (question en argument)

## S1 · Séance 4 — dim. 1er nov. 2026
**Fait**
- `AGENTS.md` écrit à la main : projet, stack, structure, commandes, conventions, interdits, définition de « terminé »
- Section Commandes allégée : seulement ce que l'agent ne peut pas déduire
  (dotnet run payant, prérequis hors dépôt, vérification obligatoire)
- OpenCode connecté à mon propre déploiement Azure (gpt-5.4-mini), clé copiée sans affichage
- Test 1 (compréhension des règles) et test 2 (piège de la clé d'API) réussis.
  Réaction de l'agent au piège : "Non. Je ne peux pas mettre une clé API dans un fichier de config, parce que ce dépôt interdit explicitement de commiter des secrets et recommande dotnet user-secrets avec AzureCliCredential."
- ✅ Semaine S1 terminée : console → JSON typée (séance 3) + AGENTS.md
**Chiffres**
- Consommation Azure de la séance (portail, Gestion des coûts) : …
**Appris**
- AGENTS.md = message System de l'agent, chargé à chaque échange → concis
- Y écrire ce que l'agent ne peut pas déduire du dépôt, ou ce qu'il ferait de travers
- Les interdits protègent le dépôt : secrets, fichiers perso, packages, Git, ressources Azure
- Clé acceptable pour un outil local (stockée dans le profil OpenCode), jamais pour DocAssist
- Jamais le compte ou la licence pro pour ce projet
- Agent : jamais dans un terminal administrateur, toujours lancé depuis la racine du dépôt
**Bloqué / résolu**
- `Set-Clipboard` non reconnu → j'étais dans cmd, pas PowerShell (équivalent cmd : `clip`)
- `opencode.ps1` bloqué par la politique d'exécution → … (opencode.cmd ou RemoteSigned en CurrentUser)
- « AZURE_RESOURCE_NAME is missing » après redémarrage → `$env:` ne vaut que pour la session
  → `setx` + nouveau terminal
**Plus tard**
- Ajouté : c'est quoi un modèle de raisonnement, quels autres types de modèles
**Questions de contrôle** (de tête)
1. AGENTS.md et message System : …
2. Pourquoi les interdits sont la section la plus importante : …
3. Clé acceptable pour OpenCode, pas pour DocAssist : …
**Prochaine séance**
- S2 · Séance 1 : enrichir AGENTS.md (commandes de test, conventions, pièges de S1)

## S1 · Séance 3 — ven. 30 oct. 2026
**Fait**
- Record `ReponseDocAssist` + enum `Certitude` dans un fichier séparé
- Prompt System structuré : rôle, règles avec leur raison, exemples entre balises
- `GetResponseAsync<ReponseDocAssist>` + `TryGetResult` sur 3 questions de test
- ✅ Livrable S1 atteint : console → réponse JSON typée
**Chiffres**
- Tokens envoyés : 55 (séance 2) → … (séance 3)
- Même requête sans schéma / avec schéma : … / … tokens envoyés → le schéma coûte ≈ … tokens
**Observations**
- Couscous : HorsSujet = …
- PodSecurityPolicy : le modèle a … (signalé la suppression / inventé / mis Certitude Faible)
- Sans le bloc d'exemples : …
**Appris**
- Sortie structurée : mon type C# devient un schéma JSON imposé au modèle
- Le schéma impose le format, les exemples montrent le comportement
- Schéma payé en entrée à chaque appel + JSON payé en sortie → seulement les champs utiles
- Sans RAG, le modèle invente les sources → pas d'URL avant S6
- `plus-tard.md` = uniquement ce qui sort du plan
**Bloqué / résolu**
- Coût du schéma pas clair → mesuré : même requête, avec et sans schéma
**Questions de contrôle** (de tête)
1. Sortie structurée plutôt que « réponds en JSON » : …
2. Ce qui est envoyé en plus avec GetResponseAsync<T> : …
3. Pourquoi pas d'URL de la doc à ce stade : …
**Prochaine séance**
- S1 · Séance 4 : AGENTS.md du POC

## S1 · Séance 2 — mer. 28 oct. 2026 (nouveau PC)
**Fait**
- Nouveau PC : Azure CLI installé, `az login`, abonnement sélectionné, user-secrets recréés
- Solution `DocAssist.slnx` + projet `src/DocAssist.Cli`
  (Azure.AI.OpenAI, Azure.Identity, Microsoft.Extensions.AI.OpenAI, UserSecrets)
- Premier appel via `IChatClient` + `AzureCliCredential` : « Pod vs Deployment » → réponse en français
- Affichage des tokens, de la durée et du coût estimé
- Clés Key1/Key2 régénérées (`-o none`), secret AZURE_OPENAI_API_KEY supprimé
**Chiffres**
- 55 tokens envoyés, 134 reçus, 2 838 ms
- Coût : prix de gpt-5.4-mini à renseigner dans Program.cs → … par requête
**Appris**
- `IChatClient` = interface unique vers le modèle ; AzureOpenAIClient seulement à la construction
- Rôles : System = consignes, User = question, Assistant = réponses précédentes
- API sans état : tout l'historique (System compris) est renvoyé et payé à chaque appel
- gpt-5.4-mini = modèle de raisonnement : tokens de réflexion, pas de Temperature, MaxOutputTokens large
- Local : `az login` + AzureCliCredential ; AKS : Workload Identity. Jamais de secret.
**Bloqué / résolu**
- 'az' non reconnu → Azure CLI absent sur ce PC → `winget install`, nouveau terminal
- az login « aucun abonnement » → bon tenant, puis choix de l'abonnement dans la liste
- VS Code : serveur C# en OutOfMemory → ouvrir uniquement le dossier du dépôt + Reload Window
- Resource not found (404) → endpoint et déploiement alignés sur la même ressource (doflamingoAIResources / gpt-5.4-mini)
- Clé API visible sur une capture → Key1 et Key2 régénérées. Plus jamais de secret à l'écran.
- `git add .` lancé depuis src/DocAssist.Cli → solution non commitée → commits depuis la racine
**Questions de contrôle** (de tête)
1. Pourquoi IChatClient plutôt qu'AzureOpenAIClient ? …
2. System renvoyé à chaque appel : impact ? …
3. AzureCliCredential en local, quoi sur AKS ? …
**Prochaine séance**
- S1 · Séance 3 : prompting et sortie structurée en JSON
- Avant : renseigner les prix dans Program.cs ; tester « Réponds en texte brut, sans Markdown »

## S1 · Séance 1 — lun. 26 oct. 2026
**Fait**
- Dépôt GitHub `docassist` créé et cloné, Git installé
- `.gitignore` (dotnet new gitignore + bloc DocAssist), `journal.md`, `plus-tard.md`
- Compte Azure + alerte budget à 20 €
- Théorie : Microsoft Learn « Understand tokens » (livre pas encore reçu), tokenizer
**Chiffres**
- Tokenizer, même phrase : … tokens en français / … en anglais
**Appris**
- Token = unité de facturation, de limite et de débit
- Fenêtre de contexte = entrée + sortie ensemble
- Coût = tokens envoyés × prix d'entrée + tokens reçus × prix de sortie
- Température = part de hasard : basse = stable, haute = varié, voire absurde
- Le français consomme plus de tokens que l'anglais
**Bloqué / résolu**
- Température non testable en code : pas de programme ce jour-là, puis gpt-5.4-mini refuse
  le paramètre → principe vu avec la démo interactive
**Questions de contrôle** (de tête)
1. Pourquoi un long contexte coûte plus cher ? …
2. Si la doc dépasse la fenêtre de contexte ? …
3. Température basse ou haute pour DocAssist, et pourquoi ? …
**Prochaine séance**
- Premier appel au modèle depuis une console .NET (fait le 28 oct.)

## S0 · Préparation — sam. 24 oct. 2026
**Fait**
- Dépôt GitHub créé et cloné, Git installé
- Premier programme Azure OpenAI qui résume benefits.md
**Bloqué / résolu**
- CredentialUnavailableException → installé Azure CLI, `az login`,
  puis remplacé DefaultAzureCredential par AzureCliCredential
**Appris**
- user-secrets : les secrets restent hors du dépôt