// CYOATests/MessageParityTests.cs
using System.Text.Json;
using System.Text.RegularExpressions;

/// <summary>
/// Guards every supported language against drifting out of step with English.
///
/// A missing key degrades gracefully — GetMessage returns "[key]" — but a key whose
/// translation dropped a "{0}" throws a FormatException at the moment the string is
/// used, for that language only. Counting keys does not catch that, so placeholders
/// are compared as sets, per key.
///
/// Languages are enumerated from language_data.json itself, so a fifth language is
/// covered the moment it is added, without editing this file.
///
/// What this cannot catch: an input map that resolves to the right set of canonical
/// values through the wrong keys — an Italian raceMap sending "umano" to Elf and
/// "elfo" to Human has an unchanged value set. Catching that needs per-language
/// knowledge of what each word means, which is the translation review this test is
/// not a substitute for.
/// </summary>
[TestClass]
public class MessageParityTests
{
    private const string ReferenceLanguage = "English";

    /// <summary>Sections keyed by the same string in every language.</summary>
    private static readonly string[] SharedKeySections =
    {
        "dictionary",
        "displayRaceMap",
        "displayOccupationMap",
        "displayWeaponMap"
    };

    /// <summary>
    /// Sections keyed by localized player input ("humano", "guerrero"), so their keys
    /// differ between languages by design. What must match is the set of canonical
    /// English values they map onto — the values Player and Game switch on.
    /// </summary>
    private static readonly string[] CanonicalValueSections =
    {
        "raceMap",
        "occupationMap"
    };

    private static readonly string[] AllSections =
        SharedKeySections.Concat(CanonicalValueSections).ToArray();

    /// <summary>
    /// Matches a composite format item, including one carrying an alignment or format
    /// specifier ("{0,-10}", "{0:N0}"). The "{{" and "}}" alternatives come first so an
    /// escaped brace is consumed as an escape rather than read as a placeholder — a
    /// literal "{{0}}" prints "{0}" and formats nothing.
    /// </summary>
    private static readonly Regex PlaceholderPattern =
        new Regex(@"\{\{|\}\}|\{(?<index>\d+)(?:[,:][^}]*)?\}", RegexOptions.Compiled);

    private static JsonDocument LoadLanguageData()
    {
        string jsonPath = Path.Combine(AppContext.BaseDirectory, "language_data.json");

        // Thrown rather than asserted: the DynamicData source below runs at discovery
        // time, where an Assert has no test to fail.
        if (!File.Exists(jsonPath))
            throw new FileNotFoundException(
                $"Could not find the language file at '{jsonPath}'. " +
                "Make sure language_data.json is copied to the test output directory.", jsonPath);

        return JsonDocument.Parse(File.ReadAllText(jsonPath));
    }

    /// <summary>Every language in the file except English, one per test case.</summary>
    public static IEnumerable<object[]> TranslatedLanguages()
    {
        using JsonDocument doc = LoadLanguageData();

        foreach (JsonProperty language in doc.RootElement.EnumerateObject())
        {
            if (!string.Equals(language.Name, ReferenceLanguage, StringComparison.OrdinalIgnoreCase))
                yield return new object[] { language.Name };
        }
    }

    private static JsonElement GetLanguage(JsonDocument doc, string language)
    {
        Assert.IsTrue(
            doc.RootElement.TryGetProperty(language, out JsonElement section),
            $"Language '{language}' is missing from language_data.json.");

        return section;
    }

    private static Dictionary<string, string> GetSection(JsonElement language, string languageName, string sectionName)
    {
        Assert.IsTrue(
            language.TryGetProperty(sectionName, out JsonElement section),
            $"Section '{sectionName}' is missing from the '{languageName}' entry in language_data.json.");

        var result = new Dictionary<string, string>();

        foreach (JsonProperty entry in section.EnumerateObject())
            result[entry.Name] = entry.Value.GetString() ?? string.Empty;

        return result;
    }

    private static SortedSet<int> PlaceholdersIn(string text)
    {
        var indices = new SortedSet<int>();

        foreach (Match match in PlaceholderPattern.Matches(text))
        {
            // Skipped when the match was an escaped brace, which captures no index.
            if (match.Groups["index"].Success)
                indices.Add(int.Parse(match.Groups["index"].Value));
        }

        return indices;
    }

    private static string FormatPlaceholders(IEnumerable<int> indices)
    {
        var formatted = indices.Select(index => $"{{{index}}}").ToList();
        return formatted.Count == 0 ? "none" : string.Join(", ", formatted);
    }

