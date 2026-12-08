using HECI_Gestion.Domain.ValueObjects;

namespace HECI_Gestion.Domain.Tests.ValueObjects;

public class NoteSur20Tests
{
    [Theory]
    [InlineData("14,5", 1450)]
    [InlineData("14.5", 1450)]
    [InlineData(" 20 ", 2000)]
    [InlineData("0", 0)]
    [InlineData("12,756", 1276)]
    public void EssayerLire_AccepteVirguleEtPoint(string texteSaisi, int centiemesAttendus)
    {
        var lectureReussie = NoteSur20.EssayerLire(texteSaisi, out var note);

        Assert.True(lectureReussie);
        Assert.Equal(centiemesAttendus, note!.Centiemes);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("20,5")]
    [InlineData("-1")]
    [InlineData("1 000")]
    public void EssayerLire_RefuseLesSaisiesInvalides(string texteSaisi)
    {
        Assert.False(NoteSur20.EssayerLire(texteSaisi, out var note));
        Assert.Null(note);
    }

    [Fact]
    public void FromCentiemes_HorsBornes_LanceException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NoteSur20.FromCentiemes(2001));
    }
}
