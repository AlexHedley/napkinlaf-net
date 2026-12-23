namespace NapkinLaf.Components;

/// <summary>Describes a tab rendered by <see cref="NapkinTabs"/>.</summary>
/// <param name="Key">A non-empty, unique key for the tab.</param>
/// <param name="Label">The non-empty accessible label for the tab.</param>
/// <param name="Disabled">Whether the tab cannot be selected.</param>
public sealed record NapkinTabItem(string Key, string Label, bool Disabled = false);
