using CSharpReservedWords = XAFTSL.CodeGen.CodeGenerator.CSharp.ReservedWords;
using VbReservedWords = XAFTSL.CodeGen.CodeGenerator.VisualBasic.ReservedWords;

namespace XAFTSL.Tests;

public class ReservedWordsTests
{
    [Theory]
    [InlineData("class", "@class")]
    [InlineData("namespace", "@namespace")]
    [InlineData("string", "@string")]
    [InlineData("return", "@return")]
    [InlineData("Class", "Class")]
    [InlineData("Name", "Name")]
    [InlineData("Id", "Id")]
    [InlineData("In", "In")]
    [InlineData("Order", "Order")]
    public void CSharp_EscapesOnlyExactCaseSensitiveKeywords(string input, string expected)
    {
        var reserved = new CSharpReservedWords();
        Assert.Equal(expected, reserved.GetPropertyName(input));
    }

    [Theory]
    [InlineData("Class", "[Class]")]
    [InlineData("class", "[class]")]
    [InlineData("String", "[String]")]
    [InlineData("Namespace", "[Namespace]")]
    [InlineData("Name", "Name")]
    [InlineData("Id", "Id")]
    [InlineData("Order", "Order")]
    public void VisualBasic_EscapesOnlyExactCaseInsensitiveKeywords(string input, string expected)
    {
        var reserved = new VbReservedWords();
        Assert.Equal(expected, reserved.GetPropertyName(input));
    }
}
