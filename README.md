# Hotswap
*It's just a Dictionary<(ulong, ulong), string>, how long could it take?*

Hotswap is a localization system for Unity 6.0 that allows you to create, track, and update strings that can be dynamically updated to translations during runtime. **I created it for a university project**, and it's presented here because I'm quite happy with how it turned out. **I do not recommend you use it in an actual production project.** Unity has a built-in translation system you should use instead, probably.

## How it works, briefly 

Hotswap stores the original text of strings and their metadata in a single project-wide [Corpus](#corpus-scriptableobject) asset. Translations are imported from a JSON format as [Canon](#canon-scriptableobject) assets. You access translated strings in your MonoBehaviors and VisualElements with a combination of serialized `TranslatedString`s and `IHotswapStringsChangedHandler`. Hotswap also provides an editor window to manage strings and translations.

## License
The code and example project of Hotswap is licensed under the [MIT license](LICENSE.txt).  
The icon assets used in this project are licensed under [Creative Commons Attribution-NonCommercial 4.0 International](Hotswap/Packages/com.lumiasoftworks.hotswap/Editor/Icons/LICENSE.txt).


## Using Hotswap

Hotswap is an [Embedded Unity Package](https://docs.unity3d.com/6000.0/Documentation/Manual/upm-embed.html), which means it resides in `Packages/com.lumiasoftworks.hotswap/`. This folder can be copied into any Unity project's Packages folder to use Hotswap in that project.

Hotswap can be set up and used either "top-down" by creating strings and then assigning them, or "bottom-up" by directly creating strings at their use site. I personally recommend the "bottom-up" approach first but you can use a mix of either in your project.

You can read the following Quick-Start Guide for a tutorial on using Hotswap in a new project, or skip to [What's Included and More About Hotswap](#whats-included-and-more-about-hotswap) to learn more about the components of Hotswap itself.

### Quick-Start Guide 
This is a quick list of steps to guide you through a basic use of Hotswap, using it in the recommended "bottom-up" method:
1. Create a `MonoBehaviour` with a serialized (`public` or `[SerializeField] private`) `TranslatedString` field.
2. Implement the `IHotswapStringsChangedHandler` interface, create `public void OnHotswapStringsChanged()`, and use the `.CurrentValue` of your `TranslatedString` in it. Hotswap calls this method on all enabled objects whenever the translation changes.
3. Hotswap won't automatically call `OnHotswapStringsChanged` when your MonoBehaviour is created, so you'll typically also need to use the `.CurrentValue` of your `TranslatedString` during `Start` or `OnEnable`. In most cases, you can directly call your `OnHotswapStringsChanged` implementation from one of these methods. 
4. Once you've set up your TranslatedString, you need to give it original text. Add the MonoBehaviour to a GameObject, and head to its Inspector. You'll see your TranslatedString as a field with a `Existing...` and `New` button. Tap `New`, and Hotswap will guide you through creating and assigning the default Corpus asset. All your original text is stored there.
5. After creating a new string, you can directly edit it in the Inspector window for your MonoBehaviour. Setting the text here changes it in your Corpus asset. You can also set a comment with the "Comment" foldout.
6. Once you've created one or more strings, you can open the **Strings and Translations** window (Window > Hotswap > Strings and Translations) to view them all.
7. The Strings and Translations window allows you to create translations for your strings. Use the `New...` button next to the translation field to create one.
8. After creating the asset, it'll be automatically selected for editing. You can edit the text in the Translation column then hit `Save` at the top to save translations.
9. You're now done! Your translation will be imported as a **Canon** asset, which you can assign to serialized fields to access at runtime. To change languages, call `HotswapRuntime.SetLanguage(canon);` from any object on the main thread. You can call `HotswapRuntime.SetLanguage(null);` to switch back to the default translation.

### Other ways to use Hotswap

Hotswap is intentionally flexible. You can open the Strings and Translations window even before creating your Corpus if you'd like to first create your strings there before assigning them to TranslatedStrings. An abridged tutorial on using Hotswap like this follows:
1. Open the **Strings and Translations** window (Window > Hotswap > Strings and Translations).
2. Click the **`+`** button on the bottom-right of the list, and follow the guidance to set up your Corpus.
3. Fill in the string values and comments if needed.
4. Go to the Inspector for any supported serialized type that uses `TranslatedString`, and click `Existing...`.
5. Type to search, or hit `Display all`, then select a string to assign it to the field.

You can also create Hotswap assets from the Create menu. This can be useful if you want to quickly create multiple translations in the same folder. Translations created this way are created with the currently set default Corpus as their base.

While not fully supported at the moment, Hotswap technically also allows you to load multiple partial "translations" at the same time. You can use `HotswapRuntime.PushOverrideCanons` and `HotswapRuntime.ClearOverrideCanons` to add more than one Canon. The order of string resolution is:
1. OverrideCanons, in order of latest pushed to first pushed.
2. The language set from `.SetLanguage`, if not null.
3. The default Corpus, set in project settings.

I have no idea what you might want to use this for, but you uh. can. *You can **NOT** use more than one Corpus at the moment.*

### Updating Translations

Translation Canons are stored on disk as `.hstranslation` files, which contain a JSON object designed to allow you to edit translations outside of Unity. Only the translated text for a particular string ID are imported from this file, the rest of the data is copied from the default Corpus and is intended to provide context to whatever program is editing the `.hstranslation` file. **If you modify your Corpus (for example, by adding, removing, or updating the original text and comment of strings), you will need to update these files by pressing `Sync All` in the Strings and Translations window.** (saving translations individually also works.) This is only needed if you intend to edit these files outside of Unity.

### Format Strings

While technically not tested and thus "unsupported" at the moment, `TranslatedString` has a mirror type in `TranslatedFormatString`, which provides a simpler way to `String.Format` `TranslatedString`s. In the future, the Select String window will also filter strings based on if they're marked as format strings.

## What's Included and More About Hotswap

All copies of Hotswap come standard with one main Editor Window (Window > Hotswap > Strings and Translations), two main ScriptableObjects, a Project Settings page, a core type with a Property Drawer (TranslatedString), and an interface (IHotswapStringsChangedHandler), Hotswap also contains many more minor helper and utility elements, including more editor UI, internal ScriptableObjects, and even a VisualElement!

### Strings and Translations (EditorWindow)
This is the main EditorWindow hotswap provides. You can access it at Window > Hotswap > Strings and Translations. 

By default, the window displays strings and their comments from your default Corpus. You can create and remove strings with the **`+`**/**`-`** buttons on the bottom right of the list. All changes are automatically saved. 

By selecting (or creating) a Translation Canon with the field on the top, you can also edit and view the translations of strings. You will need to save these manually (as they are imported assets). You can't swap translations if you have unsaved changes. Press the `Save` button to save, as ⌘/Ctrl+S is reserved by Unity. You can press `Sync All` to update the original text and list of strings in your Canons for editing in external programs. While a Canon is selected, any strings that are translated in the Canon but which don't exist in the Corpus (for example, because they were removed) are available in the "Unused" tab, where you can clean or restore them.

The list of strings can be filtered by typing in the search bar on the top. Original Text, Comment, and ID are searched, but **The Translation column is not**. 

You can rearrange strings in your Corpus while not searching by dragging them. This is purely visual and has no effect on how Hotswap acts during gameplay, though the strings in synced `.hstranslation` files are saved in this same order (see [Canon](#canon-scriptableobject) for details).

You can tap `Settings` on the top-left of the window to quickly get to Hotswap's Project Settings. ...Setting. The one project setting; default Corpus.

### Corpus (ScriptableObject)
Hotswap stores the list of strings along with their metadata (ID, comment, etc) in a Corpus asset. Generally, you only have one per project, and Hotswap ignores all Corpora that aren't set as the default in Project Settings. Corpus assets don't have an Inspector at the moment, but you can view and edit the current default in the Strings and Translations window. The temporary Inspector Corpus assets use has a button to set the Corpus as default and open Strings and Translations.

### Canon (ScriptableObject)
Translation Canons store the translations of strings from your Corpus, and represent a single "language". Canons aren't created like traditional ScriptableObject assets, instead they're imported from `.hstranslation` files using a ScriptedImporter. You can view and edit them in the Strings and Translations window. 

`.hstranslation` files are simple human-readable JSON files which contain a copy of the strings and their metadata from your Corpus, allowing other people and programs to edit the translations without needing Unity or your entire Unity project.

### Hotswap Project Settings (ScriptableSingleton)
Hotswap stores project settings inside a `ScriptableSingleton` persisted to `ProjectSettings/Hotswap.asset`. There's a single setting, the default Corpus, which you can edit at Project Settings > Hotswap (via a SettingsProvider).

### TranslatedString (struct)
This is the core type for interacting with Hotswap-managed strings at runtime. TranslatedStrings store a `TranslationID` and provide a `.CurrentValue` to get the actual string in the current translation. 

`TranslatedString` has a CustomPropertyDrawer allowing you to manage the ID and set the original text and comment. Tap `New` to create a new string in your default Corpus, or tap `Existing...` to display the search window and assign an existing string. You can reset/unset the field by clicking "Unset field" in the `Existing...` search window, though there's not really any reason to do this.

You can use serialized `TranslatedString`s from a `MonoBehavior`, `ScriptableObject`, or `VisualElement`, where it's fully supported in UXML.

There's also a mirror struct in `TranslatedFormatString`, allowing you to more easily `String.Format` the current value of a string, as well as in the future filter the existing strings result list for only strings marked as format strings. You cannot use `TranslatedFormatString` in UXML or `VisualElement`s at the moment.

### IHotswapStringsChangedHandler (interface)
The entire `IHotswapStringsChangedHandler` interface has a single method:
```c#
public interface IHotswapStringsChangedHandler
{
	public void OnHotswapStringsChanged();
}
```
When you change languages, Hotswap will dynamically crawl all MonoBehaviours in your scene, and call this method on any that implement `IHotswapStringsChangedHandler`. This is slow so typically you'd have objects register to some sort of list, but because language changes happen so infrequently the overhead of having objects register and unregister themselves is worse than just having the game lag a bit when changing languages.

Hotswap will also collect all enabled UIDocuments and crawl their `VisualElements` to find any `IHotswapStringsChangedHandler`s. VisualElements are *not* Unity Objects, but the vast majority of translated strings in a project will be used in UI, so this allows you to avoid needing to set strings in whatever MonoBehaviour manages your UIDocument.

The end result of this means that you can implement `IHotswapStringsChangedHandler` **both on any MonoBehaviour and on any VisualElement**.

If you do not wish to use `IHotswapStringsChangedHandler`s dynamically, or need to know when strings change from elsewhere, `HotswapRuntime` also has a static `StringsChanged` C# Event.

### HotswapRuntime (static class)

This is how you directly interact with Hotswap during Runtime, mostly using `.SetLanguage`. You can also use `.PushOverrideCanons` and `.ClearOverrideCanons` to load additional Canons over the language and default set. See [Other ways to use Hotswap](#other-ways-to-use-hotswap) for more information.

You normally get strings through `TranslatedString.CurrentValue`, but you can also manually `HotswapRuntime.GetString` or `HotswapRuntime.GetStringOrNull` a `TranslationID`, which you can use to test if a `TranslationID` is valid if you... need to.

### Additional, Minor, or Internal Types
Hotswap contains many more objects which are less important in day-to-day use than the core objects listed above. Most of these are simply part of Hotswap's internals, the more interesting ones are listed below.

#### TranslatedStringLabel (Label, VisualElement)

This is a subclass of the built-in `Label` VisualElement that automatically sets its `text` value to a `TranslatedString`'s `CurrentValue` when the language changes. In UXML, the TranslatedString's ID completely replaces the `text` value.

This is a super useful VisualElement that can be easily swapped in place of a regular `Label` while using UI Toolkit to display translated strings and handle runtime language changes with no additional work. You can even use this fully from the UI Builder with the same PropertyDrawer you use for TranslatedStrings in MonoBehaviors; this means you get all the same string editing, search, and creation capabilities directly in the UI Builder window. I don't know how or why it works I didn't do anything to make it work it just kinda does.

In addition to just being very useful at runtime, `TranslatedStringLabel` also has the unique ability to display its TranslatedString in the editor and UI Builder preview, making it practically identical to the built-in `Label`s for authoring. This is achieved with so many `#if UNITY_EDITOR` statements that it is basically a completely different file between the editor and runtime.

#### HotswapEditorStatic (static class)
This class powers Hotswap's internal live sync system in the editor:
```c#
public static event Action<object> HotswapInvalidated;
public static void Invalidate(object sender)
{
	HotswapInvalidated?.Invoke(sender);
}
```
Practically all Hotswap editor UI subscribes to this event and refreshes itself on invalidation if it's not the sender. This system allows Hotswap's editor UI to react to changes in configuration or values live, and it's pretty cool I'm very happy with it :)

You can test this by simply assigning the same string to two TranslatedStrings on the same object. Changes you make to one field are instantly reflected both in the other and in the Strings and Translations window.

HotswapEditorStatic also holds the setup flow that creates or restores the default Corpus asset when you attempt to do something that needs it.

#### HotswapTranslationFileObject (class)
This class is used by `JSONUtility` to write and read the `.hstranslation` file ""format"" used by `HotswapTranslationFileScriptedImporter` to create Canons. It's also used by the Strings and Translations window to save changes.

#### HotswapStringSelectionWindow (EditorWindow)
This is the window used by the `TranslatedString` property drawers's `Existing...` button. It's displayed as an [Auxiliary window](https://www.foundations.unity.com/patterns/windowing#Auxiliary-Window). I spent an entire day trying to reset my editor's window configuration to figure out what size this displays at by default and did not manage to, so if it's really small or big by default you can resize it.

> **Tip!** The window's list also has an ID column you can show by right-clicking on the table header. The visibility of this column does not effect whether searches search IDs though.

#### TranslationID (struct)
It's just a `System.Guid` but you can serialize it. TranslationID uses `UnsafeUtility.As` to cast between itself and a `System.Guid`, and is actually just two `ulongs` in a trench coat:
```c#
[SerializeField] private ulong guidLow;
[SerializeField] private ulong guidHigh;
```

It uses `[StructLayout(LayoutKind.Sequential)]` but is not network-safe because it doesn't account for the system's endianness. It _is_ serialization safe on a single machine, though, so it works for Hotswap's purposes.


#### TranslationIDBaseField (BaseField\<TranslationID\>)
`BaseField`s are editor `VisualElement`s that are used to provide a control for some type of data. `TranslationIDBaseField` was originally designed just for the PropertyDrawer of TranslatedString, so that it would visually align the label column with the rest of the elements. Yes, there's literally no other way to do that. I tried all of them. Turns out though, `BaseField`s are incredibly useful (despite not being documented :) ) and provide a great design pattern which made many things easier, including the manual binding done in TranslatedString's PropertyDrawer and the string selection window added later.

#### HotswapRuntimeInitializationScriptableObject (ScriptableObject)
Hotswap does not include your default Corpus in your build. Doing so would leak string metadata, which could be extracted by someone from a complete build. This may seem benign, but most people don't really expect that the comment field they set on a string may make it into the final build, and as such they may set it to something potentially sensitive (A comment such as "Main Menu Play Button No DLC" may reveal you plan to make DLC, for example. People also might be less-than-professional with their comments, and you really don't want comments such as "That stupid overpowered item's title" making it into your build.).

Instead, the Hotswap runtime only knows about Canons (which only have a list of strings and their IDs with no metadata). When building, Hotswap compiles your Corpus into a Canon ScriptableObject with a build preprocessor, which also creates a `HotswapRuntimeInitializationScriptableObject` and adds it to your build's preloaded assets. When loaded, `HotswapRuntimeInitializationScriptableObject` provides `HotswapRuntime` with the Canon version of your default Corpus. Hotswap cleans these up with a build postprocessor, but in the event of a failed build `HotswapRuntimeInitializationScriptableObject` actually has a custom inspector with a button allowing you to clean up the resources.

When playing in the editor, Hotswap has an editor-only `RuntimeInitializeOnLoadMethod` which sets up Hotswap with an in-memory Canon from your default Corpus. This is why you can't edit strings while the game is playing.

<br>
<br>
<br>

# The Story
> ***It's just a Dictionary<(ulong, ulong), string>, how long could it take?***

Hotswap was ***SUPPOSED*** to be a quick 1-week project I'd get out of the way before working on other projects. Turns out though, making a user interface is *REALLY COMPLICATED*, who would've guessed?

Hotswap's actual runtime was made very quicky as it is _literally_ just a `List<Dictionary<(ulong, ulong), string>>`:
```c#
private static List<HotswapCanon> canons = new List<HotswapCanon>() {null, null};
```
Looking up a string just goes from the end of the list to all non-null `HotswapCanon`s (which internally are just `Dictionary<TranslationID, string>` but serializable) and picks the first value it finds for a particular ID. Easy and simple. Even `IHotswapStringsChangedHandler`'s mechanics are just two very simple for loops:
```c#
var objects = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
var changeHandlers = objects.OfType<IHotswapStringsChangedHandler>();
foreach (IHotswapStringsChangedHandler handler in changeHandlers)
{
	try
	{
		handler.OnHotswapStringsChanged();
	}
	catch (Exception e)
	{
		Debug.LogException(e);
	}
}

var documents = objects.OfType<UIDocument>();
foreach (UIDocument document in documents)
{
	foreach (IHotswapStringsChangedHandler handler in document.rootVisualElement.Query<VisualElement>().Where(e => e is IHotswapStringsChangedHandler).Build())
	{
		try
		{
			handler.OnHotswapStringsChanged();
		}
		catch (Exception e)
		{
			Debug.LogException(e);
		}
	}
}
```
The entire runtime is literally 116 lines. 

*How much longer could an editor UI take?*

Right so yeah Hotswap took **THREE WEEKS**. Nothing particular even "blocked" it for long or anything UIs just take a lot of work to make them feel not terrible. Did you know Unity has an Undo system? I didn't mention it at all earlier but all Hotswap fields support undoing individual changes (singular letters/edits) while you're typing in them, but collapse to a single big change when they lose focus. This isn't something built in, I had to make it do that to make it more bearable to use. There's a lot of tiny little UX things you gotta account for when making apparently even the simplest of editor systems. ...Also Unity's Undo system and Unity's list reordering don't work together and you can't do anything to make them work together so I have to manually drop the undo list for a Corpus when you reorder it or else it'll corrupt the list. Thanks Unity Software Inc.

There's a lot of stuff I'd really have liked Hotswap to do but I can't afford to spend more time on it. Notable omissions include:
- The Inspectors for Corpus and Canon objects
- Scanning for unused strings across your whole project
- Static TranslatedStrings you can use directly in an assembly without needing to have a serialized object (though for now you can just make a giant ScriptableObject.)
- Marking strings as format strings or not, and filtering search results by it (that's what that "All" checkbox was supposed to do! Strings actually do have a "formatted" value, but there's no UI to edit it and it isn't used when searching to filter.)
- Canon Metadata, such as "is this language RTL?". You _can_ still support RTL languages in Hotswap right now, especially when using UI Toolkit, you'll just have to keep track of whether you're in a RTL language manually, and the in-editor experience will be suboptimal.
- More string editor metadata, such as allowing you to disable text wrapping in the text box either globally or per string I haven't decided, mark strings as multiline or single line, etc.

Generally though I'm happy with how Hotswap turned out (despite the fact I'm pretty sure it's about as stable and production-ready as a house of cards during a thunderstorm and you can break it in the editor easily probably), which is good because I literally am out of time despite working on it for three weeks straight (minus a few days when I couldn't due to side effects from a medication change).

**Hotswap is 100% human written**. Oh yeah also don't set the default Corpus to `None` while a translation is open in the Strings and Translations window. You'll lose your changes.