# CHANGELOG

<details open>
<summary>JSONLoader 3.0.0 Changelog</summary>

## 3.0.0-Nightly-0.2.2
* Properly mark `MyAwesomeTribe_Tribe` as a Example File to prevent it from loading.

## 3.0.0-Nightly-0.2.1
* Actually update the Shell, our Build System didn't update the dlls in the Packages Dependencies Folder, thus forth it didn't ship the updated versions.

## 3.0.0-Nightly-0.2.0
This one is a large update, thus we are breaking this up into subsections for an easier read of the changes. More documentation related to these will be found on our wiki. This also changes a lot about how things are loaded and handled internally. It also reinstates the `OLD API` if you can't tell by the changed `3.0.0-Nightly-0.1.3` changelog regarding it.

### General Bugfixes
The following is a collection of Bug Fixes implemented in this update.

* Fixed Documentation related to Health in `Card.cs` of `JSONLoaderV2`.
* Update Regex for Card Names to allow for `.`'s to be used, namely to allow for referencing card's using a GUID as their prefix.
* Added `guid` as a alternative name for `modPrefix`, to allow for your mod to share the same identifier across all types, the inverse is also applies for types that wouldn't otherwise have `modPrefix`.
* Implement `modPrefix` as a field to `JSONLoaderV1`'s Card type, this is an optional field, we have always fell back onto the plugin's `GUID`, now you can instead use your own.
* Updated `modPrefix` and `name` across all card types to use the following `(modPrefix.IsNullOrWhitespace() ? JSONLoader3.PluginGuid : modPrefix)`, which allows us to make the `modPrefix` the `guid` of the plugin meaning our `Loader`'s own `GUID` if it is not present.
* Update the `List` addition under `Utils` classes to handle duplicate cases, instead of adding a new item for each run of `Parse` we now replace or update it rather than just blindly adding a new copy every time.
* Fixed an issue with `DeckUtils` where it used the wrong `PropertyValue`, `PropertyName` and `PropertyDepth` for translations.
* Fixed references in Logging within `DeckUtils` to refer to the correct variable.
* Not a bug but changed `Verbose Logging` to use `Overlined` as its style, that was it doesn't strobe the user during load, as loading got significantly faster. It used to be set to `Highlight`.
* Updated `LogToBepInExFile` to use a `Display Name`  to allow for better identification of log levels within the `Log File`.
* Allow `_decks` to be used as an extension for Start Decks.
* Add Logging for `Types` in which used to be supported, but currently are not implemented with a note that we will be reimplementing them on priority.
* Fixed a ton of issues with the `LintingTools`, and `ScanImages` systems.
* Change Load Order to `Numerical` to allow for ordered API Updates, namely during File Finding.
* Internalized the `Startup.cs` system.
* Updated `GetAllLanguageCodesUtil` to refetch the `TranslationCodes` on each call, for the case a new `Language` was implemented that wasn't cached when it was initially defined.

### Architectural Changes

#### Post Loading
We now offer a Post Loading system. This is the hook where our new `API` calls will be deferred to if they are not immediate. Why? Well, one of the benefits of doing so allows us to resolve `Circular Dependencies` we would not be able to have done otherwise. It also fixes issues with a `Item` referencing something that does not exist yet, by returning to them at a later point via a `Return Call`. You can reference this via the `JSONLoader3.Subperipheral.PostLoadUtils` namespace.

#### Reloading
This was something in which `Stable` had previously offered, however we upgraded it. Via the new `API` you can now reload individual items. You can also reload in any act of the game now as well. There is also the usual hotkey `CTRL+SHIFT+R` for triggering reloads, however it now reloads `EVERYTHING`, this also allows for fixing bugs on the fly that you noticed during load without needing to reload the game. You can reference this via the `JSONLoader3.Subperipheral.ReloadUtils` namespace. A `Reload` can also be preformed without reloading the current `Scene`.

#### Hotkeys
We now have a new system integrated for `Hotkeys`, this also allows us to have a consistent database of `Keybinds` and `Keys`, which have plain names, and alternate keys bundled into the main key. For example `Left` and `Right` Shift are treated as the same key. You can reference this via the `JSONLoader3.Subperipheral.Hotkeys` namespace.

#### API
We now offer a full-fledged API integrated into JSONLoader. We used to have a minimal one, but our new one takes a bunch more flesh for your convenience. 

The namespace: `JSONLoader3.Subperipheral.JSONLoaderAPI.Shared` has some common Utilities you can use surrounding your API Calls. For example our `Cacher`, `JSONPrettify`, `ReferenceResolver`, and `ReloadableFieldResolver` under `Shared.Utils`,

Under `Shared.Operations` we offer some useful functionality, the first `CallOperationMaker` which creates a Call operation from the passed in Information to streamline the process of making one. There is also `OperationHandleMaker` which creates a handle with a lot of our Functionality Genericized. Note if you plan to add a Custom Type to JSONLoader's system you will need to update the Dictionaries found in `TypeToInfo`, `InfoRegister`, and `InfoFetch` which is something we don't yet allow, but will likely come sometime soon, that way you don't need to home rule a custom JSON Loading system for your mod.

