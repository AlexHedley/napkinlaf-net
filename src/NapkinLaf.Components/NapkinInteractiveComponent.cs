using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace NapkinLaf.Components;

/// <summary>Base class for components that attach a JavaScript controller after rendering.</summary>
public abstract class NapkinInteractiveComponent : ComponentBase, IAsyncDisposable
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    /// <summary>Gets the host element for the attached controller.</summary>
    protected ElementReference Host;
    /// <summary>Gets the JavaScript controller factory name.</summary>
    protected abstract string ControllerName { get; }
    private IJSObjectReference? module;
    private IJSObjectReference? controller;
    private Task? initialization;
    private bool disposed;

    /// <summary>Initializes the JavaScript controller after the first render.</summary>
    /// <param name="firstRender">Whether this is the component's first render.</param>
    /// <returns>A task that represents the asynchronous render operation.</returns>
    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !disposed)
        {
            initialization = InitializeAsync();
        }
        return initialization ?? Task.CompletedTask;
    }

    private async Task InitializeAsync()
    {
        module = await JS.InvokeAsync<IJSObjectReference>("import", "./_content/NapkinLaf.Components/napkin.js");
        if (!disposed)
        {
            controller = await module.InvokeAsync<IJSObjectReference>(ControllerName, Host);
        }
    }

    /// <summary>Invokes a method on the attached JavaScript controller.</summary>
    /// <param name="method">The controller method name.</param>
    /// <param name="args">Arguments passed to the controller method.</param>
    /// <returns>A task that represents the asynchronous invocation.</returns>
    protected async Task InvokeControllerAsync(string method, params object?[] args)
    {
        if (!disposed && controller is not null)
        {
            await controller.InvokeVoidAsync(method, args);
        }
    }

    /// <summary>Disposes the controller and its JavaScript module.</summary>
    /// <returns>A task that represents the asynchronous disposal.</returns>
    public async ValueTask DisposeAsync()
    {
        if (disposed) return;
        disposed = true;
        try
        {
            if (initialization is not null)
            {
                await initialization;
            }
            if (controller is not null)
            {
                await controller.InvokeVoidAsync("dispose");
                await controller.DisposeAsync();
            }
            if (module is not null)
            {
                await module.DisposeAsync();
            }
        }
        catch (JSDisconnectedException)
        {
            // A disconnected server circuit no longer has a browser to clean up.
        }
        GC.SuppressFinalize(this);
    }
}
