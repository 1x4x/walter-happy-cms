using System.Text.Json;
namespace WalterHappyCMS;
public record Block { public Guid Id {get;set;}=Guid.NewGuid(); public string Type {get;set;}="Text"; public string Title {get;set;}="New block"; public string Content {get;set;}=""; public string Color {get;set;}="#c4b5fd"; public int Padding {get;set;}=24; }
public class Store(IWebHostEnvironment env) {
 readonly SemaphoreSlim gate=new(1);
 string PathName=>Path.Combine(env.ContentRootPath,"App_Data","home.json");
 public async Task<List<Block>> Load() { await gate.WaitAsync(); try { return File.Exists(PathName)?JsonSerializer.Deserialize<List<Block>>(await File.ReadAllTextAsync(PathName))??new():new(){new(){Type="Text",Title="Exceptional catering",Content="Delicious food for every occasion"},new(){Type="Products",Title="Our catering menu"}}; } finally {gate.Release();} }
 public async Task Save(List<Block> blocks) { await gate.WaitAsync(); try {Directory.CreateDirectory(Path.GetDirectoryName(PathName)!); var temp=PathName+".tmp"; await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(blocks,new JsonSerializerOptions{WriteIndented=true})); File.Move(temp,PathName,true);} finally {gate.Release();} }
}