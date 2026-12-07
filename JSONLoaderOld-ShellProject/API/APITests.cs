using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JSONLoader3.Subperipheral.ImageHandling;
using JSONLoader3.Subperipheral.ReloadUtils;
using CardAPIV1 = JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV1Support.CardAPI;
using CardAPIV2 = JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.CardAPI;
using DeckAPI = JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.StarterDeckAPI;
using TribeAPI = JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support.TribeAPI;
using DiskCardGame;
using JSONLoader3.Subperipheral.PostLoadUtils;
using Nightly = JSONLoader3.JSONLoader3;

namespace JSONLoader.API;

public static class APITests
{
    private const string TestPrefix = "JSONLoaderShellTests";
    private static int passedTests = 0;
    private static int failedTests = 0;

    private const string EditPrefix = "JSONLoaderShellEditTests";
    private const string DeckPNG = "iVBORw0KGgoAAAANSUhEUgAAACMAAAAsCAIAAABg7ZbbAAAAL0lEQVR4nO3NQQkAAAgEsKtjJvPY2xaCMNh/qekbMZlMJpPJZDKZTCaTyWQyPZoW2FU6f6nDeIQAAAAASUVORK5CYII=";
    private const string TribePNG = "iVBORw0KGgoAAAANSUhEUgAAAG0AAACVCAIAAADdW+N1AAABH0lEQVR4nO3QAQkAIQDAQIsZ5SPa0RA+OORgAcaNby6dN64fvBFHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4cizFkWMpjhxLceRYiiPHUhw5luLIsRRHjqU4/tMGxTMOF4PdeaYAAAAASUVORK5CYII=";
    private const string PortraitPNG = "iVBORw0KGgoAAAANSUhEUgAAAHIAAABeCAIAAABw0ddnAAAAwElEQVR4nO3QAQkAIADAMKsY0nh2s4Qgl8EDnI25tq43nh98GVasnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOBzWgcY5eU/zyAAAAAElFTkSuQmCC";
    private const string ModifiedPortraitPNG = "iVBORw0KGgoAAAANSUhEUgAAAHIAAABeCAIAAABw0ddnAAAAwElEQVR4nO3QAQkAIADAMHOZw8I2s4Qgl8EDnI09l643nh98GVasnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOWLF2woq1E1asnbBi7YQVayesWDthxdoJK9ZOBycDyg9JpaMZAAAAAElFTkSuQmCC";
    private static bool startupTestsCompleted;
    private static bool immediateTestsCompleted;
    private static bool reloadTestsRun;

    public static bool StartupTestsCompleted => startupTestsCompleted;

    private static string GenerateCardJSON(string name, int attack = 1, int health = 1)
    {
        return $$"""
            {
                "name": "{{name}}",
                "modPrefix": "{{TestPrefix}}",
                "displayedName": "API Test Card",
                "baseAttack": {{attack}},
                "baseHealth": {{health}},
                "bloodCost": 1,
                "temple": "Nature"
            }
            """;
    }

    private static string GenerateCardModificationJSON(string name, int attack)
    {
        // fieldsToEdit targets the existing in-code name. A distinct prefix
        // prevents the converter from stripping the target's actual prefix.
        return $$"""
            {
                "name": "{{GetFullName(name)}}",
                "modPrefix": "{{EditPrefix}}",
                "fieldsToEdit": ["baseAttack"],
                "baseAttack": {{attack}}
            }
            """;
    }

    private static string GenerateDeckEntry(string name, string title = "API Test Deck")
    {
        return $$"""
            {
                "name": "{{name}}",
                "modPrefix": "{{TestPrefix}}",
                "title": "{{title}}",
                "cards": ["{{GetFullName("V2Add")}}", "Stoat", "Wolf"],
                "iconTexture": "base64:{{DeckPNG}}",
                "unlockLevel": 0
            }
            """;
    }

    private static string GenerateDeckJSON(params string[] entries)
    {
        return $$"""
            {
                "decks": [
                    {{string.Join(",\n", entries)}}
                ]
            }
            """;
    }

