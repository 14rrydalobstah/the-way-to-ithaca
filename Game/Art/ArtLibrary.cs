using Godot;

public static class ArtLibrary
{
    // Godot caches loaded resources by path. Keep ownership in the scene.
    public static Texture2D Medallions => Texture("medallions");
    public static Texture2D Title => Texture("title");
    public static Texture2D Vellum => Texture("vellum");
    public static Texture2D Journal => Texture("portolan");
    public static Rect2 LaurelRegion => new(167,423,63,65);
    public static Shader TitleInk => GD.Load<Shader>("res://Art/title.gdshader");
    public static Texture2D NightSea => Texture("aegean");
    public static Texture2D OdysseusShip => Texture("crew");
    public static Texture2D OriginalPanels => Texture("original-panels");
    public static Texture2D Coast => Texture("clay-coast");
    public static Texture2D Mourner => Texture("mourner");
    public static Texture2D Omens => Texture("omens");
    public static Texture2D SeaParts => Texture("sea");
    public static Texture2D HornedBeast => Texture("ram");

    static Texture2D Texture(string name)
    {
        var path = $"res://Art/{name}.png";
        return GD.Load<Texture2D>(path) ?? throw new System.InvalidOperationException(path);
    }

    public static Meander Border() => new() { MouseFilter = Control.MouseFilterEnum.Ignore };
}
