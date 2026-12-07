using System;
using System.Collections.Generic;
using System.Linq;
using DiskCardGame;
using InscryptionAPI.Ascension;
using InscryptionAPI.Card;
using JSONLoader3.Subperipheral.PostLoadUtils;

namespace JSONLoader3.Subperipheral.JSONLoaderAPI.Shared.Utils;

/// <summary>
/// This class handles resolution of References.
/// </summary>
public class ReferenceResolver
{
    /// <summary>
    /// Handles Resolution of a Passed Type.
    /// </summary>
    /// <param name="resolver">The Resolution Function.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="diagnostic">A Function called to get Diagnostics about the Resolver.</param>
    /// <typeparam name="T">The Type of the Resolver.</typeparam>
    public static void ResolveReference<T>(Func<T> resolver, Action<T> action, int priority = -1, Func<string> diagnostic = null) where T : class
    {
        T reference = null;
        OperationManager.ExecuteOrDeplementOperationAsAPICallImplementOperationAsReturningCall(() => { reference = resolver(); return reference != null; }, () => action(reference), Operator.MODIFY, priority, diagnostic ?? (() => $"Failed to resolve a reference of Type {typeof(T).FullName}."));
    }
    
    /// <summary>
    /// Handles Resolution of a Passed Enumerable Collection of Strings, with an Associated Type.
    /// </summary>
    /// <param name="referenceNames">The names in which need to be resolved.</param>
    /// <param name="resolver">The Resolution Function.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    /// <typeparam name="T">The Type of the Resolver.</typeparam>
    public static void ResolveReferences<T>(IEnumerable<string> referenceNames, Func<string, T> resolver, Action<List<T>> action, int priority = -1, string context = null) where T : class
    {
        List<string> names = new List<string>(referenceNames);
        List<string> unresolvedReferences = new List<string>(names);
        ResolveReference<List<T>>(() => { List<T> references = names.Select(resolver).ToList(); unresolvedReferences = names.Where((name, index) => references[index] == null).ToList(); return unresolvedReferences.Count == 0 ? references : null; }, action, priority, () => FormatDiagnostic(context, $"Failed to resolve {unresolvedReferences.Count} reference(s) of Type {typeof(T).Name}: {string.Join(", ", unresolvedReferences)}."));
    }
    
    private static string FormatDiagnostic(string context, string diagnostic)
    {
        return string.IsNullOrEmpty(context) ? diagnostic : $"{context}: {diagnostic}";
    }

    #region Singular Extensions
    /// <summary>
    /// Handles Resolution of a Passed CardName.
    /// </summary>
    /// <param name="cardName">The name of the Card.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveCardReference(string cardName, Action<CardInfo> action, int priority = -1, string context = null)
    {
        ResolveCardReference(() => cardName, action, priority, context);
    }
    
    /// <summary>
    /// Handles Resolution of a Passed CardName.
    /// </summary>
    /// <param name="cardNameResolver">The Resolution Function for Card Handling.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveCardReference(Func<string> cardNameResolver, Action<CardInfo> action, int priority = -1, string context = null)
    {
        string cardName = null;

        ResolveReference<CardInfo>(() => { cardName = cardNameResolver(); return CardManager.AllCardsCopy.Find(x => x.name == cardName); }, action, priority, () => FormatDiagnostic(context, $"Failed to resolve Card Reference '{cardName}'."));
    }

    /// <summary>
    /// Handles Resolution of a Passed TribeName.
    /// </summary>
    /// <param name="tribeName">The name of the Tribe.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveTribeReference(string tribeName, Action<TribeManager.TribeInfo> action, int priority = -1, string context = null)
    {
        ResolveReference<TribeManager.TribeInfo>(() => TribeManager.NewTribes.FirstOrDefault(x => x.name == tribeName), action, priority, () => FormatDiagnostic(context, $"Failed to resolve Tribe Reference '{tribeName}'."));
    }

    /// <summary>
    /// Handles Resolution of a Passed DeckName.
    /// </summary>
    /// <param name="deckName">The name of the Deck.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveStarterDeckReference(string deckName, Action<StarterDeckInfo> action, int priority = -1, string context = null)
    {
        ResolveReference<StarterDeckInfo>(() => StarterDeckManager.AllDeckInfos.FirstOrDefault(x => x.name == deckName), action, priority, () => FormatDiagnostic(context, $"Failed to resolve Starter Deck Reference '{deckName}'."));
    }

    #endregion Singular Extensions
    
    #region Plural Extensions
    /// <summary>
    /// Handles Resolution of a Passed List of CardName.
    /// </summary>
    /// <param name="cardNames">The names of the Cards.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveCardReferences(List<string> cardNames, Action<List<CardInfo>> action, int priority = -1, string context = null)
    {
        ResolveReferences<CardInfo>(cardNames, name => CardManager.AllCardsCopy.Find(x => x.name == name), action, priority, context);
    }
    /// <summary>
    /// Handles Resolution of a Passed List of TribeName.
    /// </summary>
    /// <param name="tribeNames">The names of the Tribes.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveTribeReferences(List<string> tribeNames, Action<List<TribeManager.TribeInfo>> action, int priority = -1, string context = null)
    {
        ResolveReferences<TribeManager.TribeInfo>(tribeNames, name => TribeManager.NewTribes.FirstOrDefault(x => x.name == name), action, priority, context);
    }

    /// <summary>
    /// Handles Resolution of a Passed List of DeckName.
    /// </summary>
    /// <param name="deckNames">The names of the Decks.</param>
    /// <param name="action">The Action to do upon Resolution.</param>
    /// <param name="priority">How early the Operation should be in Resolution.</param>
    /// <param name="context">A string used as Diagnostics about the Resolver.</param>
    public static void ResolveStarterDeckReferences(List<string> deckNames, Action<List<StarterDeckInfo>> action, int priority = -1, string context = null)
    {
        ResolveReferences<StarterDeckInfo>(deckNames, name => StarterDeckManager.AllDeckInfos.FirstOrDefault(x => x.name == name), action, priority, context);
    }

    #endregion Plural Extensions
}