    [TestMethod]
    public void LanguageData_ContainsMoreThanJustEnglish()
    {
        // Guards the guard: if language enumeration ever returned nothing, every
        // parity test below would vacuously pass.
        Assert.IsTrue(TranslatedLanguages().Any(), "No languages other than English were found.");
    }

    /// <summary>
    /// The named sections of English and of one other language, side by side. The
    /// entries are copied out, so the parsed document does not outlive this call.
    /// </summary>
    private static List<SectionPair> SectionPairs(string language, string[] sectionNames)
    {
        using JsonDocument doc = LoadLanguageData();

        JsonElement english = GetLanguage(doc, ReferenceLanguage);
        JsonElement translated = GetLanguage(doc, language);

        return sectionNames
            .Select(name => new SectionPair(
                name,
                GetSection(english, ReferenceLanguage, name),
                GetSection(translated, language, name)))
            .ToList();
    }

    private record SectionPair(
        string Name,
        Dictionary<string, string> English,
        Dictionary<string, string> Translated);

    [TestMethod]
    [DynamicData(nameof(TranslatedLanguages), DynamicDataSourceType.Method)]
    public void LanguageData_HasEverySection(string language)
    {
        using JsonDocument doc = LoadLanguageData();
        JsonElement translated = GetLanguage(doc, language);

        foreach (string sectionName in AllSections)
        {
            Assert.IsTrue(
                translated.TryGetProperty(sectionName, out _),
                $"{language}: section '{sectionName}' is missing.");
        }
    }

    [TestMethod]
    [DynamicData(nameof(TranslatedLanguages), DynamicDataSourceType.Method)]
    public void LanguageData_KeyedSectionsHaveTheSameKeysAsEnglish(string language)
    {
        foreach (SectionPair section in SectionPairs(language, SharedKeySections))
        {
            List<string> missing = section.English.Keys.Where(key => !section.Translated.ContainsKey(key)).OrderBy(key => key).ToList();
            List<string> extra = section.Translated.Keys.Where(key => !section.English.ContainsKey(key)).OrderBy(key => key).ToList();

            Assert.AreEqual(0, missing.Count,
                $"{language}: section '{section.Name}' is missing key(s) present in English: {string.Join(", ", missing)}.");

            Assert.AreEqual(0, extra.Count,
                $"{language}: section '{section.Name}' has key(s) English does not have: {string.Join(", ", extra)}.");
        }
    }

    [TestMethod]
    [DynamicData(nameof(TranslatedLanguages), DynamicDataSourceType.Method)]
    public void LanguageData_InputMapsResolveToTheSameCanonicalValuesAsEnglish(string language)
    {
        foreach (SectionPair section in SectionPairs(language, CanonicalValueSections))
        {
            var englishValues = new SortedSet<string>(section.English.Values);
            var translatedValues = new SortedSet<string>(section.Translated.Values);

            List<string> missing = englishValues.Except(translatedValues).ToList();
            List<string> extra = translatedValues.Except(englishValues).ToList();

            Assert.AreEqual(0, missing.Count,
                $"{language}: section '{section.Name}' never resolves to canonical value(s): {string.Join(", ", missing)}.");

            Assert.AreEqual(0, extra.Count,
                $"{language}: section '{section.Name}' resolves to canonical value(s) English does not use: {string.Join(", ", extra)}.");
        }
    }

    [TestMethod]
    [DynamicData(nameof(TranslatedLanguages), DynamicDataSourceType.Method)]
    public void LanguageData_KeyedSectionsHaveTheSamePlaceholdersAsEnglish(string language)
    {
        foreach (SectionPair section in SectionPairs(language, SharedKeySections))
        {
            foreach (KeyValuePair<string, string> entry in section.English)
            {
                if (!section.Translated.TryGetValue(entry.Key, out string? translatedText))
                    continue; // Reported by LanguageData_KeyedSectionsHaveTheSameKeysAsEnglish.

                SortedSet<int> expected = PlaceholdersIn(entry.Value);
                SortedSet<int> actual = PlaceholdersIn(translatedText);

                Assert.IsTrue(expected.SetEquals(actual),
                    $"{language}: section '{section.Name}', key '{entry.Key}' has placeholders {FormatPlaceholders(actual)} " +
                    $"but English has {FormatPlaceholders(expected)}. A mismatch throws a FormatException when the string is used.");
            }
        }
    }
}
