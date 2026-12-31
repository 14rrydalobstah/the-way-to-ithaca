using Jint;
using System.Text.Json.Nodes;

namespace Ithaca.Core;

public sealed class Expedition
{
    readonly Engine engine = new();
    static string Read(string file)
    {
        using var stream=typeof(Expedition).Assembly.GetManifestResourceStream("Ithaca.Core."+file+".js");
        using var reader=new StreamReader(stream!);
        return reader.ReadToEnd();
    }

    public Expedition(int seed)
    {
        engine.Execute(Read("Rules")+"\n"+Read("Commands"));
        engine.Invoke("beginRun",seed);
    }
    public JsonObject View()=>JsonNode.Parse(engine.Invoke("screen").AsString())!.AsObject();
    public JsonObject Click(int index)
    {
        var result=engine.Invoke("press",index);
        return result.IsString() && result.AsString().Length>0 ? JsonNode.Parse(result.AsString())!.AsObject() : null;
    }
    public string Save()=>engine.Invoke("snapshot").AsString();
    public void Load(string json)=>engine.Invoke("restoreRun",json);
}
