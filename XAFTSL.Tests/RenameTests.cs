using XAFTSL.CodeGen.CodeGenerator;
using XAFTSL.CodeGen.Domain;
using XAFTSL.CodeGen.Enums;

namespace XAFTSL.Tests;

public class RenameTests
{
    [Theory]
    [InlineData("hello world", TypeOfTextChange.None, "helloworld")]
    [InlineData("hello world", TypeOfTextChange.FirstToUpper, "HelloWorld")]
    [InlineData("Hello World", TypeOfTextChange.ToLower, "helloworld")]
    [InlineData("Hello World", TypeOfTextChange.ToUpper, "HELLOWORLD")]
    [InlineData("a b c", TypeOfTextChange.FirstToUpper, "ABC")]
    [InlineData("  multiple   spaces  ", TypeOfTextChange.FirstToUpper, "MultipleSpaces")]
    public void PropertyName_AppliesTextChangeCorrectly(string input, TypeOfTextChange textChange, string expected)
    {
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            TextChange = textChange
        };

        Assert.Equal(expected, Rename.PropertyName(input, props));
    }

    [Fact]
    public void PropertyName_AppliesPrefixAndPostfix()
    {
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            TextChange = TypeOfTextChange.FirstToUpper,
            Prefix = "Loc_",
            Postfix = "_Text"
        };

        Assert.Equal("Loc_HelloWorld_Text", Rename.PropertyName("hello world", props));
    }

    [Fact]
    public void PropertyName_SanitizesSpecialCharsAndLeadingDigit()
    {
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            TextChange = TypeOfTextChange.FirstToUpper
        };

        Assert.Equal("_123Testitem", Rename.PropertyName("123 test-item!", props));
        Assert.Equal("_123TestItem", Rename.PropertyName("123 test item!", props));
    }

    [Fact]
    public void PropertyName_EscapesReservedWordsForCSharpAndVb()
    {
        var csharpProps = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            TextChange = TypeOfTextChange.None
        };
        var vbProps = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.VB,
            TextChange = TypeOfTextChange.FirstToUpper
        };

        Assert.Equal("@class", Rename.PropertyName("class", csharpProps));
        Assert.Equal("[Class]", Rename.PropertyName("class", vbProps));
    }

    [Fact]
    public void PropertyName_PreservesUnicodeCombiningMarks()
    {
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            TextChange = TypeOfTextChange.None
        };

        string first = Rename.PropertyName("दिन", props);
        string second = Rename.PropertyName("दीन", props);

        Assert.Equal("दिन", first);
        Assert.Equal("दीन", second);
        Assert.NotEqual(first, second);
    }
}