The relevant API for you, the consumer would be under `JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV1Support` and `JSONLoader3.Subperipheral.JSONLoaderAPI.JSONLoaderV2Support`. Under these we offer some Public functions for ease of convenience. Namely, the following:
1. `CardAPIV1`
   1. `AddCard`, this takes your `JSON` and adds the `Card` from it into a deferred operation to load the file after caching it to one. The return is a boolean determining whether the operation was successful or not.
   2. `ModifyCard`, currently this works similarly to `AddCard`, but in future we will likely have it automatically construct and add the `fieldsToEdit` to the passed `JSON`, from a second set of params.
   3. `ParseCard` this one does the operation of `ADD` followed by `FETCH`, however with `Parse` we immediately add it to the game upon call and utilize the `PARSE` operator to signify such, rather than having it deferred to later, that way we can hopefully get you back the Info from the `Parse` upon call. E.G. It allows you the consumer to immediately add a `Card` to the game and get its `CardInfo` back.
   4. `ValidateCard` this allows you to simply pass a `JSON` string in and in return see whether or not the `JSON` itself was valid, without it being added to the game itself.
   5. `FetchCard` this allows you to simply fetch the given `Card` from the Loader's database.
   6. `ContainsCard` this allows you to check if the given `Card` has been added to the database.
   7. `RemoveCard` this allows you to remove a Card from the game during the current session, the card you removed will be readded upon full reload as the card, be it already a file, or an `API Call` that through our system will be persisted through file cache. Removal is temporary, not permanent.
   8. `ReloadCard` this allows you to directly reload the requested `Card` individually.
2. `CardAPIV2`
   1. `AddCard`, this takes your `JSON` and adds the `Card` from it into a deferred operation to load the file after caching it to one. The return is a boolean determining whether the operation was successful or not.
   2. `ModifyCard`, currently this works similarly to `AddCard`, but in future we will likely have it automatically construct and add the `fieldsToEdit` to the passed `JSON`, from a second set of params.
   3. `ParseCard` this one does the operation of `ADD` followed by `FETCH`, however with `Parse` we immediately add it to the game upon call and utilize the `PARSE` operator to signify such, rather than having it deferred to later, that way we can hopefully get you back the Info from the `Parse` upon call. E.G. It allows you the consumer to immediately add a `Card` to the game and get its `CardInfo` back.
   4. `ValidateCard` this allows you to simply pass a `JSON` string in and in return see whether or not the `JSON` itself was valid, without it being added to the game itself.
   5. `FetchCard` this allows you to simply fetch the given `Card` from the Loader's database.
   6. `ContainsCard` this allows you to check if the given `Card` has been added to the database.
   7. `RemoveCard` this allows you to remove a Card from the game during the current session, the card you removed will be readded upon full reload as the card, be it already a file, or an `API Call` that through our system will be persisted through file cache. `Removal` is temporary, not permanent, if you want permanent `Removal`, you would need to also delete the `JSON` associated with your `Removal` prior to someone `Reloading`.
   8. `ReloadCard` this allows you to directly reload the requested `Card` individually.
3. `StarterDeckAPI`
   1. `AddDecks`, this takes your `JSON` and adds the `Decks` from it into a deferred operation to load the file after caching it to one. The return is a boolean determining whether the operation was successful or not.
   2. `ModifyDecks`, currently this works similarly to `AddDecks`, but in future we will likely have it automatically construct and add the `fieldsToEdit` to the passed `JSON`, from a second set of params.
   3. `ParseDecks` this one does the operation of `ADD` followed by `FETCH`, however with `Parse` we immediately add it to the game upon call and utilize the `PARSE` operator to signify such, rather than having it deferred to later, that way we can hopefully get you back the Info from the `Parse` upon call. E.G. It allows you the consumer to immediately add a `Deck` to the game and get its `List<StarterDeckInfo>` back.
   4. `ValidateDecks` this allows you to simply pass a `JSON` string in and in return see whether or not the `JSON` itself was valid, without it being added to the game itself.
   5. `FetchDeck` this allows you to simply fetch the given `Deck` from the Loader's database.
   6. `ContainsDeck` this allows you to check if the given `Deck` has been added to the database.
   7. `ReloadDeck` this allows you to directly reload the requested `Deck` individually.
4. `TribeAPI`
   1. `AddTribes`, this takes your `JSON` and adds the `Tribes` from it into a deferred operation to load the file after caching it to one. The return is a boolean determining whether the operation was successful or not.
   2. `ModifyTribes`, currently this works similarly to `AddTribes`, but in future we will likely have it automatically construct and add the `fieldsToEdit` to the passed `JSON`, from a second set of params.
   3. `ParseTribes` this one does the operation of `ADD` followed by `FETCH`, however with `Parse` we immediately add it to the game upon call and utilize the `PARSE` operator to signify such, rather than having it deferred to later, that way we can hopefully get you back the Info from the `Parse` upon call. E.G. It allows you the consumer to immediately add a `Tribe` to the game and get its `List<TribeInfo>` back.
   4. `ValidateTribes` this allows you to simply pass a `JSON` string in and in return see whether or not the `JSON` itself was valid, without it being added to the game itself.
   5. `FetchTribe` this allows you to simply fetch the given `Tribe` from the Loader's database.
   6. `ContainsTribe` this allows you to check if the given `Tribe` has been added to the database.
   7. `ReloadTribe` this allows you to directly reload the requested `Tribe` individually.

