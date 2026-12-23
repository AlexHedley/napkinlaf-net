using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using NapkinLaf.Components.Layout;
using NapkinLaf.Components.Pages;
using NapkinLaf.Components.Pages.Samples;
using Xunit;

namespace NapkinLaf.Bunit.Tests;

public sealed class AppPageTests : NapkinTestContext
{
    [Fact]
    public void HomeButtonsAndInputsUpdateIdeaBoard()
    {
        var home = Render<Home>();
        var actions = home.FindAll(".button-examples button");
        actions[0].Click();
        actions[0].Click();
        Assert.Contains("2 good ideas", home.Find(".demo-feedback").TextContent);
        actions[1].Click();
        Assert.Contains("A fresh start", home.Find(".demo-feedback").TextContent);
        home.Find("#idea-name").Input("A paper kite");
        home.Find("#idea-kind").Change("Next big thing");
        home.Find("#progress").Input("80");
        home.FindAll("#checks input")[1].Change(true);
        Assert.Contains("3 of 3", home.Find(".count-note").TextContent);
        home.FindAll("[role=tab]")[1].Click();
        Assert.Equal("A paper kite", home.Find(".preview-paper h3").TextContent);
        Assert.Equal("Next big thing", home.Find(".preview-tag").TextContent);
        Assert.Equal("80", home.Find("[role=progressbar]").GetAttribute("aria-valuenow"));
        Assert.Equal("true", home.FindAll("[role=tab]")[1].GetAttribute("aria-selected"));
        Assert.Empty(home.FindAll("#components"));
        home.FindAll("[role=tab]")[0].Click();
        Assert.Equal("A paper kite", home.Find("#idea-name").GetAttribute("value"));
        Assert.Contains("3 of 3", home.Find(".count-note").TextContent);
    }

    [Fact]
    public void HomeNavigationSelectsTheLinkedView()
    {
        var home = Render<Home>();
        home.Find(".menu-bar a[href='#playground']").Click();
        Assert.Single(home.FindAll("#playground"));
        home.Find(".tool-bar a[href='#fields']").Click();
        Assert.Single(home.FindAll("#fields"));
        Assert.Equal("true", home.FindAll("[role=tab]")[0].GetAttribute("aria-selected"));
    }

    [Fact]
    public void HomeFragmentNavigationSelectsTheLinkedView()
    {
        var navigation = Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
        navigation.NavigateTo("/#playground");
        var home = Render<Home>();
        Assert.Single(home.FindAll("#playground"));
        home.InvokeAsync(() => navigation.NavigateTo("/#checks"));
        Assert.Single(home.FindAll("#checks"));
    }

