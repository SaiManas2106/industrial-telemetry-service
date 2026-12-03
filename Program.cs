using System.Collections.Concurrent;
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
var store = new TelemetryStore();
if(args.Contains("--self-test")) { Checks.Run(); return; }
app.MapGet("/health", () => Results.Ok(new { status="ok", storage="in-memory" }));
app.MapPost("/api/v1/readings", (Reading r) => { try { return store.Add(r) ? Results.Created("/api/v1/readings",r) : Results.Conflict(new {error="Duplicate reading"}); } catch(ArgumentException e) {return Results.BadRequest(new {error=e.Message});} });
app.MapGet("/api/v1/assets/{asset}/summary", (string asset, DateTimeOffset from, DateTimeOffset to) => { if(from>=to) return Results.BadRequest(new {error="from must precede to"}); return Results.Ok(store.Summary(asset,from,to)); });
app.Run();
public record Reading(string Id,string Asset,DateTimeOffset Timestamp,double Value,string Unit);
public sealed class TelemetryStore {
 readonly ConcurrentDictionary<string,Reading> data=new();
 public bool Add(Reading r) {
 if(string.IsNullOrWhiteSpace(r.Id)||string.IsNullOrWhiteSpace(r.Asset)||!double.IsFinite(r.Value)||r.Unit!="C") throw new ArgumentException("Id, asset, finite value and unit C required");
 return data.TryAdd(r.Id,r);
 }
 public object Summary(string asset,DateTimeOffset from,DateTimeOffset to) {var a=data.Values.Where(r=>r.Asset==asset&&r.Timestamp>=from&&r.Timestamp<to).Select(r=>r.Value).ToArray();return new {count=a.Length,min=a.Length>0?(double?)a.Min():null,max=a.Length>0?(double?)a.Max():null,average=a.Length>0?(double?)a.Average():null,unit="C"};}
}
public static class Checks {
 public static void Run() {var s=new TelemetryStore();var t=DateTimeOffset.Parse("2026-01-01T00:00:00Z");void Check(bool ok){if(!ok)throw new Exception("Check failed");}
 Check(s.Add(new("a","pump",t,10,"C")));Check(!s.Add(new("a","pump",t,20,"C")));
 try{s.Add(new("b","pump",t,double.NaN,"C"));throw new Exception("Accepted NaN");}catch(ArgumentException){}
 s.Add(new("c","pump",t.AddHours(1),30,"C"));
 var json=System.Text.Json.JsonSerializer.Serialize(s.Summary("pump",t,t.AddHours(1)));Check(json.Contains("\"count\":1")&&json.Contains("\"average\":10"));
 Check(System.Text.Json.JsonSerializer.Serialize(s.Summary("other",t,t.AddHours(2))).Contains("\"count\":0"));Console.WriteLine("PASS: accepted input, duplicates, invalid numeric input, exclusive time boundary, asset isolation");}
}