#### Operations
We now offer a `Operation` based system in which the `API` uses to do its job in a standardized way. 

##### `CallOperation`
A `CallOperation` consists of:
* An `Operation`,
* An `OperationType`,
* An `OperationInfo`,
* A `Priority`,
* A `Condition`,
* A `Diagnostic`,
* and a Property that determines whether or not the `Condition` can be executed.

An `Operation` can be any of the following:
* `ADD`
* `REMOVE`
* `PARSE`
* `FETCH`
* `CONTAINS`
* `MODIFY`
* `RELOAD`
* `VALIDATE`

Along with these two we offer two forms of a Result which persist of:
* `IOperationResult`:
  * `Success`
  * `Result` as a Object
* `OperationResult<T>`:
  * `Success`
  * `Result` as a Type of `T`

___

Along with the `CallOperation` the namespace also offers a `OperationExecutor`, `OperationStorage`, and a `OperationManager`, each of which are found alongside the `PostLoadHandler`.

#### Images
We now offer a Image Handling system in which is modular in usage. This comes with 3 classes under: `JSONLoader3.Peripheral.ImageHandling` being:
* `Image` an `Object` representing the Image with `Helpers` related to `Loading` it, getting its `Sprite`, and getting its `Texture`.
* `Corkboard`, this is our bank of all Loaded `Images`, this allows us to keep previously used `images` persistent across loads, note it doesn't account for 2 `Images` being identical, its main purpose is ensuring there is 1 instance of the `Image` unless that `Image` was itself modified. We also retain previous versions of a `Modified Image` allowing reverted `Images` to reuse their Original `Object`, note it needs to be the exact Original `Image`, not a revert via resaving.
* `ScanImages` was a system we already used, but now its upgraded through the hooks into the `Corkboard` and `Image` systems. In this process we also improved a ton of its logic and error handling.

### Old API Compatibility
We additionally restored the ability to utilize `JSONLoader`'s Old API, note it doesn't pertain of the original `Configil` based API yet, as we don't yet support `Configils`. However, this restored the following `Functions` by using our aforementioned `Operation` based system:
* `AddCard`
* `AddCards`
* `ParseCard`
* `ParseCards`
* `RemoveCard`
* `RemoveCards`

This works because of a Property seen below:
```c#
[MethodImpl(MethodImplOptions.NoInlining)]
```

This property allows us to get a copy of the `Calling Assembly`, that way we can track relavent information to track a `API Call` back to its `Originating Plugin` and by extension sort the `Cache` to be based upon that `Plugin`.

### New Type: Tribes
Well not new, it was previously supported by `Stable` but we now support `Tribes` under `Nightly`. This new functionality is the same as how `Stable` handled them, but may be expanded with a `DisplayName` and a `Description` field when the `API` update drops.

Note in present Modification cannot handle `Vanilla Tribes`, this is due to limitations with the `API`, in which `JSONLoader` is built atop of.

### Other Changes
We also improved the `LintingTools` massively, which now allows it to handle things such as `Minified JSON` instead of tripping over its own coords when it encounters one. Note `PrettifiedJSON` is still heavily preferred as the `LintingTools` were built around `PrettifiedJSON`, through this process we also enabled the `LintingTools` to be capable of handling Escaped Characters that otherwise would mess up the `Linter`. We also updated `Integer Validation` to be `RegEx` based that way we ensure the Integer is a valid `Integer` based on `JSON`'s normal `schema` handling.

### Testing
Alongside the development process of this update, we added in a `Testing Class` to the `Shell`. This `Testing Class` is configurable via the `Nightly` Config. This allows us to ensure that our Loader is working correctly and up to our expectations.

Through it, we can catch a ton of bugs easily that could occur from something being changed at random. The `Tester` currently includes 68 `Tests` during `Nightly`'s Startup, and another 17 `Tests` related to Reloading `Nightly`. The amount of Test's will increase as `Nightly` grows and matures. 

Within this Update we have verified that all `Tests` were successful, it also helped us to catch some bugs, such as `Duplicate Handling`, and `Starter Deck` related `Modifications`.

These Tests were targeted at the following sectors:
* The Operability between the `OLD` and `New` API's, namely to see how well they work with each other.
* The `Operation`'s related to Supported `Types` of our `Loader`.
* The Resolution of `Circular Dependencies` between `Cards`
* The retention of `Call` Order.
* The Handling related to `Starter Decks`, and `Tribes` within individualized `JSONs`.
* The reutilization of Previously Registered `Images` through the new `Corkboard`
* The rediscovery of `Cached` `API`-Generated `JSON`'s during `Reloads`.
* The prevention of duplicate Info Entries within our Underlying `Lists`.
* The Synchronization of `Starter Decks` within the underlying `API` our `Loader` is built upon.
* The retention of previously Registered `TribeInfo` during `Reloads`.

