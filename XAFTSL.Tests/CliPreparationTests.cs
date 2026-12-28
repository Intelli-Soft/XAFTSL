namespace XAFTSL.Tests;

public class CliPreparationTests
{
    [Fact]
    public void CheckArgumentsAreCorrect_ValidRequiredArguments_ReturnsTrue()
    {
        var prep = new Preparation();
        string[] args =
        {
            "/n:MyApp.Loc",
            "/d:/tmp/out/Loc.cs",
            "/x:/tmp/Model.xafml",
            "/l:C",
            "/t:FirstToUpper",
            "/f:DotNetSixPlus"
        };

        Assert.True(prep.CheckArgumentsAreCorrect(args));
        Assert.True(prep.ConvertArgumentToEnumAreCorrect());
    }

    [Fact]
    public void CheckArgumentsAreCorrect_UnknownArgument_ReturnsFalse()
    {
        var prep = new Preparation();
        string[] args =
        {
            "/n:MyApp.Loc",
            "/d:/tmp/out/Loc.cs",
            "/x:/tmp/Model.xafml",
            "/l:C",
            "/t:FirstToUpper",
            "/f:DotNetSixPlus",
            "/unknown:foo"
        };

        Assert.False(prep.CheckArgumentsAreCorrect(args));
    }

    [Fact]
    public void ConvertArgumentToEnumAreCorrect_InvalidEnumValue_ReturnsFalse()
    {
        var prep = new Preparation();
        string[] args =
        {
            "/n:MyApp.Loc",
            "/d:/tmp/out/Loc.cs",
            "/x:/tmp/Model.xafml",
            "/l:InvalidLang",
            "/t:FirstToUpper",
            "/f:DotNetSixPlus"
        };

        Assert.True(prep.CheckArgumentsAreCorrect(args));
        Assert.False(prep.ConvertArgumentToEnumAreCorrect());
    }

    [Fact]
    public void GenerateCode_EndToEnd_WritesGeneratedFile()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "xaftsl-test-" + Guid.NewGuid());
        Directory.CreateDirectory(tempDir);

        try
        {
            string xafmlPath = Path.Combine(tempDir, "Model.xafml");
            string outputPath = Path.Combine(tempDir, "sub", "Localization.g.cs");

            File.WriteAllText(xafmlPath, """
                <Application>
                  <Localization>
                    <LocalizationGroup Name="Messages">
                      <LocalizationItem Name="SaveSuccess" />
                    </LocalizationGroup>
                  </Localization>
                </Application>
                """);

            var prep = new Preparation();
            string[] args =
            {
                "/n:TestApp.Localization",
                $"/d:{outputPath}",
                $"/x:{xafmlPath}",
                "/l:C",
                "/t:FirstToUpper",
                "/f:DotNetSixPlus",
                "/pre:Loc_"
            };

            Assert.True(prep.CheckArgumentsAreCorrect(args));
            Assert.True(prep.ConvertArgumentToEnumAreCorrect());
            Assert.True(prep.GenerateCode());
            Assert.True(File.Exists(outputPath));

            string generated = File.ReadAllText(outputPath);
            Assert.Contains("namespace TestApp.Localization", generated);
            Assert.Contains("Loc_SaveSuccess", generated);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
