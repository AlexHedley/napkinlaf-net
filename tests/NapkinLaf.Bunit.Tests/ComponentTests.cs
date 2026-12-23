using Bunit;
using Microsoft.AspNetCore.Components;
using NapkinLaf.Components;
using Xunit;

namespace NapkinLaf.Bunit.Tests;

public sealed class ComponentTests : NapkinTestContext
{
    [Fact]
    public void ThemeWrapsContentAndForwardsAttributes()
    {
        var theme = Render<NapkinTheme>(p => p
            .Add(x => x.Class, "custom")
            .AddUnmatched("id", "workspace")
            .AddChildContent("<p>Paper</p>"));
        var root = theme.Find("#workspace");
        Assert.Contains("napkin-theme", root.ClassList);
        Assert.Contains("custom", root.ClassList);
        Assert.Equal("Paper", root.QuerySelector("p")!.TextContent);
    }

    [Fact]
    public void PanelWrapsContentAndForwardsAccessibleLabel()
    {
        var panel = Render<NapkinPanel>(p => p
            .Add(x => x.Class, "notes")
            .AddUnmatched("aria-label", "Notes")
            .AddChildContent("<p>Sketch</p>"));
        var section = panel.Find("section");
        Assert.Contains("napkin-panel", section.ClassList);
        Assert.Contains("notes", section.ClassList);
        Assert.Equal("Notes", section.GetAttribute("aria-label"));
        Assert.Equal("Sketch", section.QuerySelector("p")!.TextContent);
    }