    private static string GenerateTribeEntry(string name, bool appearInChoices = false)
    {
        return $$"""
            {
                "name": "{{name}}",
                "guid": "{{TestPrefix}}",
                "tribeIcon": "base64:{{TribePNG}}",
                "appearInTribeChoices": {{(appearInChoices ? "true" : "false")}}
            }
            """;
    }

    private static string GenerateTribeJSON(params string[] entries)
    {
        return $$"""
            {
                "tribes": [
                    {{string.Join(",\n", entries)}}
                ]
            }
            """;
    }

    private static string GenerateEvolutionJSON(string name, string target)
    {
        return $$"""
            {
                "name": "{{name}}",
                "modPrefix": "{{TestPrefix}}",
                "displayedName": "API Test Evolution",
                "baseAttack": 1,
                "baseHealth": 1,
                "evolveIntoName": "{{GetFullName(target)}}",
                "evolveTurns": 1
            }
            """;
    }

    private static string GeneratePortraitJSON(string name, string path)
    {
        return $$"""
            {
                "name": "{{name}}",
                "modPrefix": "{{TestPrefix}}",
                "displayedName": "API Test Portrait",
                "baseAttack": 1,
                "baseHealth": 1,
                "texture": "{{path}}"
            }
            """;
    }

    private static string GetFullName(string name)
    {
        return $"{TestPrefix}_{name}";
    }

    private static void RunTest(string name, Func<bool> test)
    {
        try
        {
            if (test.Invoke())
            {
                passedTests++;
                Nightly.FormatLogger("Info", "APITests", $"[PASSED] {name}");
            }
            else
            {
                failedTests++;
                Nightly.FormatLogger("Error", "APITests", $"[FAILED] {name}");
            }
        }
        catch (Exception exception)
        {
            failedTests++;
            Nightly.FormatLogger("Error", "APITests", $"[FAILED] {name}: {exception}");
        }
    }

    public static void RunTests()
    {
        passedTests = 0;
        failedTests = 0;
        startupTestsCompleted = false;
        immediateTestsCompleted = false;
        reloadTestsRun = false;
        Nightly.FormatLogger("Info", "APITests", "Beginning JSONLoader API Integration Tests.");
        RunTest("JSONLoaderV1 ADD", () => CardAPIV1.AddCard(GenerateCardJSON("V1Add")));
        RunTest("JSONLoaderV2 ADD", () => CardAPIV2.AddCard(GenerateCardJSON("V2Add")));
        // The Legacy API returns void, so its success
        // will be verified during Post Loading.
        JSONLoaderAPI.AddCard(GenerateCardJSON("LegacyAdd"));
        JSONLoaderAPI.AddCard(GenerateCardJSON("LegacyRemove"));
        OperationManager.QueueOperation(new CallOperation(Operator.VALIDATE, typeof(Action), new List<object> { (Action)(() => { RunTest("Legacy API Registration Before Removal", () => CardAPIV2.ContainsCard(GetFullName("LegacyRemove"))); }) }, int.MinValue));
        JSONLoaderAPI.RemoveCard(GetFullName("LegacyRemove"));
        RunAdditionalStartupTests();
        // This Action enters Returning Calls because its condition is false
        // during the initial API pass. The reference resolvers run before it.
        OperationManager.QueueOperation(new CallOperation(Operator.VALIDATE, typeof(Action), new List<object> { (Action)RunReturningCallTests }, int.MaxValue - 1, () => immediateTestsCompleted));
        OperationManager.QueueOperation(new CallOperation(Operator.VALIDATE, typeof(Action), new List<object> { (Action)RunPostLoadTests }, int.MaxValue));
    }

