---
name: cours-csharp-site-web
description: "Cours pas à pas de développement web C# (D:\\c#\\site) — où on en est et comment enseigner"
metadata:
  node_type: memory
  type: project
  originSessionId: 21c724a2-5bb8-4e42-9b94-710b2515fbdb
  modified: 2026-12-09T09:37:20.024Z
---

L'utilisateur apprend à développer un site web en C# (ASP.NET Core Razor Pages, .NET 10) dans `D:\c#\site`.

**Acquis au 2026-12-04 :** Razor Pages et gabarit, formulaire et validation, PostgreSQL + EF Core avec migrations (`dotnet ef`), messages (liste, détail, suppression, modification), relation `Article` → `Category` avec `Include`, page des articles écrite par lui.

**Restes à corriger :** `OnPost` de `Modifier` sans test `ModelState` ; page articles : classe dans `ArticleModel.cs` (convention `Articles.cshtml.cs`), redirection au lieu de `return Page()` si saisie invalide, avertissement CS8602 sur `a.Category.Name` ; pas de page catégories.

**Au 2026-12-07 :** validation corrigée par lui dans `Modifier` et la page articles (y compris CS8602). Renommage en `Articles.cshtml.cs` / `ArticlesModel` fait (la convention de nommage a demandé plusieurs essais : donner les noms exacts en tableau). Étape suivante donnée : page `Categories`, liste seule d'abord.

**Au 2026-12-09 :** CRUD catégories quasi fini : liste, création (`OnPostCreate`), suppression en POST avec blocage si articles (`OnPostDelete`), modification dans `Update.cshtml` / `UpdateModel` avec contrôle de doublon (`Any` + `c.Id != id`). Erreurs rencontrées : `o` minuscule dans `OnPost...`, `First()` au lieu de `Any`, URL écrite à la main au lieu de `asp-page`. Reste : contrôle de doublon dans la création. Il a ensuite demandé comment marche le CSS/JS (réponse théorique seulement). Étape suivante : `async`/`await`.

**Au 2026-12-09 (suite) :** CRUD considéré comme terminé (doublon dans la création fait). Cours `async`/`await` commencé : règles (`await` devant une `Task`, `async` sur la méthode, `Task` / `Task<IActionResult>`), exercice fait : `Articles` et `Messages` passés en async. Erreur rencontrée : `using Microsoft.EntityFrameworkCore;` oublié dans `Messages.cshtml.cs`, d'où CS0411 trompeur sur `ToListAsync` (méthode d'extension introuvable, vérifier les `using` d'abord). Il a réglé `dotnet ef` avec `DOTNET_ROLL_FORWARD=Major` (runtime 11 seul installé, projet net10.0) et créé la base. Il installe Rider (`Ctrl+.` ajoute les `using` manquants). Étape suivante : `Task` vs `Task<T>`, piège `.Result` / `.Wait()`, `Console` non bloquant ; il n'a pas encore répondu aux 3 questions de l'exercice (surtout `await this.OnGet()`).

**Ancien exercice proposé :** CRUD complet des catégories avec validation, sans aide ; réfléchir à la suppression d'une catégorie qui a des articles. Plus tard : `async`/`await`.

**Points fragiles :** validation, lecture des messages d'erreur, cas limites, noms de fichiers.

**How to apply :**
- Il tape le code lui-même puis demande « vérifie mon code » : lire et compiler (avec `-o` vers le scratchpad), ne modifier que s'il le demande.
- Dire quoi faire et donner des indices, sans le code complet, sauf s'il bloque.
- Une petite étape à la fois : il s'est plaint quand des étapes étaient sautées.
- Comparer avec Symfony/Doctrine aide. Pas intéressé par le CSS ni le JavaScript pour l'instant.
- Il utilise PostgreSQL ; ses messages « Pas bon » sont volontaires.
- Il dicte parfois à la voix (`/voice`) : phrases à interpréter.

**Au 2026-12-09 (fin) :** `async`/`await` terminé (3 questions comprises, aucun `await` oublié). Injection de dépendances faite : analogie du restaurant (patron = ASP.NET, `AddDbContext` = recette) a débloqué la compréhension ; exercice `IHeureService` / `HeureService` (dans `Services/`) enregistré par `AddScoped`, injecté dans `Contact`. Erreurs rencontrées : format de date PHP (`d/m/Y`) au lieu de `dd/MM/yyyy`, avertissement culture (`new CultureInfo("fr-FR")`), demandé `HeureService` au lieu de `IHeureService` dans le constructeur (plantage à l'exécution, pas à la compilation). Il a questionné l'utilité de l'exercice et de l'interface : réponses honnêtes (inutile pour un petit service, utile pour tests/remplacement), il a comparé à un adapter (pas exact : plutôt inversion de dépendance/Strategy). Étape suivante proposée : service utile réel (logique catégories ou e-mail), ou configuration (`appsettings`, `IConfiguration`). Il ne comprend mieux qu'avec des images concrètes avant le jargon.

**Au 2026-12-09 (soir) :** `CategoryService` créé dans `Services/` (constructeur avec `AppDbContext`, enregistré par `AddScoped`, injecté dans `Categories` et `Update`). Deux méthodes : `ExistingCategory(name, exludedId)` (doublon) et `HasArticle(idCategory)` (suppression bloquée), pages mises à jour avec `await`. Erreur rencontrée : CS0029 `Task<bool>` en `bool`, `await` oublié devant l'appel dans un `if`. Build propre. Restes facultatifs : renommer `exludedId` (faute) et `ExistingCategory` en `NameExists` avec `F2`, remplacer `Where(...).CountAsync() != 0` par `AnyAsync`. Étape suivante proposée (option 1, recommandée) : déplacer dans le service les opérations complètes, en commençant par `CreateAsync(string name)`, puis suppression et modification ; alternative : `appsettings.json` / `IConfiguration`, ou authentification. Le site n'a pas été lancé pour tester le comportement (doublon à la création, modification en gardant son propre nom).

**Au 2026-12-10 :** `CategoryService` complet : `ExistingCategory`, `HasArticle`, `CreateCategory`, `DeleteCategory(int id)`, `UpdateCategory(int id, string name)` (tous `bool`/`Task`, pages `Categories` et `Update` simplifiées). Bug rencontré : logique `true`/`false` inversée dans `DeleteCategory` (il n'était pas concentré, a corrigé le raisonnement après ma correction directe). Piège compris : `[BindProperty]` s'applique à toute la page, d'où « Nom obligatoire » parasite à la suppression, réglé par `ModelState.Clear()`. Tous les tests manuels passent. Limite connue : `bool` ne distingue pas « introuvable » et « refusé ». Restes facultatifs : `OnGet` de `Update` utilise encore `_db` directement ; renommer `exludedId`, `ExistingCategory`. **Règle importante : il a dit « ne me donne pas les solutions » — donner indices et questions, jamais signature ni étapes détaillées, sauf s'il demande explicitement de corriger.** Questions théoriques posées : `PageModel` vs contrôleur MVC, partials / view components (gardé pour plus tard, pas intéressé par l'affichage maintenant). Étape suivante au choix : même travail de service pour les articles (`ArticleService`), ou autre sujet (`appsettings`/`IConfiguration`, authentification).