## 3.0.0-Nightly-0.1.7
* Add Logging related to `ScanImages` related bugs.
* Add Logging for when a image does not load correctly.
* Fix Log Levels called in `FindFiles` to use `AdditionalInformation` instead of `ExtendedInformation`.
* Fix a Bug with the `TranslatableString` Title under `DeckUtils`.
* Fix a Bug with the `texture` field when editing a card under the `JSONLoaderV2` core.
* Fix a Bug with the `fieldsToEdit` enums under the `JSONLoaderV1` core.
* Fix a Bug with the `WriteSchema`'s `HandleAnyOf` to `.ToLower()` the type that is checked after being written as apart of the `AnyOf`.
* Enforce Fallback behaviour across `ScanImages`, and log when an image failed to load via `Texture2D.LoadImage()`, from any of the three paths.
* Did some Stylelinting, and updated the Changelog for version `2.7.0`.

## 3.0.0-Nightly-0.1.6
* Added Translation support to Display Fields.
* Added Schema Generation support for Translation Fields
* Added `TRANSLATABLE` to the tooltip disector.
* Added Structuring related to wiring in the ability for JSONLoader to be translated, the full breadth of this is not available yet.
* DeckUtils actually logs the correct class when loading decks.
* For Cards the Translatables are: `displayedName`, `description`, `defaultEvolutionName`.
* For Decks the Translatables are `title`.
* Early work on `ConfigilsV1Support` Implementation, note it will not run anything related to that early work, it is just there.

## 3.0.0-Nightly-0.1.5
* FIXED `appearenceBehavior` to `appearanceBehaviour` as it was intended for JSONLoader1's documentation.
* We now log when there are files found for CSV and JLDR3 loading that we are not loading them farther because we don't have built-in support for the future data formats yet.
* Reimplemented compatibility for pre-1.7 JSONLoader. We now support the `cost` field again. However, a card may not have both `cost` and `bloodCost` or we will flag it as an error in Linting.
* Fixed our Alternative Name handling to actually add Alternative Names into the Generated Schemas from `WriteSchema`.
* We now support Optional Properties having Alternative Names within the `WriteSchema` handling.

## 3.0.0-Nightly-0.1.4
* Cleaned up some Logging.
* Split Debug Logging into Debug and Verbose.
* Added Optional Logging for Validation Set based Errors.
* Allow Abilities for JSONLoaderV1 and JSONLoaderV2 Cards to Stack.
* Fix ExtendedProperties Related Issues.
* Start working on supporting ConfigilsV1.
* Moved Configuration Initialization to `Awake()`.
* Add Schema Support for `EXTENDS` and `ALTERNATIVES` along with `AlternativeNames`.
* Add some Additional Cleanup to Logging and CSProjs.
* Fixes some Linter Level issues.
* Writer now uses `WritableFieldsExtended` to determine `writableFields` and uses that to determine `Required` and `AllOfRequired`.
  * Note does not currently support Alternatives for Non-Required fields.

## 3.0.0-Nightly-0.1.3
* ~~Note: We cannot implement the OLD JSONLoader API into our design, namely because it lacks the fields neccissary for us to do so, thus the old endpoints won't exist. THIS DOES NOT AFFECT FILE LOADING, THIS API IS EXPLICITLY USED IN THE C# WORLD OF THINGS, IF A MOD LOADS THEIR CARDS THIS WAY CONTACT THEM TO UPDATE TO THE NEW ENDPOINTS.~~ The New API system reimplements hooks to allow us to use the Old Information, it was added in `v3.0.0-Nightly-0.2.0`.
* Implemented JLDR2 Starter Deck Support.
* Updated `FindFiles()` to recursively scan the plugins folder in the case the configured path's aren't found successfully in the Plugin's folder.
* Updated the Wiki links in the README to the correct Wiki for Nightly.
* Properly `ToLower()` AnyOf types.
* Add JLDR2 Card Examples, Add JLDR2 Deck Examples.
* Updated API Reference to 2.24.1, for Starter Deck Support.
* Added Section to Docs on "Fields To Edit" and "Extension Properties" into the README.

## 3.0.0-Nightly-0.1.2
* Fixed Issues with some Logging Referencing the wrong class.
* Makes `modPrefix` a non-required field, if its empty we instead use the Plugins GUID.
* Update any Name References in the JSON Schema to have the option of validating against BaseGameNames as well.
* Fix issue where we were updating cards based on the wrong list, before it was `CardManager.AllCardsCopy`, we now use `CardManager.BaseGameCards` which enables us to modify, we support modded cards via `CardManager.NewCards` (hopefully).
* Added the beginnings of Starter Deck handling into the code, waiting on an API update to push it properly.
* Fix a Linting Issue or two caused by field names being apart of a JSON Item.

## 3.0.0-Nightly-0.1.1
* Added a Shell so that when Nightly is installed we don't load JSONLoaderV2.7.0 or earlier.

## 3.0.0-Nightly-0.1.0
* Fixed Enum Parsing failing for Modded Values within JLDR2 Cards.
* Added a Phase so that JSONLoader can load after all `Awake()` methods are resolved and before all `Start()` methods are resolved, this is tied to the `PlayerLoopSystem`.
* Fixed issue where we weren't intializing Lists when they were potentially uninitialized.
* Allowed empty defaults for `description`, `defaultEvolutionName`, and `description` under the Linter and Writer.
* Likely a few other tweaks, but this should fix a plethora of issues with JLDR2 loading.