    [Fact]
    public void SwingSetOptionsAndResetUpdatePreview()
    {
        var page = Render<SwingSet>();
        page.FindAll(".sample-options input[type=checkbox]")[1].Change(false);
        Assert.All(page.FindAll(".sample-button-preview button"), button => Assert.True(button.HasAttribute("disabled")));
        page.FindAll(".sample-options input[type=checkbox]")[0].Change(false);
        Assert.Contains("sample-no-border", page.Find(".sample-button-preview").ClassList);
        page.Find("#button-icon-position").Change("right");
        page.Find(".napkin-menu-items button").Click();
        Assert.DoesNotContain("sample-no-border", page.Find(".sample-button-preview").ClassList);
        Assert.All(page.FindAll(".sample-button-preview button").Where(button => !button.TextContent.Contains("Unavailable")), button => Assert.False(button.HasAttribute("disabled")));
        Assert.Contains("sample-icon-top", page.Find(".sample-button-preview .sample-stamps .napkin-button").ClassList);
        Assert.True(page.FindAll(".sample-button-preview button").Single(button => button.TextContent.Contains("Unavailable")).HasAttribute("disabled"));
        Assert.Contains("Demo reset", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void TableSortsNumbersFiltersAndResetsSelectionMode()
    {
        var page = Render<Tables>();
        page.FindAll("thead button").Single(b => b.TextContent.Trim() == "Number").Click();
        Assert.Contains("Drew Vale", page.Find("tbody tr").TextContent);
        page.FindAll("thead button").Single(b => b.TextContent.Trim().StartsWith("Number")).Click();
        Assert.Contains("Alex Reed", page.Find("tbody tr").TextContent);
        page.Find("input[aria-label='Select Alex Reed']").Change(true);
        page.Find("input[aria-label='Select Casey Brook']").Change(true);
        Assert.Equal(2, page.FindAll("tr[aria-selected=true]").Count);
        page.Find("#selection-mode").Change("single");
        Assert.Empty(page.FindAll("tr[aria-selected=true]"));
        page.Find("#people-filter").Input("no match exists");
        Assert.Contains("No matches", page.Find("tbody").TextContent);
        page.Find("tbody button").Click();
        Assert.Equal(8, page.FindAll("tbody tr").Count);
    }

    [Fact]
    public void TableReportIncludesOnlyVisibleSelectedRows()
    {
        var page = Render<Tables>();
        page.Find("input[aria-label='Select Alex Reed']").Change(true);
        page.Find("input[aria-label='Select Morgan Lane']").Change(true);
        page.Find("#people-filter").Input("Alex");
        page.FindAll("button").Single(b => b.TextContent.Trim() == "Preview report").Click();
        var report = page.Find("dialog");
        Assert.Contains("Selected visible people only", report.TextContent);
        Assert.Contains("Alex Reed", report.TextContent);
        Assert.DoesNotContain("Morgan Lane", report.TextContent);
        Assert.Contains(DialogController.Invocations, i => i.Identifier == "setOpen" && Equals(i.Arguments[0], true));
    }

    [Fact]
    public void TableColumnsCanBeReorderedSizedAndIncludedInReport()
    {
        var page = Render<Tables>();
        page.Find("#active-column").Change("Favorite color");
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Move column left").Click();
        Assert.Equal("Favorite color", page.FindAll("thead th")[1].TextContent.Trim());
        page.Find("#column-width").Input("240");
        Assert.Contains("width:240px", page.FindAll("tbody tr")[0].Children[1].GetAttribute("style"));
        page.Find("#report-footer").Change("End of sketch");
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Preview report").Click();
        Assert.Contains("End of sketch", page.Find("dialog").TextContent);
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Close preview").Click();
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Reset table").Click();
        Assert.StartsWith("Name", page.FindAll("thead th")[1].TextContent.Trim());
    }

    [Fact]
    public void TableColumnWidthsStayWithTheirColumnsAndReset()
    {
        var page = Render<Tables>();
        page.Find("#column-width").Input("340");
        page.Find("#active-column").Change("Favorite color");
        Assert.Equal("170", page.Find("#column-width").GetAttribute("value"));
        page.Find("#column-width").Input("240");
        page.FindAll("thead button").Single(button => button.TextContent.Trim() == "Number").Click();
        Assert.Contains("width:340px", page.FindAll("thead th")[1].GetAttribute("style"));
        Assert.Contains("width:240px", page.FindAll("thead th")[2].GetAttribute("style"));
        Assert.Contains("width:340px", page.FindAll("tbody tr")[0].Children[1].GetAttribute("style"));
        page.Find("#active-column").Change("Name");
        Assert.Equal("340", page.Find("#column-width").GetAttribute("value"));
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Reset table").Click();
        Assert.Equal("170", page.Find("#column-width").GetAttribute("value"));
        Assert.Null(page.FindAll("thead th")[1].GetAttribute("style"));
    }

    [Fact]
    public void DesktopCreatesMinimizesAndRemovesFrames()
    {
        var page = Render<Desktop>();
        Assert.Equal(2, page.FindAll(".napkin-window").Count);
        page.Find("button[aria-label='Minimize Frame 1 / A small voyage']").Click();
        Assert.Single(page.FindAll(".napkin-window"));
        Assert.Equal(2, page.FindAll(".napkin-desktop-icon").Count);
        page.FindAll(".napkin-desktop-icon").First(b => b.TextContent.Contains("Frame 1")).Click();
        Assert.Equal(2, page.FindAll(".napkin-window").Count);
        page.Find("#frame-title").Change("New sketch");
        page.FindAll("button").Single(b => b.TextContent.Trim() == "Create frame").Click();
        Assert.Contains("New sketch", page.Find(".sample-desktop").TextContent);
        page.Find("button[aria-label='Close New sketch']").Click();
        Assert.DoesNotContain("New sketch", page.Find(".sample-desktop").TextContent);
    }

    [Fact]
    public void DesktopOverlapModeCanRepositionAndResizeFramesAccessibly()
    {
        var page = Render<Desktop>();
        page.Find("#overlap-arrangement").Change(true);
        Assert.Contains("sample-overlap", page.Find(".sample-desktop").ClassList);
        page.Find("#frame-x").Input("20");
        page.Find("#frame-width").Input("55");
        var selectedFrame = page.Find(".sample-desktop .napkin-window[aria-labelledby='window-1']");
        Assert.Contains("left:20%", selectedFrame.GetAttribute("style"));
        Assert.Contains("width:55%", selectedFrame.GetAttribute("style"));
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Bring selected frame to front").Click();
        Assert.Contains("z-index:", selectedFrame.GetAttribute("style"));
    }

    [Fact]
    public void DesktopMaximizedFramesKeepTheirStackingOrder()
    {
        var page = Render<Desktop>();
        page.Find("#overlap-arrangement").Change(true);
        page.Find("button[aria-label='Maximize Frame 1 / A small voyage']").Click();
        var frame = page.Find(".napkin-window[aria-labelledby='window-1']");
        Assert.Contains("z-index:1", frame.GetAttribute("style"));
        Assert.DoesNotContain("left:", frame.GetAttribute("style"));
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Bring selected frame to front").Click();
        Assert.Contains("z-index:4", frame.GetAttribute("style"));
    }

    [Fact]
    public void DesktopSelectsAvailableFramesAfterMinimizeCloseAndRestore()
    {
        var page = Render<Desktop>();
        page.Find("#overlap-arrangement").Change(true);
        page.Find("button[aria-label='Minimize Frame 1 / A small voyage']").Click();
        Assert.Equal("2", page.Find("#arrange-frame").GetAttribute("value"));
        Assert.NotNull(page.Find("#frame-x"));
        page.FindAll(".napkin-desktop-icon").Single(button => button.TextContent.Contains("Frame 3")).Click();
        page.Find("button[aria-label='Close Frame 2 / Tomorrow']").Click();
        Assert.Equal("3", page.Find("#arrange-frame").GetAttribute("value"));
        page.Find("button[aria-label='Minimize Frame 3 / Pocket sketch']").Click();
        Assert.Empty(page.FindAll("#arrange-frame"));
        page.FindAll(".napkin-desktop-icon").Single(button => button.TextContent.Contains("Frame 3")).Click();
        Assert.Equal("3", page.Find("#arrange-frame").GetAttribute("value"));
        Assert.NotNull(page.Find("#frame-x"));
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Restore all").Click();
        Assert.Equal("3", page.Find("#arrange-frame").GetAttribute("value"));
    }

    [Fact]
    public void StudioComposesNestedPanesAndInteractivePreferences()
    {
        var page = Render<Studio>();
        Assert.Equal(2, page.FindAll(".napkin-split-range").Count);
        page.FindAll(".napkin-tree button").Single(button => button.TextContent.Trim() == "Field-notes.txt").Click();
        Assert.Contains("Field-notes.txt", page.Find(".sample-studio .window-title").TextContent);
        page.FindAll("[role=tab]").Single(button => button.TextContent.Trim() == "Preview").Click();
        Assert.Contains("Leave space for a new thought", page.Find(".sample-studio-preview").TextContent);
        page.Find("button[aria-label='Bold preview']").Click();
        Assert.Contains("is-bold", page.Find(".sample-studio-note").ClassList);
        Assert.Equal("true", page.Find("button[aria-label='Bold preview']").GetAttribute("aria-pressed"));
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Preferences").Click();
        page.FindAll("[role=tab]").Single(button => button.TextContent.Trim() == "Editor").Click();
        Assert.NotNull(page.Find("#studio-font-size"));
        Assert.All(page.FindAll("input"), input =>
            Assert.True(input.HasAttribute("aria-label") || input.HasAttribute("aria-labelledby") ||
                        !string.IsNullOrEmpty(input.GetAttribute("id")) && page.FindAll($"label[for='{input.GetAttribute("id")}']").Count > 0 ||
                        input.ParentElement?.TagName.Equals("label", StringComparison.OrdinalIgnoreCase) == true));
    }

    [Fact]
    public void StudioShowsWorkspaceStatusAndLocalPreviewDetails()
    {
        var page = Render<Studio>();
        Assert.Contains("Napkin Studio", page.Find(".sample-workspace-status").TextContent);
        Assert.Contains("Local workspace", page.Find(".sample-workspace-status").TextContent);
        page.FindAll(".napkin-tree button").Single(button => button.TextContent.Trim() == "Field-notes.txt").Click();
        Assert.Contains("Field-notes.txt", page.Find(".sample-workspace-status").TextContent);
    }

    [Fact]
    public void JavaIdePreservesBuffersAndSimulatesBuildRunAndReset()
    {
        var page = Render<IntelliJ>();
        page.FindAll(".sample-ide-tool-stripe button").Single(button => button.TextContent.Trim() == "Structure").Click();
        Assert.Contains("Sample outline", page.Find("[aria-label='File structure']").TextContent);
        page.FindAll(".sample-ide-tool-stripe button").Single(button => button.TextContent.Trim() == "Project").Click();
        Assert.NotNull(page.Find("[aria-label='Java project files']"));
        page.Find("#ide-source").Input("edited Java source");
        page.FindAll(".sample-ide-tree button").Single(button => button.TextContent.Trim() == "Flower.java").Click();
        page.Find("#ide-source").Input("edited flower");
        page.FindAll("[role=tab]").Single(button => button.TextContent.Trim() == "PaperGarden.java").Click();
        Assert.Equal("edited Java source", page.Find("#ide-source").GetAttribute("value"));
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Tool window").Click();
        Assert.Empty(page.FindAll(".sample-ide-output"));
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Run PaperGarden").Click();
        Assert.Contains("No code was executed", page.Find("[aria-label='Run output']").TextContent);
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Build project").Click();
        Assert.Contains("No Java compiler was run", page.Find("[aria-label='Build output']").TextContent);
        page.FindAll(".sample-ide-tool-stripe-right button").Single(button => button.TextContent.Trim() == "TODO").Click();
        Assert.Contains("not an inspection", page.Find("[aria-label='Sample TODOs']").TextContent);
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Show sample TODOs").Click();
        Assert.Contains("not an inspection", page.Find("[aria-label='Sample TODOs']").TextContent);
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Reset sample files").Click();
        Assert.Contains("public class PaperGarden", page.Find("#ide-source").GetAttribute("value"));
        page.FindAll(".sample-ide-tree button").Single(button => button.TextContent.Trim() == "Flower.java").Click();
        Assert.Contains("public record Flower", page.Find("#ide-source").GetAttribute("value"));
        Assert.Contains("UTF-8", page.Find(".sample-workspace-status").TextContent);
    }

    [Fact]
    public void NetBeansLocalNotesEditorOptionsAndResetWork()
    {
        var page = Render<NetBeans>();
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Add note").Click();
        Assert.Contains("Enter a note", page.Find("[role=status]").TextContent);
        page.Find("#netbeans-note").Change("Try a new sketch");
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Add note").Click();
        Assert.Contains("Try a new sketch", page.Find("[aria-label='Sample conversation']").TextContent);
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Editor").Click();
        page.Find("#netbeans-source").Input("edited source");
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Options").Click();
        Assert.Equal(6, page.FindAll(".sample-netbeans-options [role=tab]").Count);
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "Fonts & colors").Click();
        page.Find("#netbeans-font-color").Change("Blue ink");
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "Keymap").Click();
        Assert.NotNull(page.Find("#netbeans-keymap"));
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "FindBugs").Click();
        Assert.Contains("no analysis runs", page.Find(".sample-netbeans-options [role=tabpanel]").TextContent);
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "Editor").Click();
        page.Find("#netbeans-font-size").Input("20");
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Cancel").Click();
        Assert.Contains("font-size:15px", page.Find("#netbeans-source").GetAttribute("style"));
        Assert.Contains("color:#171715", page.Find("#netbeans-source").GetAttribute("style"));
        Assert.Contains("Offline sample", page.Find(".sample-workspace-status").TextContent);
        Assert.Contains("Paper team", page.Find("[aria-label='Sample participants']").TextContent);
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Options").Click();
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "Fonts & colors").Click();
        page.Find("#netbeans-font-color").Change("Blue ink");
        page.FindAll(".sample-netbeans-options [role=tab]").Single(button => button.TextContent.Trim() == "Editor").Click();
        page.Find("#netbeans-font-size").Input("20");
        page.FindAll("button").Single(button => button.TextContent.Trim() == "Apply").Click();
        Assert.Contains("font-size:20px", page.Find("#netbeans-source").GetAttribute("style"));
        Assert.Contains("color:#253bce", page.Find("#netbeans-source").GetAttribute("style"));
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Build project").Click();
        Assert.Contains("No Java compiler was run", page.Find("[aria-label='Build output']").TextContent);
        page.FindAll("button[data-napkin-menu-item]").Single(button => button.TextContent.Trim() == "Reset sample").Click();
        Assert.DoesNotContain("Try a new sketch", page.Find("[aria-label='Sample conversation']").TextContent);
        page.FindAll(".sample-ide-toolbar button").Single(button => button.TextContent.Trim() == "Editor").Click();
        Assert.Contains("public class PaperGarden", page.Find("#netbeans-source").GetAttribute("value"));
        Assert.Contains("font-size:15px", page.Find("#netbeans-source").GetAttribute("style"));
    }

    [Fact]
    public void FormValidatesBriefAndProgressUsesIndependentTab()
    {
        var page = Render<Forms>();
        page.Find("form").Submit();
        Assert.Equal("true", page.Find("#project-reference").GetAttribute("aria-invalid"));
        Assert.Equal("alert", page.Find("#form-result").GetAttribute("role"));
        page.Find("#project-reference").Input("123-4567");
        page.Find("form").Submit();
        Assert.Contains("Brief ready", page.Find("#form-result").TextContent);
        Assert.Contains("123-4567", page.Find("dialog").TextContent);
        Assert.Contains(DialogController.Invocations, i => i.Identifier == "setOpen" && Equals(i.Arguments[0], true));
        page.Find("#idea-list").Change("Window garden");
        Assert.Contains("Window garden", page.Find("#brief-title").TextContent);
        page.FindAll("#brief [role=tab]").Single(b => b.TextContent.Trim() == "Paper & progress").Click();
        page.Find("#project-progress").Input("75");
        Assert.Equal("75", page.Find("progress").GetAttribute("value"));
        page.FindAll("#notebook [role=tab]").Single(b => b.TextContent.Trim() == "Rich text").Click();
        Assert.NotEmpty(page.FindAll(".napkin-rich-editor"));
        Assert.NotEmpty(page.FindAll("#project-progress"));
    }

    [Fact]
    public async Task ClearingFileSelectionResetsPreview()
    {
        var page = Render<Forms>();
        page.FindAll("#brief [role=tab]").Single(b => b.TextContent.Trim() == "Paper & progress").Click();
        var input = page.FindComponent<InputFile>();
        input.UploadFiles(InputFileContent.CreateFromText("test", "reference.txt"));
        Assert.Contains("reference.txt", page.Find(".sample-file-preview").TextContent);
        Assert.Contains(".txt", page.Find(".sample-file-preview").TextContent);

        await page.InvokeAsync(() => input.Instance.OnChange.InvokeAsync(new InputFileChangeEventArgs([])));
        Assert.Empty(page.FindAll(".sample-file-preview"));
        Assert.Equal("No file selected.", page.Find(".sample-file-empty").TextContent);
        Assert.True(page.Find(".sample-file-browser button").HasAttribute("disabled"));
    }

    [Fact]
    public void ErrorBannerHasAccessibleDismissButton()
    {
        var layout = Render<MainLayout>();
        var dismiss = layout.Find("#blazor-error-ui button.dismiss");
        Assert.Equal("button", dismiss.GetAttribute("type"));
        Assert.Equal("Dismiss error", dismiss.GetAttribute("aria-label"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(21)]
    public void FormRejectsCopyCountsOutsideBounds(int copies)
    {
        var page = Render<Forms>();
        page.Find("#project-reference").Input("123-4567");
        page.Find("#project-copies").Change(copies);
        page.Find("form").Submit();
        Assert.Equal("true", page.Find("#project-copies").GetAttribute("aria-invalid"));
        Assert.Equal("alert", page.Find("#form-result").GetAttribute("role"));
        Assert.DoesNotContain(DialogController.Invocations, i => i.Identifier == "setOpen" && Equals(i.Arguments[0], true));
    }
}
