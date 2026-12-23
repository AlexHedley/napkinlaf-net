using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using NapkinLaf.Components;

var services = new ServiceCollection().AddLogging().AddSingleton<IJSRuntime, NoJavaScript>().BuildServiceProvider();
await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

async Task<string> Render<T>(Dictionary<string, object?>? parameters = null) where T : IComponent =>
    await renderer.Dispatcher.InvokeAsync(async () =>
    {
        var result = await renderer.RenderComponentAsync<T>(ParameterView.FromDictionary(parameters ?? []));
        return result.ToHtmlString();
    });

void Check(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
    Console.WriteLine($"PASS {message}");
}

async Task Reject<T, TException>(Dictionary<string, object?> parameters) where T : IComponent where TException : Exception
{
    try
    {
        await Render<T>(parameters);
    }
    catch (TException)
    {
        Console.WriteLine($"PASS {typeof(T).Name} rejects invalid parameters");
        return;
    }
    throw new InvalidOperationException($"{typeof(T).Name} accepted invalid parameters.");
}

var button = await Render<NapkinButton>(new()
{
    [nameof(NapkinButton.Primary)] = true,
    [nameof(NapkinButton.Disabled)] = true,
    [nameof(NapkinButton.Class)] = "custom",
    [nameof(NapkinButton.AdditionalAttributes)] = new Dictionary<string, object> { ["aria-label"] = "Create idea" }
});
Check(button.Contains("type=\"button\"") && button.Contains("disabled") && button.Contains("primary custom")
    && button.Contains("aria-label=\"Create idea\""), "button preserves native type, disabled state, classes and labels");
await Reject<NapkinButton, ArgumentException>(new() { [nameof(NapkinButton.Type)] = "invalid" });

NapkinTabItem[] items = [new("one", "One"), new("two", "Two", Disabled: true), new("three", "Three")];
Dictionary<string, object?> TabParameters(string? active = null) => new()
{
    [nameof(NapkinTabs.Items)] = items,
    [nameof(NapkinTabs.Label)] = "Details",
    [nameof(NapkinTabs.ActiveKey)] = active,
    [nameof(NapkinTabs.ChildContent)] = (RenderFragment<string>)(key => builder => builder.AddContent(0, $"Panel: {key}"))
};
var tabs = await Render<NapkinTabs>(TabParameters("two"));
Check(tabs.Contains("Panel: one") && Regex.Matches(tabs, "tabindex=\"0\"").Count == 2,
    "disabled selected tab falls back to one enabled tab and its focusable panel");
var tabId = Regex.Match(tabs, "id=\"([^\"]+)\"[^>]+aria-selected=\"true\"").Groups[1].Value;
Check(tabId.Length > 0 && tabs.Contains($"aria-labelledby=\"{tabId}\""), "tab and panel labels are linked");
var secondTabs = await Render<NapkinTabs>(TabParameters("three"));
Check(secondTabs.Contains("Panel: three") && !secondTabs.Contains(tabId), "tab instances have unique identifiers");
await Reject<NapkinTabs, ArgumentException>(new()
{
    [nameof(NapkinTabs.Label)] = "Details",
    [nameof(NapkinTabs.Items)] = new NapkinTabItem[] { new("same", "A"), new("same", "B") }
});
var noTabs = await Render<NapkinTabs>(new()
{
    [nameof(NapkinTabs.Label)] = "Unavailable",
    [nameof(NapkinTabs.Items)] = new NapkinTabItem[] { new("off", "Off", Disabled: true) }
});
Check(!noTabs.Contains("role=\"tabpanel\"") && !noTabs.Contains("tabindex=\"0\""), "all-disabled tabs expose no active panel");

var split = await Render<NapkinSplitPane>(new() { [nameof(NapkinSplitPane.Position)] = 110 });
Check(split.Contains("--split: 80%") && split.Contains("value=\"80\""), "split position clamps to declared bounds");
var splitId = Regex.Match(split, "for=\"([^\"]+)\"").Groups[1].Value;
var otherSplit = await Render<NapkinSplitPane>();
Check(splitId.Length > 0 && split.Contains($"id=\"{splitId}\"") && !otherSplit.Contains(splitId),
    "split dividers have unique associated labels");
await Reject<NapkinSplitPane, ArgumentOutOfRangeException>(new()
{
    [nameof(NapkinSplitPane.Minimum)] = 80,
    [nameof(NapkinSplitPane.Maximum)] = 20
});

var dialog = await Render<NapkinDialog>(new() { [nameof(NapkinDialog.Title)] = "Discard <sketch>?", [nameof(NapkinDialog.Open)] = true });
Check(dialog.Contains("<dialog") && !dialog.Contains(" open") && dialog.Contains("Discard &lt;sketch&gt;?"),
    "dialog remains closed before interactivity and encodes its title");
var menuItem = await Render<NapkinMenuItem>(new() { [nameof(NapkinMenuItem.Disabled)] = true });
Check(menuItem.Contains("type=\"button\"") && menuItem.Contains("disabled") && menuItem.Contains("data-napkin-menu-item"),
    "menu item is a disabled native action, not an accidental submit");
Console.WriteLine("All component rendering checks passed without executing JavaScript.");

sealed class NoJavaScript : IJSRuntime
{
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) =>
        throw new InvalidOperationException("Static rendering must not invoke JavaScript.");
    public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) =>
        throw new InvalidOperationException("Static rendering must not invoke JavaScript.");
}
