using Bunit;

namespace NapkinLaf.Bunit.Tests;

public abstract class NapkinTestContext : BunitContext
{
    protected const string LibraryModulePath = "./_content/NapkinLaf.Components/napkin.js";
    protected BunitJSModuleInterop LibraryModule { get; }
    protected BunitJSModuleInterop TabsController { get; }
    protected BunitJSModuleInterop MenuController { get; }
    protected BunitJSModuleInterop DialogController { get; }

    protected NapkinTestContext()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        LibraryModule = JSInterop.SetupModule(LibraryModulePath);
        TabsController = LibraryModule.SetupModule("tabs", _ => true);
        MenuController = LibraryModule.SetupModule("menu", _ => true);
        DialogController = LibraryModule.SetupModule("dialog", _ => true);
        LibraryModule.SetupModule("tooltip", _ => true).Mode = JSRuntimeMode.Loose;
        DialogController.Mode = JSRuntimeMode.Loose;
        TabsController.Mode = JSRuntimeMode.Loose;
        MenuController.Mode = JSRuntimeMode.Loose;
        var notebook = JSInterop.SetupModule("./_content/NapkinLaf.Showcase/sampleNotebook.js");
        notebook.SetupModule("attach", _ => true).Mode = JSRuntimeMode.Loose;
    }
}
