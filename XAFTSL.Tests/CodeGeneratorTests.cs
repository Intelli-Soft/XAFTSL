using XAFTSL.CodeGen.CodeGenerator;
using XAFTSL.CodeGen.Domain;
using XAFTSL.CodeGen.Enums;
using CSharpFactory = XAFTSL.CodeGen.CodeGenerator.CSharp.Factory;
using VbFactory = XAFTSL.CodeGen.CodeGenerator.VisualBasic.Factory;

namespace XAFTSL.Tests;

public class CodeGeneratorTests
{
    private const string SampleXafml = """
        <Application>
          <Localization>
            <LocalizationGroup Name="Messages">
              <LocalizationItem Name="hello world" />
              <LocalizationGroup Name="Errors">
                <LocalizationItem Name="Item {0} not found in {1}" />
              </LocalizationGroup>
            </LocalizationGroup>
          </Localization>
        </Application>
        """;

    [Fact]
    public void CSharp_DotNetFive_PreservesTextOptionsPrefixAndPostfix()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            FrameworkVersion = TypeOfVersion.DotNetFive,
            Namespace = "MyApp.Localization",
            TextChange = TypeOfTextChange.ToUpper,
            Prefix = "Pre_",
            Postfix = "_Post"
        };

        using var factory = new CSharpFactory();
        factory.GenerateCode(props, prep.GetNodes());
        string code = factory.GetCode();

        // Caller's CodeGenProperties must not be mutated
        Assert.Equal(TypeOfTextChange.ToUpper, props.TextChange);
        Assert.Equal("Pre_", props.Prefix);
        Assert.Equal("_Post", props.Postfix);

        Assert.Contains("namespace MyApp.Localization", code);
        Assert.Contains("public partial class Messages", code);
        Assert.Contains("public static string Pre_HELLOWORLD_Post { get => CaptionHelper.GetLocalizedText(@\"\\Messages\", \"hello world\"); }", code);
        Assert.Contains("public static string Pre_ITEM_NOTFOUNDIN_Post(string item1, string item2)", code);
        Assert.Contains(@"CaptionHelper.GetLocalizedText(@""\Messages\Errors"", ""Item {0} not found in {1}"", new object[] { item1, item2 })", code);
        Assert.DoesNotContain(@"\\Messages", code);
    }

    [Fact]
    public void CSharp_DotNetSixPlus_UsesICaptionHelperProvider()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            FrameworkVersion = TypeOfVersion.DotNetSixPlus,
            Namespace = "MyApp.Localization",
            TextChange = TypeOfTextChange.FirstToUpper
        };

        using var factory = new CSharpFactory();
        factory.GenerateCode(props, prep.GetNodes());
        string code = factory.GetCode();

        Assert.Contains("using DevExpress.ExpressApp.Services.Localization;", code);
        Assert.Contains("public static string HelloWorld(ICaptionHelperProvider captionHelperProvider)", code);
        Assert.Contains("captionHelperProvider.GetCaptionHelper().GetLocalizedText(", code);
        Assert.Contains("public static string Item_NotFoundIn(ICaptionHelperProvider captionHelperProvider, string item1, string item2)", code);
    }

    [Fact]
    public void VisualBasic_DotNetSixPlus_HasValidImportsWithoutSemicolon()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.VB,
            FrameworkVersion = TypeOfVersion.DotNetSixPlus,
            Namespace = "MyApp.Localization",
            TextChange = TypeOfTextChange.FirstToUpper,
            Prefix = "Loc",
            Postfix = "Msg"
        };

        using var factory = new VbFactory();
        factory.GenerateCode(props, prep.GetNodes());
        string code = factory.GetCode();

        Assert.Contains("Imports DevExpress.ExpressApp.Utils", code);
        Assert.Contains("Imports DevExpress.ExpressApp.Services.Localization", code);
        Assert.DoesNotContain("Imports DevExpress.ExpressApp.Services.Localization;", code);
        Assert.Contains("Public Shared Function LocHelloWorldMsg(captionHelperProvider As ICaptionHelperProvider) As String", code);
        Assert.Contains("Public Shared Function LocItem_NotFoundInMsg(captionHelperProvider As ICaptionHelperProvider, Item1 As String, Item2 As String) As String", code);
        Assert.Contains("End Namespace", code);
    }

    [Fact]
    public void VisualBasic_DotNetFive_GeneratesReadOnlyPropertyAndFunction()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.VB,
            FrameworkVersion = TypeOfVersion.DotNetFive,
            Namespace = "MyApp.Localization",
            TextChange = TypeOfTextChange.FirstToUpper
        };

        using var factory = new VbFactory();
        factory.GenerateCode(props, prep.GetNodes());
        string code = factory.GetCode();

        Assert.Contains("Public Shared ReadOnly Property HelloWorld As String", code);
        Assert.Contains("Return CaptionHelper.GetLocalizedText(\"\\Messages\", \"hello world\")", code);
        Assert.Contains("Public Shared Function Item_NotFoundIn(Item1 As String, Item2 As String) As String", code);
        Assert.Contains("New Object() { Item1, Item2 }", code);
    }

    [Fact]
    public void CSharp_BalancesOpeningAndClosingBraces()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var props = new CodeGenProperties
        {
            CodeGenerator = TypeOfCodeGenerator.C,
            FrameworkVersion = TypeOfVersion.DotNetFive,
            Namespace = "MyApp.Localization",
            TextChange = TypeOfTextChange.FirstToUpper
        };

        using var factory = new CSharpFactory();
        factory.GenerateCode(props, prep.GetNodes());
        string code = factory.GetCode();

        // Strip string literals with {0}/{1} before counting braces
        string withoutPlaceholders = code.Replace("{0}", "").Replace("{1}", "");
        int openCount = withoutPlaceholders.Count(c => c == '{');
        int closeCount = withoutPlaceholders.Count(c => c == '}');

        Assert.Equal(openCount, closeCount);
    }
}
