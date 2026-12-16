using Content.Shared._Starlight.Language;
using Content.Shared._Starlight.Speech;
using Content.Shared.Radio;

namespace Content.Server._Starlight.TextToSpeech;

public sealed class RadioSpokeEvent : EntityEventArgs
{
    public RadioChannelPrototype Channel { get; set; } = null!;
    public EntityUid Source { get; set; }

    /// <summary>
    /// The entity that transmitted the message, e.g. a headset or intercom.
    /// </summary>
    public EntityUid RadioSource { get; set; }

    /// <summary>
    /// The unescaped name listeners saw: voice masks and anonymous channel aliases applied.
    /// </summary>
    public string Speaker { get; set; } = string.Empty;

    public SpeechMessage Message { get; set; } = null!;

    public LanguagePrototype Language = null!;
    public bool SuppressTTS { get; set; } = false;
    public EntityUid[] Receivers { get; set; } = null!;
}
