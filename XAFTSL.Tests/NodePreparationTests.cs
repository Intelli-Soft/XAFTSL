using XAFTSL.CodeGen.CodeGenerator;
using XAFTSL.CodeGen.Domain;

namespace XAFTSL.Tests;

public class NodePreparationTests
{
    private const string SampleXafml = """
        <?xml version="1.0" encoding="utf-8"?>
        <Application>
          <Localization>
            <LocalizationGroup Name="Messages" IsNewNode="True">
              <LocalizationItem Value="Hello" Name="WelcomeMessage" IsNewNode="True" />
              <LocalizationGroup Name="Errors" IsNewNode="True">
                <LocalizationItem Name="NotFound" Value="Item {0} not found" IsNewNode="True" />
                <LocalizationItem IsNewNode="True" Name="AccessDenied" Value="Access denied" />
              </LocalizationGroup>
            </LocalizationGroup>
          </Localization>
        </Application>
        """;

    [Fact]
    public void FromXml_ParsesTopLevelAndNestedLocalizationItems()
    {
        var prep = NodePreparation.FromXml(SampleXafml);

        Assert.True(prep.FileIsXAFMLFile);

        var nodes = prep.GetNodes();
        Assert.Single(nodes);
        Assert.Equal("Messages", nodes[0].NodeName);

        // Top-level LocalizationItem directly under top-level LocalizationGroup
        Assert.NotNull(nodes[0].NodeData);
        Assert.Single(nodes[0].NodeData!);
        Assert.Equal("WelcomeMessage", nodes[0].NodeData![0].PropertyName);
        Assert.True(nodes[0].NodeData![0].IsAllowedToExport);

        // Nested LocalizationGroup items regardless of attribute order
        Assert.Single(nodes[0].ChildNodes);
        var errorsNode = nodes[0].ChildNodes[0];
        Assert.Equal("Errors", errorsNode.NodeName);
        Assert.NotNull(errorsNode.NodeData);
        Assert.Equal(2, errorsNode.NodeData!.Count);
        Assert.Equal("NotFound", errorsNode.NodeData[0].PropertyName);
        Assert.Equal("AccessDenied", errorsNode.NodeData[1].PropertyName);
    }

    [Fact]
    public void Common_GetNames_FlattensWithoutLeadingBackslash()
    {
        var prep = NodePreparation.FromXml(SampleXafml);
        var names = Common.GetNames(prep.GetNodes());

        Assert.Equal(3, names.Count);
        Assert.Equal("Messages", names[0].GroupName);
        Assert.Equal("WelcomeMessage", names[0].PropertyName);
        Assert.Equal(@"Messages\Errors", names[1].GroupName);
        Assert.Equal("NotFound", names[1].PropertyName);
        Assert.Equal(@"Messages\Errors", names[2].GroupName);
        Assert.Equal("AccessDenied", names[2].PropertyName);
    }

    [Fact]
    public void Common_GetNames_HandlesBracesInGroupNameWithoutFormatException()
    {
        const string xml = """
            <Application>
              <Localization>
                <LocalizationGroup Name="Group{0}">
                  <LocalizationItem Name="Item1" />
                </LocalizationGroup>
              </Localization>
            </Application>
            """;

        var prep = NodePreparation.FromXml(xml);
        var names = Common.GetNames(prep.GetNodes());

        Assert.Single(names);
        Assert.Equal("Group{0}", names[0].GroupName);
    }

    [Fact]
    public void Common_GetNames_PreservesTrailingWhitespaceInGroupName()
    {
        const string xml = """
            <Application>
              <Localization>
                <LocalizationGroup Name="Messages">
                  <LocalizationGroup Name="Errors ">
                    <LocalizationItem Name="NotFound" />
                  </LocalizationGroup>
                </LocalizationGroup>
              </Localization>
            </Application>
            """;

        var prep = NodePreparation.FromXml(xml);
        var names = Common.GetNames(prep.GetNodes());

        Assert.Single(names);
        Assert.Equal(@"Messages\Errors ", names[0].GroupName);
    }

    [Fact]
    public void FromXml_InvalidXml_ReturnsFileIsNotXafml()
    {
        var prep = NodePreparation.FromXml("<not valid xml");
        Assert.False(prep.FileIsXAFMLFile);
        Assert.Empty(prep.GetNodes());
    }

    [Fact]
    public void FromXml_NonXafmlRoot_ReturnsFileIsNotXafml()
    {
        var prep = NodePreparation.FromXml("<Configuration><Setting Name=\"Foo\" /></Configuration>");
        Assert.False(prep.FileIsXAFMLFile);
        Assert.Empty(prep.GetNodes());
    }

    [Fact]
    public void Constructor_NonExistentFile_ReturnsFileIsNotXafml()
    {
        var prep = new NodePreparation(Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xafml"));
        Assert.False(prep.FileIsXAFMLFile);
    }
}