## 3.0.0-Nightly-0.0.6
* Fixed JLDR Card Schema refering to Health with `can't be negative or below 0` to `can't be negative or below 1` matching the schema requirements.
* Fixed a similar issue to the above occuring in the CardUtils for JLDR Cards.
* Fixed an issue with JLDR Cards where we don't check for if the Card in the `Evolution`, `IceCube`, or `Tail` was provided by JSONLoader before passing it. If its from JSONLoader we now properly handle it.
* Fixed Defaults for `Temple`, and `CardComplexity` for JLDR Cards not being set.
* Fixed Defaults for `TurnsToEvolve` not being set on a throw.
* Fixed `tailName` and `evolutionName` sets to refer to `name` as they are referred to within the `Evolution` and `Tail` Schemas.
* Updated WriteSchema to use `StartsWith()` rather than `GetIndex()` like we were using before.
* Implemented Writing for `AdditionalProperties` with a Type under WriteSchema.
* Added Validation for the Schema Type `AnyOf[]`.
* Added Variable to TooltipDisector for `AnyOf[]`.
* Added Ability for WriteSchema to write `AnyOf[]`.
* Removed a load of Debug Logging that was irrelevant to the process.
* Reordered how the JLDR Card Loads its properties to match Schema Order.
* Implemented JLDR2 Card's fully, note there may be some lingering bugs.
* Clarified some Debug Lines.

## 3.0.0-Nightly-0.0.5
* Fixed IceCube not loading correctly on boot (it used to check for the wrong depth.)
* Fixes `allJLDRCardsPublic` for automatic updating as cards are loaded.
* Add Non-Debug logging for successful addition of cards.
* Fix potential loading issue due to versioning.

## 3.0.0-Nightly-0.0.4
* Fixed the Image Related Regexes provided under JSONLoaderV1's Card Object.
* Added Ability for Image Paths to be just the FileName, in this case we try to recursively search the Plugin Folder for the image.
* Added Compatibility Option for ensuring older JSONLoader Mods continue to work.
* Defaulted Verbose to False like it was meant to be.
* Updated README.
* Updated Default Routes for finding JSON's.

## 3.0.0-Nightly-0.0.3
* Implemented a JSON Schema Loader.
* Added another Level of Toggleable Logging.
* Adjusted some Level's colors and looks.
* MADE A FULL FLEDGED JSON LINTER.
  * This takes our Schema created by WriteSchema, and the JSON passed in by whatever Utils a JSONLoader Version utilizes. Than with that cross references them and validates the JSON, including Syntax, and value validation.
  * The Linter gives relatively in-depth feedback on how the error can be fixed, even more depth with "AdditionalInformation", "Summary", and "Debug" logging enabled.
  * Keep in mind this Linter is NOT feature complete yet. But it's up to standards with what was needed for `JLDR` or JSONLoaderV1.