    private static void RunPostLoadTests()
    {
        RunTest("JSONLoaderV1 ADD Registration", () => CardAPIV1.ContainsCard(GetFullName("V1Add")) ); 
        RunTest("JSONLoaderV2 ADD Registration", () => CardAPIV2.ContainsCard(GetFullName("V2Add")) ); 
        RunTest("Legacy API ADD Registration", () => CardAPIV2.ContainsCard(GetFullName("LegacyAdd")) ); 
        RunTest("JSONLoaderV1 FETCH", () => CardAPIV1.FetchCard(GetFullName("V1Add")) != null );
        RunTest("JSONLoaderV2 FETCH", () => CardAPIV2.FetchCard(GetFullName("V2Add")) != null );
        RunTest("JSONLoaderV1 VALIDATE", () => CardAPIV1.ValidateCard(GenerateCardJSON("V1Validate")) );
        RunTest("JSONLoaderV2 VALIDATE", () => CardAPIV2.ValidateCard(GenerateCardJSON("V2Validate")) );
        RunTest("JSONLoaderV1 PARSE", () => CardAPIV1.ParseCard(GenerateCardJSON("V1Parse")) != null );
        RunTest("JSONLoaderV2 PARSE", () => CardAPIV2.ParseCard(GenerateCardJSON("V2Parse")) != null );
        RunTest("Legacy API PARSE", () => JSONLoaderAPI.ParseCard(GenerateCardJSON("LegacyParse")) != null );
        RunTest("JSONLoaderV1 RELOAD", () => { string json = GenerateCardJSON("V1Parse", 5); CardInfo info = CardAPIV1.ReloadCard(GetFullName("V1Parse"), json); return info != null && info.baseAttack == 5; });
        RunTest("JSONLoaderV2 RELOAD", () => { string json = GenerateCardJSON("V2Parse", 5); CardInfo info = CardAPIV2.ReloadCard(GetFullName("V2Parse"), json); return info != null && info.baseAttack == 5; });
        RunTest("JSONLoaderV1 REMOVE", () => CardAPIV1.RemoveCard(GetFullName("V1Parse")) && !CardAPIV1.ContainsCard(GetFullName("V1Parse")) );
        RunTest("JSONLoaderV2 REMOVE", () => CardAPIV2.RemoveCard(GetFullName("V2Parse")) && !CardAPIV2.ContainsCard(GetFullName("V2Parse")) );
        RunTest("Legacy API Card Removal via Modern API", () => CardAPIV2.RemoveCard(GetFullName("LegacyParse")) && !CardAPIV2.ContainsCard(GetFullName("LegacyParse")));
        RunTest("Legacy API Deferred REMOVE", () => !CardAPIV2.ContainsCard(GetFullName("LegacyRemove")));
        RunAdditionalImmediateTests();
        immediateTestsCompleted = true;
    }

    private static void RunAdditionalStartupTests()
    {
        RunTest("StarterDeck ADD (two entries)", () => DeckAPI.AddDecks(GenerateDeckJSON(GenerateDeckEntry("DeckAddA"), GenerateDeckEntry("DeckAddB"))));
        RunTest("Tribe ADD (two entries)", () => TribeAPI.AddTribes(GenerateTribeJSON(GenerateTribeEntry("TribeAddA"), GenerateTribeEntry("TribeAddB"))));
        JSONLoaderAPI.AddCards(GenerateCardJSON("LegacyBatchA"), GenerateCardJSON("LegacyBatchB"));
        OperationManager.QueueOperation(new CallOperation(Operator.VALIDATE, typeof(Action), new List<object>
        {
            (Action)(() => RunTest("Legacy batch ADD before REMOVE", () => CardAPIV2.ContainsCard(GetFullName("LegacyBatchA")) && CardAPIV2.ContainsCard(GetFullName("LegacyBatchB"))))
        }, int.MinValue));
        JSONLoaderAPI.RemoveCards(GetFullName("LegacyBatchA"), GetFullName("LegacyBatchB"));
    }

