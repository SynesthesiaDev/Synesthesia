namespace Synesthesia.Level;

public record Level(
    string Name,
    string Author,
    List<StaticGeometry> StaticGeometry,
    List<Entity> Entities
)
{
    public static readonly Level TEST_LEVEL = new Level("Test", "syn", [], []);
}
