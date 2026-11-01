using BiomeVariants;
using Xunit;

public class VariantsTests
{
    [Fact]
    public void Label_joins_several_variants_of_one_sector()
    {
        Assert.Equal("(Rock, Ruin)", Variants.Label(new[] { "Rock", "Ruin" }));
        Assert.Equal("", Variants.Label(new string[0]));
    }

    [Fact]
    public void The_line_under_the_biome_name_drops_that_biome()
    {
        Assert.Equal("Wolf", Variants.ShortName("Wolf Mountain", "Mountain"));
        Assert.Equal("Rock", Variants.ShortName("Rock Black Forest", "Black Forest"));
        Assert.Equal("Bones", Variants.ShortName("Bones", "Swamp"));
    }

    [Fact]
    public void One_word_variants_carry_the_sector_biome()
    {
        Assert.Equal("Bones Swamp", Variants.DisplayName("Bones", "Swamp"));
        Assert.Equal("Wolf Mountain", Variants.DisplayName("Wolf Mountain", "Mountain"));
    }

    [Fact]
    public void A_variant_is_announced_once_across_its_sectors()
    {
        var seen = Variants.ParseSeen(null);
        Assert.Equal(new[] { "Wolf Mountain" }, Variants.MarkSeen(seen, new[] { "Wolf Mountain" }, "10,20", false));
        Assert.Empty(Variants.MarkSeen(seen, new[] { "Wolf Mountain" }, "300,40", false));
    }

    [Fact]
    public void Per_sector_mode_announces_each_new_sector()
    {
        var seen = Variants.ParseSeen(null);
        Variants.MarkSeen(seen, new[] { "Wolf Mountain" }, "10,20", true);
        Assert.Equal(new[] { "Wolf Mountain" }, Variants.MarkSeen(seen, new[] { "Wolf Mountain" }, "300,40", true));
        Assert.Empty(Variants.MarkSeen(seen, new[] { "Wolf Mountain" }, "10,20", true));
    }

    [Fact]
    public void Seen_variants_survive_a_save_and_load()
    {
        var seen = Variants.ParseSeen(null);
        Variants.MarkSeen(seen, new[] { "Rock Black Forest", "Ruin Black Forest" }, "5,6", false);
        var loaded = Variants.ParseSeen(Variants.SerializeSeen(seen));
        Assert.Empty(Variants.MarkSeen(loaded, new[] { "Ruin Black Forest" }, "5,6", true));
        Assert.Empty(Variants.MarkSeen(loaded, new[] { "Rock Black Forest" }, "70,80", false));
    }
}