    private static void RunAdditionalImmediateTests()
    {
        RunTest("Legacy batch deferred REMOVE", () => !CardAPIV2.ContainsCard(GetFullName("LegacyBatchA")) && !CardAPIV2.ContainsCard(GetFullName("LegacyBatchB")));
        RunTest("Legacy batch PARSE", () =>
        {
            List<CardInfo> cards = JSONLoaderAPI.ParseCards(GenerateCardJSON("LegacyBatchParseA"), GenerateCardJSON("LegacyBatchParseB"));
            return cards != null && cards.Count == 2 && cards.All(x => x != null) && cards[0].name == GetFullName("LegacyBatchParseA") && cards[1].name == GetFullName("LegacyBatchParseB");
        });
        RunTest("Legacy batch PARSE registration", () => CardAPIV2.ContainsCard(GetFullName("LegacyBatchParseA")) && CardAPIV2.ContainsCard(GetFullName("LegacyBatchParseB")));
        RunTest("Legacy batch PARSE cleanup", () =>
        {
            bool a = CardAPIV2.RemoveCard(GetFullName("LegacyBatchParseA"));
            bool b = CardAPIV2.RemoveCard(GetFullName("LegacyBatchParseB"));
            return a && b;
        });

        RunTest("V1 CONTAINS missing", () => !CardAPIV1.ContainsCard(GetFullName("Missing")));
        RunTest("V2 CONTAINS missing", () => !CardAPIV2.ContainsCard(GetFullName("Missing")));
        RunTest("V1 FETCH missing", () => CardAPIV1.FetchCard(GetFullName("Missing")) == null);
        RunTest("V2 FETCH missing", () => CardAPIV2.FetchCard(GetFullName("Missing")) == null);
        RunTest("V1 REMOVE missing", () => !CardAPIV1.RemoveCard(GetFullName("Missing")));
        RunTest("V2 REMOVE missing", () => !CardAPIV2.RemoveCard(GetFullName("Missing")));
        RunTest("V1 RELOAD missing", () => CardAPIV1.ReloadCard(GetFullName("Missing"), GenerateCardJSON("Missing")) == null);
        RunTest("V2 RELOAD missing", () => CardAPIV2.ReloadCard(GetFullName("Missing"), GenerateCardJSON("Missing")) == null);
        RunTest("V2 VALIDATE does not register", () => CardAPIV2.ValidateCard(GenerateCardJSON("ValidateOnly")) && !CardAPIV2.ContainsCard(GetFullName("ValidateOnly")));
        // Expected linter errors: these are deliberate negative tests.
        RunTest("V1 VALIDATE rejects invalid health", () => !CardAPIV1.ValidateCard(GenerateCardJSON("InvalidHealthV1", health: -1)));
        RunTest("V2 VALIDATE rejects invalid health", () => !CardAPIV2.ValidateCard(GenerateCardJSON("InvalidHealthV2", health: -1)));
        RunTest("V2 PARSE rejects invalid health", () => CardAPIV2.ParseCard(GenerateCardJSON("InvalidParse", health: -1)) == null && !CardAPIV2.ContainsCard(GetFullName("InvalidParse")));

        RunTest("StarterDeck ADD registration", () => DeckAPI.ContainsDeck(GetFullName("DeckAddA")) && DeckAPI.ContainsDeck(GetFullName("DeckAddB")));
        RunTest("StarterDeck FETCH", () => DeckAPI.FetchDeck(GetFullName("DeckAddA"))?.title == "API Test Deck");
        RunTest("StarterDeck VALIDATE", () => DeckAPI.ValidateDecks(GenerateDeckJSON(GenerateDeckEntry("DeckValidate"))) && !DeckAPI.ContainsDeck(GetFullName("DeckValidate")));
        RunTest("StarterDeck PARSE two entries", () =>
        {
            List<StarterDeckInfo> decks = DeckAPI.ParseDecks(GenerateDeckJSON(GenerateDeckEntry("DeckParseA"), GenerateDeckEntry("DeckParseB")));
            return decks != null && decks.Count == 2 && decks.All(x => x != null) && DeckAPI.ContainsDeck(GetFullName("DeckParseA")) && DeckAPI.ContainsDeck(GetFullName("DeckParseB"));
        });
        RunTest("StarterDeck RELOAD single entry", () => DeckAPI.ReloadDeck(GetFullName("DeckParseA"), GenerateDeckJSON(GenerateDeckEntry("DeckParseA", "Reloaded API Test Deck")))?.title == "Reloaded API Test Deck");
        RunTest("StarterDeck RELOAD preserves sibling", () => DeckAPI.FetchDeck(GetFullName("DeckParseB"))?.title == "API Test Deck");
        RunTest("StarterDeck RELOAD rejects multiple entries", () => DeckAPI.ReloadDeck(GetFullName("DeckParseA"), GenerateDeckJSON(GenerateDeckEntry("DeckParseA"), GenerateDeckEntry("DeckParseB"))) == null);
        RunTest("StarterDeck FETCH missing", () => DeckAPI.FetchDeck(GetFullName("MissingDeck")) == null && !DeckAPI.ContainsDeck(GetFullName("MissingDeck")));

        RunTest("Tribe ADD registration", () => TribeAPI.ContainsTribe(GetFullName("TribeAddA")) && TribeAPI.ContainsTribe(GetFullName("TribeAddB")));
        RunTest("Tribe FETCH qualified identity", () =>
        {
            var tribe = TribeAPI.FetchTribe(GetFullName("TribeAddA"));
            return tribe != null && tribe.guid == TestPrefix && tribe.name == "TribeAddA" && tribe.icon != null;
        });
        RunTest("Tribe VALIDATE", () => TribeAPI.ValidateTribes(GenerateTribeJSON(GenerateTribeEntry("TribeValidate"))) && !TribeAPI.ContainsTribe(GetFullName("TribeValidate")));
        RunTest("Tribe PARSE two entries", () =>
        {
            var tribes = TribeAPI.ParseTribes(GenerateTribeJSON(GenerateTribeEntry("TribeParseA"), GenerateTribeEntry("TribeParseB")));
            return tribes != null && tribes.Count == 2 && tribes.All(x => x != null) && TribeAPI.ContainsTribe(GetFullName("TribeParseA")) && TribeAPI.ContainsTribe(GetFullName("TribeParseB"));
        });
        RunTest("Tribe RELOAD single entry", () => TribeAPI.ReloadTribe(GetFullName("TribeParseA"), GenerateTribeJSON(GenerateTribeEntry("TribeParseA", true)))?.tribeChoice == true);
        RunTest("Tribe RELOAD preserves sibling", () => TribeAPI.FetchTribe(GetFullName("TribeParseB"))?.tribeChoice == false);
        RunTest("Tribe RELOAD rejects multiple entries", () => TribeAPI.ReloadTribe(GetFullName("TribeParseA"), GenerateTribeJSON(GenerateTribeEntry("TribeParseA"), GenerateTribeEntry("TribeParseB"))) == null);
        RunTest("Tribe FETCH missing", () => TribeAPI.FetchTribe(GetFullName("MissingTribe")) == null && !TribeAPI.ContainsTribe(GetFullName("MissingTribe")));
        // Restore the choice flag so a test Tribe does not appear in choices.
        RunTest("Tribe RELOAD restores original choice flag", () => TribeAPI.ReloadTribe(GetFullName("TribeParseA"), GenerateTribeJSON(GenerateTribeEntry("TribeParseA")))?.tribeChoice == false);

        RunTest("Circular reference A PARSE", () => CardAPIV2.ParseCard(GenerateEvolutionJSON("CycleA", "CycleB")) != null);
        RunTest("Circular reference B PARSE", () => CardAPIV2.ParseCard(GenerateEvolutionJSON("CycleB", "CycleA")) != null);
        RunImageTests();
    }

