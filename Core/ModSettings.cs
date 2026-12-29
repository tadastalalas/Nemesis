using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Nemesis.Data;
using Nemesis.Diagnostics;
using TaleWorlds.InputSystem;

namespace Nemesis.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    // The xml stores names; they are parsed once per Reload. In MCM mode they hold the defaults (fallback values).
    private static HighlightModeType _xmlHighlightMode;
    private static InputKey _xmlKeyboardKey = InputKey.LeftAlt;
    private static InputKey _xmlControllerKey = InputKey.Invalid;

    internal static bool LordTauntsEnabled => _mcm != null ? _mcm.LordTauntsEnabled() : _xml.LordTaunts.LordTauntsEnabled;

    internal static bool HitReactionsEnabled => _mcm != null ? _mcm.HitReactionsEnabled() : _xml.LordTaunts.HitReactionsEnabled;

    internal static bool TournamentReactionsEnabled => _mcm != null ? _mcm.TournamentReactionsEnabled() : _xml.LordTaunts.TournamentReactionsEnabled;

    internal static bool SpeakerNameEnabled => _mcm != null ? _mcm.SpeakerNameEnabled() : _xml.LordTaunts.SpeakerNameEnabled;

    internal static bool SpeakerPortraitEnabled => _mcm != null ? _mcm.SpeakerPortraitEnabled() : _xml.LordTaunts.SpeakerPortraitEnabled;

    internal static bool TrueNobleOpinionEnabled => _mcm != null ? _mcm.TrueNobleOpinionEnabled() : _xml.Relations.TrueNobleOpinionEnabled;

    internal static bool PrisonerReleaseBonusEnabled => _mcm != null ? _mcm.PrisonerReleaseBonusEnabled() : _xml.Relations.PrisonerReleaseBonusEnabled;

    internal static bool HighlightEnabled => _mcm != null ? _mcm.HighlightEnabled() : _xml.HeroHighlight.HighlightEnabled;

    internal static HighlightModeType HighlightMode => _mcm != null ? _mcm.HighlightMode() ?? _xmlHighlightMode : _xmlHighlightMode;

    internal static InputKey KeyboardKey => _mcm != null ? _mcm.KeyboardKey() ?? _xmlKeyboardKey : _xmlKeyboardKey;

    internal static InputKey ControllerKey => _mcm != null ? _mcm.ControllerKey() ?? _xmlControllerKey : _xmlControllerKey;

    internal static int HighlightDistance => _mcm != null ? _mcm.HighlightDistance() : _xml.HeroHighlight.HighlightDistance;

    internal static bool ShowNames => _mcm != null ? _mcm.ShowNames() : _xml.HeroHighlight.ShowNames;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every game start.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
                _mcm = mcm;
            else
                NemLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        if (_mcm == null)
            _xml = LoadFromFile();

        ParseXmlNames();
        NemLog.Debug("Settings read from " + (_mcm != null ? "MCM" : ModInfo.ConfigurationFileName) + ".");
    }

    // Unknown names fall back to the default in memory only; the file keeps what the player typed.
    private static void ParseXmlNames()
    {
        ModConfiguration.HeroHighlightSection highlight = _xml.HeroHighlight;

        if (!HighlightModeOption.TryParse(highlight.HighlightMode, out _xmlHighlightMode))
        {
            WarnUnknownValue(nameof(highlight.HighlightMode), highlight.HighlightMode, ModConfiguration.HighlightModeDefault);
            HighlightModeOption.TryParse(ModConfiguration.HighlightModeDefault, out _xmlHighlightMode);
        }

        _xmlKeyboardKey = ParseKey(nameof(highlight.KeyboardKey), highlight.KeyboardKey, ModConfiguration.KeyboardKeyDefault);
        _xmlControllerKey = ParseKey(nameof(highlight.ControllerKey), highlight.ControllerKey, ModConfiguration.ControllerKeyDefault);
    }

    private static InputKey ParseKey(string settingName, string? value, string defaultName)
    {
        if (KeyOptions.TryParse(value, out InputKey key))
            return key;

        WarnUnknownValue(settingName, value, defaultName);
        KeyOptions.TryParse(defaultName, out key);
        return key;
    }

    private static void WarnUnknownValue(string settingName, string? value, string defaultName) =>
        NemLog.Warn(ModInfo.ConfigurationFileName + ": unknown " + settingName + " value '" + value + "'. Using the default " + defaultName + ".");

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            NemLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                NemLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            NemLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NemLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            NemLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
