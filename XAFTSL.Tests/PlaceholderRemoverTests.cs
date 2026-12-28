using XAFTSL.CodeGen.CodeGenerator;

namespace XAFTSL.Tests;

public class PlaceholderRemoverTests
{
    [Fact]
    public void NoPlaceholder_KeepsNameAndStripsIrregularChars()
    {
        var remover = new PlaceholderRemover("Simple<Name>/'Test'");

        Assert.False(remover.HasPlaceholder());
        Assert.Equal(0, remover.Count());
        Assert.Equal("SimpleNameTest", remover.NameWithoutPlaceHolder());
    }

    [Fact]
    public void SinglePlaceholder_ReplacesAndTrimsTrailingUnderscore()
    {
        var remover = new PlaceholderRemover("Delete {0}");

        Assert.True(remover.HasPlaceholder());
        Assert.Equal(1, remover.Count());
        Assert.Single(remover.GetListOfPlaceHolders());
        Assert.Equal("Delete ", remover.NameWithoutPlaceHolder());
    }

    [Fact]
    public void MultiplePlaceholders_CountsUniquePlaceholders()
    {
        var remover = new PlaceholderRemover("Move {0} to {1} and back to {0}");

        Assert.True(remover.HasPlaceholder());
        Assert.Equal(3, remover.Count());
        Assert.Equal(2, remover.GetListOfPlaceHolders().Count);
        Assert.Equal("Move _ to _ and back to ", remover.NameWithoutPlaceHolder());
    }

    [Fact]
    public void PlaceholderWithIrregularChars_DoesNotInfiniteLoop()
    {
        var remover = new PlaceholderRemover("Error <{0}> 'quoted' / % @");

        Assert.True(remover.HasPlaceholder());
        Assert.Single(remover.GetListOfPlaceHolders());
        Assert.DoesNotContain("<", remover.NameWithoutPlaceHolder());
        Assert.DoesNotContain(">", remover.NameWithoutPlaceHolder());
        Assert.DoesNotContain("'", remover.NameWithoutPlaceHolder());
        Assert.DoesNotContain("/", remover.NameWithoutPlaceHolder());
        Assert.DoesNotContain("%", remover.NameWithoutPlaceHolder());
        Assert.DoesNotContain("@", remover.NameWithoutPlaceHolder());
    }

    [Fact]
    public void PlaceholderWithWhitespace_IsRecognizedAndNormalized()
    {
        var remover = new PlaceholderRemover("Item {0 } and { 0} and { 1 }");

        Assert.True(remover.HasPlaceholder());
        Assert.Equal(3, remover.Count());
        Assert.Equal(2, remover.GetListOfPlaceHolders().Count);
        Assert.Contains("{0}", remover.GetListOfPlaceHolders());
        Assert.Contains("{1}", remover.GetListOfPlaceHolders());
    }
}