    private static void RunReturningCallTests()
    {
        RunTest("Circular reference A resolves to B", () => CardAPIV2.FetchCard(GetFullName("CycleA"))?.evolveParams?.evolution?.name == GetFullName("CycleB"));
        RunTest("Circular reference B resolves to A", () => CardAPIV2.FetchCard(GetFullName("CycleB"))?.evolveParams?.evolution?.name == GetFullName("CycleA"));
        RunTest("StarterDeck references resolve in order", () =>
        {
            var deck = DeckAPI.FetchDeck(GetFullName("DeckParseA"));
            return deck != null && deck.cards != null && deck.cards.Select(x => x == null ? null : x.name).SequenceEqual(new[] { GetFullName("V2Add"), "Stoat", "Wolf" });
        });
        startupTestsCompleted = true;
        ReportResults("Startup");
    }

    private static void RunImageTests()
    {
        RunTest("Corkboard Image fixture execution", () =>
        {
            string plugin = Path.GetDirectoryName(typeof(APITests).Assembly.Location);
            string folder = "APITestImages_" + Guid.NewGuid().ToString("N");
            string directory = Path.Combine(plugin, folder);
            string file = Path.Combine(directory, "Portrait.png");
            string copy = Path.Combine(directory, "PortraitCopy.png");
            string relative = folder + "/Portrait.png";
            Directory.CreateDirectory(directory);
            try
            {
                File.WriteAllBytes(file, Convert.FromBase64String(PortraitPNG));
                int count = Corkboard.allRegisteredImagesPublic.Count;
                var card = CardAPIV2.ParseCard(GeneratePortraitJSON("ImageParse", relative));
                var original = Corkboard.allRegisteredImagesPublic.FirstOrDefault(x => x.FilePath == file && x.PluginOrigin == plugin && x.IsLoaded);
                RunTest("API relative Image registered with calling Plugin", () => card != null && original != null && Corkboard.allRegisteredImagesPublic.Count == count + 1);
                if (original == null) return false;
                RunTest("Corkboard unchanged file reuses Sprite", () => ReferenceEquals(ScanImages.ParseImage(plugin, relative), original.GetSprite()) && Corkboard.allRegisteredImagesPublic.Count == count + 1);
                File.WriteAllBytes(file, Convert.FromBase64String(ModifiedPortraitPNG));
                var modified = ScanImages.ParseImage(plugin, relative);
                RunTest("Corkboard changed file creates new version", () => modified != null && !ReferenceEquals(modified, original.GetSprite()) && Corkboard.allRegisteredImagesPublic.Count == count + 2);
                File.WriteAllBytes(file, Convert.FromBase64String(PortraitPNG));
                RunTest("Corkboard restored file reuses original", () => ReferenceEquals(ScanImages.ParseImage(plugin, relative), original.GetSprite()) && Corkboard.allRegisteredImagesPublic.Count == count + 2);
                File.Copy(file, copy);
                RunTest("Corkboard identical bytes at distinct paths remain separate", () => !ReferenceEquals(ScanImages.ParseImage(plugin, folder + "/PortraitCopy.png"), original.GetSprite()) && Corkboard.allRegisteredImagesPublic.Count == count + 3);
                int beforeBase64 = Corkboard.allRegisteredImagesPublic.Count;
                var base64 = ScanImages.ParseImage(plugin, "base64:" + PortraitPNG);
                RunTest("Corkboard Base64 prefixes reuse decoded bytes", () => base64 != null && ReferenceEquals(base64, ScanImages.ParseImage(plugin, "data:image/png;base64," + PortraitPNG)) && Corkboard.allRegisteredImagesPublic.Count == beforeBase64 + 1);
                return true;
            }
            finally
            {
                if (CardAPIV2.ContainsCard(GetFullName("ImageParse")))
                    RunTest("API portrait Card cleanup", () => CardAPIV2.RemoveCard(GetFullName("ImageParse")));
                if (File.Exists(file)) File.Delete(file);
                if (File.Exists(copy)) File.Delete(copy);
                if (Directory.Exists(directory)) Directory.Delete(directory);
            }
        });
    }

