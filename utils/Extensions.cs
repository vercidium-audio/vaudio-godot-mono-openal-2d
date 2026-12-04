// Human-created

global using static vaudio_godot_mono.Extensions;
global using static vaudio_godot_mono.GlobalHelpers;

namespace vaudio_godot_mono;

internal static class Extensions
{
    public static vaudio.Color ToVAudio(Godot.Color c) => new(c.R, c.G, c.B, c.A);

    public static vaudio.Vector ToVAudio(Vector2 v) => new(v.X, v.Y);
    public static Vector2 FromVAudio(vaudio.Vector v) => new(v.X, v.Y);
}