* Implemented Utilities for ImageScanning in the class `ScanImages`, with it we support Base64 images, and file images (With relative path support.)
* Updated `FindFiles` and `LoadFiles` to pass the `Plugin` through the system to the relevant loaders.
* Fixed Tooltip Disector to account for `|` appearing within a Regex or Variable.
* Implemented relatively full-fledged working `JLDR` support, it may be rough around the edges, so if you find any bugs please report them in the [Inscryption Modding](https://discord.gg/ZQPvfKEpwM) discord.
* Implemented a CardObject that handles passing `JLDR` cards into the API via `CardManager.New()`.
* This Version marks the beginning of Nightly Releases for JSONLoader, updates will vary based on Maintainer Availability, but ideally faster than the main API that way you can test features in advance.
* Added Exclusion for `_example` in file loading for `.jldr`, `.jldr2`, `.jldr3`, and `.csv`.
* Can now Log to the File as well, we have to do this specially because we Log with `Console.WriteLine()` internally.
* Officially Licensed the Code for JSONLoader Nightly.

## 3.0.0-Nightly-0.0.2
* Implemented Configuration for:
  * JSON Loading Origination Path: 
    * "These paths are case insensitive, and determine where JSON Scripts may be sourced from in order to load. If your a mod maker shipping mods, make a 'plugins' folder in your mods folder, and put a folder in there called 'scripts', this is where your JSON scripts should reside. If you need another path, you can override this value with your mod, we'll provide a system for you to do so."
  * CSV Loading Origination Path
    * "These paths are case insensitive, and determine where CSV Sheets may be sourced from in order to load. If your a mod maker shipping mods, make a 'plugins' folder in your mods folder, and put a folder in there called 'sheets', this is where your CSV Sheets should reside. If you need another path, you can override this value with your mod, we'll provide a system for you to do so."
  * Schema Save Path
    * "This determines where JSON Schemas will be saved to as we create them, this path will be localized to the DLL's folder. You can use '../' to mean go up a folder."
  * Show Verbose Logging
    * "While this value is set to true, this API will show what is happening when its happening."
  * Show Additional Information
    * "While this value is set to true, this API will show a more in depth lense as to what went wrong, and try to help explain why its wrong with links to references."
* Implemented a File Finder based on the `JSON Loading Origination Path` and `CSV Loading Origination Path`. 
* Implemented a Bare-Bones File Loader, this basically takes the Files which were found and passes them to the relevant sections of JSONLoader.
* Implemented a Full-Fledged JSON Schema Writer which can be expanded upon. Related Components:
  * XML Parser; ReadDocumentationFile
  * JSON_Schema; WriteSchema
  * Tooltip_Parser; TooltipDisector
    * Note with this one, the Tooltip Attributes attached to JSON Objects have their own Programming Language in a sense, I'll add the documentation to this versions README under `JSONLoader Maintainer Documentation`.
* Added some Empty Classes which will be apart of the JSON Loading Process including a class setup for the purposes of Linting JSONs and another for Parsing JSONs.
* Added JSONLoaderV1 Support for the Card Object and the start of the handler for actually adding the Cards into the game.
* Revamped the ENTIRE README.md
* Possibly some other stuff I'm forgetting about.

## 3.0.0-Nightly-0.0.1
* Removed API Dlls from the Repository, migrate to TS-Nuget.
* Created the Basic Configuration for the JSON AND CSV Loader API.
* Created Colored Logging for the API using Cecil.ANSI_Utils. (yes while this does add 2 more dependencies, it's useful for color coding our mods logging, as well as formatting it.)
* Began the process of refactoring the system in which JSONLoader will operate with. 
* JSONLoaderOld will be entirely rewritten by the time we're done with it.

</details>

<details>
<summary>JSONLoader 2.0.0 Changelog</summary>

## 2.7.0
* Integrate a new TS-Build bat file to automate package creation for Thunderstore (Supporting runtimes for Windows, Linux, and Mac)
* Refactor Repository to be much nicer for someone wanting to work on it.
* Fix the usings in `Interpreter.cs` under Configils to be all above the namespace.
* Rework the Repositories Dependency System for purposes of Building and making sure we can depend without it going to the Thunderstore Package.
* Add a runner associated with the bat which automatically runs with the correct terminal system. (If your a MAC/LINUX user feel free to make a version of the TS-Build bat file and I can hook it in!)
* Move Examples, Schemas, and anything package related to `Thunderstore-Package-Elements`.
* Rename class `Program.cs` to `Plugin.cs`.
* Upgraded BepInEx related Dependencies, and adopted `BepInEx.AssemblyPublicizer.MSBuild 0.4.3` for publicizing dependency dlls.
* Added a Authors section to the `.csproj` listing all contributors to the JSONLoader GitHub.
* Fixed the `NoWarn` XML Property, and made it universal.
* Prevent NuGet packages from being outputted on Publish/Build, and prevent all dlls except from jsonloader from coming into the Publish Folder (Our TS-Build automatically handles dlls that need to be copied over).
* Change Frameworks to 4.7.2, adopt a proper RootNamespace.
* If `Private` is set to True on a dll it will copy into the build folder when doing a regular net build.
* Believe that covers everything, apologies if anything got missed!

Overall this commit pretty much acts as a refactor of the base repository for a future refactor of the codebase (I'll toss a new branch up for it, plan to rebuild from semi-scratch)

For Thunderstore Packages for this game I'd advise using `netframework4.7.2-win-x64-Release.zip` or `netframework4.7.2-win-x64-Debug.zip` when Uploading.

Debug is basically a Prerelease and Release is a Release. With the setup if `ReleaseMode` is set to anything asides from `Release` it will be treated as `Prerelease`/`Debug`

When doing GitHub releases I'd advising taking all zips of the Prerelease or Release Net folder into the downloads section ^^

If you have any questions contact `@thincreator3483` on discord.

Also this was tested fully locally to ensure everything worked, the only thing that doesn't is @JamesVeug's Export Utilities I'm not sure why its broken.

## 2.6.0
- Added JLDR2 support for regions
- Added JLDR2 support for power stats
- Added JLDR2 support for traits
- Added JLDR2 support for items
- Added JLDR2 support for bottled cards
- Moved exported JLDR2 content to Example folder
- Fixed exporting cards not exporting all details (including localization)
- Fixed localization not working on cards/sigils... etc
- Added more json support
  - Can now embed textures in json using `base64:` prefix
  - float, color, vector2, all Array types, private serialized fields and public properties
  - Incorrectly named fields will now log to console and suggest the correct name
  - Errors resulting from loading a .jldr2 file will show which file caused it now
  - Fixed JSONLoader not loading anything else if 1 configil errors
- Configils
  - Now supports localization (Abilities, Special Abilities and Stat Icons)
  - Fixed a bug where configils will break if abilityBehaviour is not specified
  - Fixed OnLoad and OnHealthLevel not working
  - Fixed Behaviours not running when a card is attacked and killed
  - Fixed Change Appearance not working
- New features added to the API
  - Mods can now add custom variables to configils
  - Mods can now add custom actions to configils
  - Mods can now add file name extension exceptions (for example a mod can make jsonloader not load any files ending with "_theme.jldr2")

## 2.5.4
- made it so JSONLoader now loads files that end in "_example.jldr2"
- made it so JSONLoader now ignores the "Examples" folder instead of the whole JSONLoader folder

## 2.5.3
- fixed abilityLearnedDialogue
- rewrote buffCards (again) to make it cleaner and work faster
- added the changeAppearance field which has this format:
    ```
    "changeAppearance": [{
    "changePortrait": "portrait.png",
    "changeName": "Elder ([BaseCard.Info.displayedName])",
    "addDecals": [ "decal1.png", "decal2.png" ],
    "removeDecals": [ "decal3.png", "decal4.png" ]
    }]
    ```
- added the OnDamageDirectly trigger which triggers when a card deals direct damage to the opponent, it has two variables [HitSlot] and [DamageAmount]
- added the [DeathSlot] variable to the OnPreKill and OnPreDeath triggers
- added a field called isPermanent to buffCards
- made buffCards and transformCards point the camera at the hand instead of the board if the card that they're modifying is in the hand
- added a function called SetVar which has this format: SetVar('function_name', 5) (currently gets resets after all actions caused by the current trigger have happened, but i will try to fix that later though)
- added support for comments in any jldr2 file, comments are to be used in this format:
    ```
    //This changes the appearance of a card
    "changeAppearance": [{
    "changePortrait": "portrait.png", //This changes the portrait of the card
    "changeName": "Elder ([BaseCard.Info.displayedName])", //This is just like evolve!
    "addDecals": [ "decal.png" ] //And last but not least i add a decal to the card here
    }]
    ```
- fixed generated variables causing an error if one of their variables were null
- updated NCalcExtensions to the latest version
- made it so all fields in configils can be empty or only whitespace without it causing an error
- cleaned up some code
- rewrote the readme and some file names for better consistency
- updated the card names file, changelog and the configils documentation

### Changes made by James in this Release <3
- fields in JSONLoader are no longer case sensitive and can be upper or lower case to avoid errors.
- Tribe file extensions now support tribe.jldr2 and tribes.jldr2 to avoid errors.
- Fixed reload and export hotkeys inverted.
- Fixed JSONLoader not loading cards with non-english characters.

## 2.5.2
- Fixed Emissions not working
- Fixed mods with a custom tribe failing to load
- Fixed cards overriden with JSON missing fields that aren't specified
- Fixed Configils breaking due to parameters not being parsed correctly
- Exposed hotkeys as configs to fit individual needs. (See config for more info)
- _example cards are ignored yet again (This wasn't meant to be removed)

## 2.5.1
- Fixed Encounters throwing errors when importing cards form mods
- Incorrectly named cards will now throw an error and suggest names of similarly named cards.
- Errors in .jldr2 files now log more information when they occur.

## 2.5.0
- Bumped API requirement to 2.18.2
- Added custom mask support (With example .jldr2 and .schema!)
- Added custom language support (With example .jldr2 and .schema!)
- Added translation support for cards using *displayName* and *description*.
- Added support for overriding existing encounters
- Added hotkey to export all compatible content to .jldr2  (Left Control + Right Control + X)
- Added config to enable verbose logging to help debugging
- Added Tribe .jldr2 example
- Reduced the amount of times JSONLoader looks for files when starting the game
- Moved Change notes from Readme to ChangeLog.md
- Updated 8 Fucking bears card example. Includes custom tribe example

## 2.4.5 (configil patchnotes)
- rewrote and cleaned up a ton of code
- added the triggers: OnPlayerStartOfTurn, OnOpponentStartOfTurn, OnPlayerEndOfTurn and OnOpponentEndOfTurn
- fixed retainMods removing the evolve sigil from the card because of some left over code from evolve
- added targetCard to the card object
- fixed a bug where the game would softlock when infused was not set in addAbilities
- fixed targetCard only working with singular variables and not with things like functions, this does mean that targetCard will now require variables to be encased in parentheses to enable NCalc
- fixed a bug where if you set one sigil to be infused in addAbilities that it would make all infused
- changed removeAbilities to now be a list in this format:
    ```
    "removeAbilities": [{
    "list": "",
    "name": "",
    "all": ""
    }]
    ```
- added a new field to removeAbilities called "all", when this field is set to true all instances of a sigil will be removed from a card instead of just one (this also means that the default for removing sigils isn't removing all instances of that sigil anymore, but now just one)
- added a new field called "list" to both addAbilities and removeAbilities, this field can be set to any list and will add/remove any sigils from that list from the targeted card
- added a "damageSource" field to damageCards which functions like targetCard but changes what card the game will think the damage came from, this field can be set to "null" to have there be no damage source
- changed gemCost in activationCost to be gemsCost instead to be in line with the card jldr2's
- added a function called ListContains() which can be used to see if a list contains a certain object
- added a couple of general use functions to check if a card has a certain "modifier" called: HasAbility(card, ability), HasTribe(card, tribe), HasTrait(card, trait) and HasSpecialAbility(card, specialAbility)
- added a couple of functions to get the object of a specific type from it's name: Ability('GuidPlusName'), Tribe('GuidPlusName'), Trait('GuidPlusName') and SpecialAbility('GuidPlusName'). Here's an example of how you could use the Ability() function: (HasAbility([BaseCard], Ability('Submerge')))

(an object is basically just a container with information about something, so for example the object of a sigil contains things like: the name, the guid, the description, the metacategories etc.)

## 2.4.3
- Actually added the file now

## 2.4.2
- Readded an important file that i deleted because i thought it wasn't important :P

## 2.4.1
- Fixed the patchnotes

## 2.4.0 (configil patchnotes)
- Added a maxEnergy field to gainCurrency (coded by UwUMacaroniTime)
- Made configils run much faster and have better performance (coded by kelly betty)
- Fixed any errors relating to a sigil trying to access the card that it is on after it has died or has been removed from the board
- Fixed the passive trigger spamming the console and cards dying when their attack was set to 0 when using the passive trigger
- Fixed gainCurrency foils only being visual and not actually increasing the foil amount
- Added a [DamageAmount] variable to both OnStruck and OnDamage
- Fixed runOnCondition not working for sendMessage
- Added two new variables [card.TemporaryMods] and [card.AllAbilities]

## 2.3.0
- Added talking card support!

## 2.3.0
- Added talking card support!

## 2.2.4
- Added gramophone support

## 2.2.3
- Added encounter support
- Removed the [PlayerSlot()] and [OpponentSlot()] variable and replaced it with the GetSlot() function with this format:
  GetSlot(index, isOpponentSlot, fields)
  (fields is everything that you would have after the first dot of the original variable in single quotation marks)
- Fixed a ton more configil bugs

## 2.2.2
- Added tribe support

## 2.2.1
- Added card and sigil reloading and fixed a ton of bugs with configils

## 2.2.0
- Added API for adding cards

## 2.1.1
- Added configils (made by Lily#7394)

## 2.1.0
- Added starter deck support with help from Lily

## 2.0.1
- Fixed a defect with converting JLDR to JLDR2 as it relates to editing base game cards
- Base game cards are now edited directly instead of using the event. This fixes issues where copies of those cards still existed in other places but wouldn't get properly edited (example: Pack Rat).

## 2.0.0
- Rewritten to be compatible with API 2.0

</details>

<details>
<summary>JSONLoader 1.0.0 Changelog</summary>

## 1.7.2
- Added check for "_example" on the end of file name to remove example files from loading

## 1.7.1
- Fixed discrepancies in ancillary files

## 1.7.0
- Fixed error when assigning temple on custom cards
- Removed TestDeck to be released as an individual mods
- Support for customSpecialAbilities in API v1.12
- Support for mod manager with custom .jldr extension on card files
- cost changed to bloodCost in accordance with API
- Refactored JLUtils into clearer classes
- Removed redundant variables (evolve_evolutionName, etc.)
- Alphabetized Card Names.txt
- Made Enums.md more infomrative

## v1.6.1
- Fixed error if abilities array is present but empty

## v1.6.0
- Added support for adding custom abilities implemented by other mods

## v1.5.3
- Changed default "metaCategories" to be an empty list
- Added ChangeLog.md

## v1.5.0
- Compatability patch for InscryptionAPI v1.11
- Refactored Code:
  + Error checking no longer uses exception handling to funciton
  + Game will load default deck if the names in the config for testdeck don't exist
  + baseHealth and metaCategories are handled before the call to NewCard.Add to avoid bloat in the function call
  + Removed Evolve/Tail/IceCubeParams handling to utilise API's handling of those aspects instead
  + Added ErrorUtil to better help with error logging
  + Made use of new json parser to read in Evolve/Tail/IceCubeData from json objects

## v1.4.0
- Changed json parser from Unity's JSONUtility to TinyJson

## v1.3.11
- Fixed error with png check

## v1.3.10
- Added check for textures being png files

## v1.3.9
- Fixed bug where textures were being assigned wrong

## v1.3.8
- Fixed bug where "altTexture", "pixelTexture" and "titleGraphic" were being set to "texture"

## v1.3.6
- Fixed linking error from update v1.3.5
  Refactored Code:
  + Seperated EvolveData, TailData, and IceCubeData into their own files and gave them functions to handle their own generation and conversion to Param varients
  + Added class CDUtils to seperate the data from card adding/editing funcitons
  + seperated ExtensionUtils into it's own file

## v1.3.5
- Compatablity patch for InscryptionAPI v1.10
- Refactored code:
  + CardData has it's own file
  + Dicts has it's own file
  + EvolveData, TailData, and IceCubeData are now in their own file together
  + JLUtils was created to host utility functions like assignment helpers and validity checks

## v1.3.3
- updated error logging for user

## v1.3.2
- Added ability to edit existing cards with the use of "fieldsToEdit" with example card *OP-ossum.json*
- Added better error logging for user

## v1.2.1
- Compatablity patch for InscryptionAPI v1.8

## v1.2.0
- Added validity check for TestDeck cards
- Added functionality for:
  + EvolveParams via "evolve_evolutionName" & "evolve_turnsToEvolve"
  + TailParams via "tail_cardName" & "tail_tailLostPortrait"
  + IceCubeParams via "iceCube_creatureWithin"
- Patched LoadScreenManager.LoadGameData and ChapterSelectMenu_OnChapterConfirmed to facilitate above implementation
- Minor refactor of NewCard call

## v1.1.1
- Added ability to use strings for the enum values on a card
- Added ability to add cards to starting deck using config file in order to test functionality

## v1.0.1
- Fixed issue with hard coded file paths

## v1.0.0
- Handles cards that don't use:
  + EvolveParams
  + TailParams
  + IceCubeParams

</details>