    // Invoke explicitly after Startup/PostLoad completes (e.g. from a debug
    // hotkey). Do NOT invoke from RunPostLoadTests or a Returning Call.
    public static void RunReloadTests()
    {
        if (!startupTestsCompleted)
        {
            Nightly.FormatLogger("Warning", "APITests", "Reload Tests cannot run because Startup Tests have not yet completed.");
            return;
        }

        if (reloadTestsRun)
        {
            Nightly.FormatLogger("Warning", "APITests", "Reload Tests have already been performed during this session.");
            return;
        }
        reloadTestsRun = true;
        passedTests = 0;
        failedTests = 0;
        RunTest("StarterDeck MODIFY caches update", () => DeckAPI.ModifyDecks(GenerateDeckJSON($$"""
            {
                "name": "{{GetFullName("DeckAddA")}}",
                "modPrefix": "{{EditPrefix}}",
                "fieldsToEdit": ["title"],
                "title": "Modified API Test Deck"
            }
            """)));
        RunTest("V1 MODIFY caches update", () => CardAPIV1.ModifyCard(GenerateCardModificationJSON("V1Add", 7)));
        RunTest("V2 MODIFY caches update", () => CardAPIV2.ModifyCard(GenerateCardModificationJSON("V2Add", 8)));
        RunTest("MODIFY is not immediate", () => CardAPIV1.FetchCard(GetFullName("V1Add"))?.baseAttack == 1 && CardAPIV2.FetchCard(GetFullName("V2Add"))?.baseAttack == 1);
        RunTest("Full Loader RELOAD without scene reload", () => ReloadableHandler.ReloadAll(false));
        RunTest("V1 MODIFY applied", () => CardAPIV1.FetchCard(GetFullName("V1Add"))?.baseAttack == 7);
        RunTest("V2 MODIFY applied", () => CardAPIV2.FetchCard(GetFullName("V2Add"))?.baseAttack == 8);
        RunTest("StarterDeck MODIFY applied", () => { string deckName = GetFullName("DeckAddA"); var trackedDeck = DeckAPI.FetchDeck(deckName); var registeredDeck = InscryptionAPI.Ascension.StarterDeckManager.AllDeckInfos.FirstOrDefault(x => x.name == deckName); Nightly.FormatLogger("Info", "APITests", $"Tracked Deck Title: '{trackedDeck?.title ?? "NULL"}'."); Nightly.FormatLogger("Info", "APITests", $"Registered Deck Title: '{registeredDeck?.title ?? "NULL"}'."); Nightly.FormatLogger("Info", "APITests", $"Same Deck Instance: {ReferenceEquals(trackedDeck, registeredDeck)}."); return trackedDeck?.title == "Modified API Test Deck"; });
        RunTest("Legacy removed Card restored from cache", () => CardAPIV2.ContainsCard(GetFullName("LegacyRemove")));
        RunTest("Decks rediscovered", () => DeckAPI.ContainsDeck(GetFullName("DeckAddA")) && DeckAPI.ContainsDeck(GetFullName("DeckAddB")));
        RunTest("Tribes rediscovered", () => TribeAPI.ContainsTribe(GetFullName("TribeAddA")) && TribeAPI.ContainsTribe(GetFullName("TribeAddB")));
        RunTest("Operation queues cleared", () => OperationStorage.allAPICallsPublic.Count == 0 && OperationStorage.allReturningCallsPublic.Count == 0);
        RunTest("V1 Reload did not duplicate test Card", () => JSONLoader3.Cores.JSONLoaderV1Support.Utilities.CardUtils.allJLDRCardsPublic.Count(x => x != null && x.name == GetFullName("V1Add")) == 1);
        RunTest("V2 Reload did not duplicate test Card", () => JSONLoader3.Cores.JSONLoaderV2Support.Utilities.CardUtils.allJLDR2CardsPublic.Count(x => x != null && x.name == GetFullName("V2Add")) == 1);
        RunTest("StarterDeck Reload did not duplicate test Decks", () => JSONLoader3.Cores.JSONLoaderV2Support.Utilities.DeckUtils .allJLDR2DecksPublic.Count(x => x != null && x.name == GetFullName("DeckAddA")) == 1 && JSONLoader3.Cores.JSONLoaderV2Support.Utilities.DeckUtils .allJLDR2DecksPublic.Count(x => x != null && x.name == GetFullName("DeckAddB")) == 1 );
        RunTest("Tribe Reload did not duplicate test Tribes", () => JSONLoader3.Cores.JSONLoaderV2Support.Utilities.TribeUtils .allJLDR2TribesPublic.Count(x => x != null && x.guid == TestPrefix && x.name == "TribeAddA") == 1 && JSONLoader3.Cores.JSONLoaderV2Support.Utilities.TribeUtils .allJLDR2TribesPublic.Count(x => x != null && x.guid == TestPrefix && x.name == "TribeAddB") == 1 ); 
        RunTest("Tribe Reload preserves TribeManager registration", () => { var trackedTribe = TribeAPI.FetchTribe(GetFullName("TribeAddA")); var registeredTribe = InscryptionAPI.Card.TribeManager.NewTribes.FirstOrDefault(x => x.guid == TestPrefix && x.name == "TribeAddA"); return trackedTribe != null && registeredTribe != null && ReferenceEquals(trackedTribe, registeredTribe); });
        ReportResults("Reload");
    }

    private static void ReportResults(string phase)
    {
        Nightly.FormatLogger(failedTests == 0 ? "Info" : "Warning", "APITests", $"Completed {phase} Tests: {passedTests + failedTests}. Passed: {passedTests}. Failed: {failedTests}.");
    }
}