    [Fact]
    public void ButtonInvokesCallbackAndDisabledButtonDoesNot()
    {
        var clicks = 0;
        var button = Render<NapkinButton>(p => p
            .Add(x => x.Primary, true)
            .Add(x => x.OnClick, () => clicks++)
            .AddUnmatched("aria-label", "Add idea")
            .AddChildContent("Add"));
        Assert.Equal("button", button.Find("button").GetAttribute("type"));
        Assert.Contains("primary", button.Find("button").ClassList);
        Assert.Equal("Add idea", button.Find("button").GetAttribute("aria-label"));
        button.Find("button").Click();
        Assert.Equal(1, clicks);
        button.Render(p => p.Add(x => x.Disabled, true));
        Assert.True(button.Find("button").HasAttribute("disabled"));
        button.Find("button").Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void ButtonRejectsInvalidType()
    {
        Assert.Throws<ArgumentException>(() => Render<NapkinButton>(p => p.Add(x => x.Type, "other")));
    }

    [Fact]
    public void MenuRendersDisclosureAndCreatesScopedController()
    {
        var menu = Render<NapkinMenu>(p => p
            .Add(x => x.Label, "File")
            .Add(x => x.SummaryClass, "napkin-button")
            .AddChildContent("<span>Actions</span>"));
        Assert.Equal("File", menu.Find("details > summary").TextContent);
        Assert.Contains("napkin-button", menu.Find("summary").ClassList);
        Assert.Equal("Actions", menu.Find(".napkin-menu-items").TextContent.Trim());
        LibraryModule.VerifyInvoke("menu", 1);
    }

    [Fact]
    public async Task MenuDisposesItsController()
    {
        Render<NapkinMenu>(p => p.Add(x => x.Label, "File"));
        await DisposeComponentsAsync();
        MenuController.VerifyInvoke("dispose", 1);
    }

    [Fact]
    public void MenuRejectsEmptyLabel()
    {
        Assert.Throws<ArgumentException>(() => Render<NapkinMenu>(p => p.Add(x => x.Label, " ")));
    }

    [Fact]
    public void MenuItemInvokesOnlyWhenEnabled()
    {
        var clicks = 0;
        var item = Render<NapkinMenuItem>(p => p
            .Add(x => x.OnClick, () => clicks++)
            .AddChildContent("New"));
        var action = item.Find("button");
        Assert.Equal("button", action.GetAttribute("type"));
        Assert.True(action.HasAttribute("data-napkin-menu-item"));
        action.Click();
        item.Render(p => p.Add(x => x.Disabled, true));
        item.Find("button").Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void TabsSelectEnabledItemAndNotifyParent()
    {
        var changed = "";
        var tabs = Render<NapkinTabs>(p => p
            .Add(x => x.Label, "Idea")
            .Add(x => x.Items, new NapkinTabItem[] { new("one", "One"), new("off", "Off", true), new("two", "Two") })
            .Add(x => x.ActiveKeyChanged, key => changed = key)
            .Add(x => x.ChildContent, (RenderFragment<string>)(key => builder => builder.AddContent(0, $"Panel: {key}"))));
        var buttons = tabs.FindAll("[role=tab]");
        Assert.Equal("true", buttons[0].GetAttribute("aria-selected"));
        Assert.True(buttons[1].HasAttribute("disabled"));
        buttons[2].Click();
        Assert.Equal("two", changed);
        Assert.Equal("true", tabs.FindAll("[role=tab]")[2].GetAttribute("aria-selected"));
        Assert.Equal("Panel: two", tabs.Find("[role=tabpanel]").TextContent);
        Assert.Equal(buttons[2].Id, tabs.Find("[role=tabpanel]").GetAttribute("aria-labelledby"));
        LibraryModule.VerifyInvoke("tabs", 1);
    }

    [Fact]
    public void TabsHandleUnavailableSelectionAndRejectDuplicateKeys()
    {
        var tabs = Render<NapkinTabs>(p => p
            .Add(x => x.Label, "Idea")
            .Add(x => x.Items, new NapkinTabItem[] { new("off", "Off", true), new("on", "On") })
            .Add(x => x.ActiveKey, "off"));
        Assert.Equal("true", tabs.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        Assert.Throws<ArgumentException>(() => Render<NapkinTabs>(p => p
            .Add(x => x.Label, "Invalid")
            .Add(x => x.Items, new NapkinTabItem[] { new("same", "A"), new("same", "B") })));
    }

    [Fact]
    public void AllDisabledTabsHaveNoActivePanel()
    {
        var tabs = Render<NapkinTabs>(p => p
            .Add(x => x.Label, "Unavailable")
            .Add(x => x.Items, new NapkinTabItem[] { new("off", "Off", true) }));
        Assert.Empty(tabs.FindAll("[role=tabpanel]"));
        Assert.Equal("-1", tabs.Find("[role=tab]").GetAttribute("tabindex"));
    }

    [Fact]
    public void MultipleTabsHaveIndependentSelectionAndIdentifiers()
    {
        var items = new NapkinTabItem[] { new("one", "One"), new("two", "Two") };
        var first = Render<NapkinTabs>(p => p.Add(x => x.Label, "First").Add(x => x.Items, items));
        var second = Render<NapkinTabs>(p => p.Add(x => x.Label, "Second").Add(x => x.Items, items));
        first.FindAll("[role=tab]")[1].Click();
        Assert.Equal("true", first.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        Assert.Equal("true", second.FindAll("[role=tab]")[0].GetAttribute("aria-selected"));
        Assert.NotEqual(first.Find("[role=tabpanel]").Id, second.Find("[role=tabpanel]").Id);
    }

    [Fact]
    public void ControlledTabsReportSelectionAndFollowUpdatedParameter()
    {
        string? requested = null;
        var tabs = Render<NapkinTabs>(p => p
            .Add(x => x.Label, "Controlled")
            .Add(x => x.Items, new NapkinTabItem[] { new("one", "One"), new("two", "Two") })
            .Add(x => x.ActiveKey, "one")
            .Add(x => x.ActiveKeyChanged, key => requested = key));
        tabs.FindAll("[role=tab]")[1].Click();
        Assert.Equal("two", requested);
        Assert.Equal("true", tabs.FindAll("[role=tab]")[0].GetAttribute("aria-selected"));
        tabs.Render(p => p.Add(x => x.ActiveKey, requested));
        Assert.Equal("true", tabs.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
    }

    [Fact]
    public void DialogSynchronizesOpenStateAndReportsNativeClose()
    {
        bool? changed = null;
        var dialog = Render<NapkinDialog>(p => p
            .Add(x => x.Title, "Discard?")
            .Add(x => x.Open, true)
            .Add(x => x.OpenChanged, value => changed = value)
            .AddChildContent("<p>Are you sure?</p>"));
        Assert.Equal(dialog.Find("h2").Id, dialog.Find("dialog").GetAttribute("aria-labelledby"));
        Assert.Equal("Are you sure?", dialog.Find("p").TextContent);
        var call = DialogController.VerifyInvoke("setOpen");
        Assert.Equal(true, call.Arguments[0]);
        dialog.Find("dialog").TriggerEvent("onclose", EventArgs.Empty);
        Assert.False(changed);
        dialog.Render(p => p.Add(x => x.Open, false));
        Assert.Equal(false, DialogController.Invocations.Last(i => i.Identifier == "setOpen").Arguments[0]);
    }

    [Fact]
    public async Task DialogDisposesItsController()
    {
        Render<NapkinDialog>(p => p.Add(x => x.Title, "Confirm"));
        await DisposeComponentsAsync();
        DialogController.VerifyInvoke("dispose", 1);
    }

    [Fact]
    public void SplitPaneClampsAndReportsPositionChanges()
    {
        var changed = 0;
        var split = Render<NapkinSplitPane>(p => p
            .Add(x => x.Position, 110)
            .Add(x => x.PositionChanged, value => changed = value)
            .Add(x => x.First, "<p>Left</p>")
            .Add(x => x.Second, "<p>Right</p>"));
        Assert.Contains("--split: 80%", split.Find(".napkin-split").GetAttribute("style"));
        Assert.Equal("Left", split.FindAll(".napkin-split-pane")[0].TextContent);
        Assert.Equal(split.Find("input").Id, split.Find("label").GetAttribute("for"));
        split.Find("input").Input("35");
        Assert.Equal(35, changed);
        Assert.Contains("--split: 35%", split.Find(".napkin-split").GetAttribute("style"));
        split.Render(p => p.Add(x => x.Disabled, true));
        split.Find("input").Input("40");
        Assert.Equal(35, changed);
    }

    [Fact]
    public void SplitPaneRejectsInvalidBounds()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Render<NapkinSplitPane>(p => p
            .Add(x => x.Minimum, 80).Add(x => x.Maximum, 20)));
    }
}
