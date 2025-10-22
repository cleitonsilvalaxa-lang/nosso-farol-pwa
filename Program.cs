
using Microsoft.AspNetCore.Components.Web;

using Microsoft.AspNetCore.Components.WebAssembly.Hosting;



var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");

builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<ILocalStorage, LocalStorage>();

await builder.Build().RunAsync();



public interface ILocalStorage

{

    Task SetAsync(string key, string value);

    Task<string?> GetAsync(string key);

    Task RemoveAsync(string key);

}

public class LocalStorage : ILocalStorage

{

    private readonly IJSRuntime _js;

    public LocalStorage(IJSRuntime js){ _js = js; }

    public Task SetAsync(string k,string v)=>_js.InvokeVoidAsync("localStorage.setItem",k,v).AsTask();

    public async Task<string?> GetAsync(string k)=>await _js.InvokeAsync<string?>("localStorage.getItem",k);

    public Task RemoveAsync(string k)=>_js.InvokeVoidAsync("localStorage.removeItem",k).AsTask();

}

