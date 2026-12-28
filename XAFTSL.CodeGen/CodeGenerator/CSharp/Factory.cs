//-----------------------------------------------------------------------
// <copyright file="Factory.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using XAFTSL.CodeGen.Enums;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.CodeGenerator.CSharp
{
    public class Factory : CodeGeneratorBase
    {
        protected override void WriteHeader()
        {
            Header.AddHeader(CodeBuilder);
        }

        protected override void WriteImports(ICodeGenProperties codeProperty)
        {
            CodeBuilder.AppendLine("using DevExpress.ExpressApp.Utils;");
            if (codeProperty.FrameworkVersion == TypeOfVersion.DotNetSixPlus)
            {
                CodeBuilder.AppendLine("using DevExpress.ExpressApp.Services.Localization;");
            }
            CodeBuilder.AppendLine();
        }

        protected override void WriteNamespaceStart(string namespaceName)
        {
            CodeBuilder.AppendLine($"namespace {namespaceName}");
            CodeBuilder.AppendLine("{");
        }

        protected override void WriteNamespaceEnd()
        {
            CodeBuilder.AppendLine("}");
        }

        protected override void WriteClassStart(string className, int indentLevel)
        {
            string indent = Tabs(indentLevel);
            CodeBuilder.AppendLine($"{indent}public partial class {className}");
            CodeBuilder.AppendLine($"{indent}{{");
        }

        protected override void WriteClassEnd(int indentLevel)
        {
            CodeBuilder.AppendLine($"{Tabs(indentLevel)}}}");
        }

        protected override void WriteMethod(
            string memberName,
            string groupName,
            string originalPropertyName,
            int placeholderCount,
            TypeOfVersion frameworkVersion,
            int indentLevel)
        {
            var parameters = new List<string>();
            var arguments = new List<string>();

            if (frameworkVersion == TypeOfVersion.DotNetSixPlus)
            {
                parameters.Add("ICaptionHelperProvider captionHelperProvider");
            }

            for (int i = 1; i <= placeholderCount; i++)
            {
                parameters.Add($"string item{i}");
                arguments.Add($"item{i}");
            }

            string getterPrefix = frameworkVersion == TypeOfVersion.DotNetSixPlus
                ? "return captionHelperProvider.GetCaptionHelper().GetLocalizedText("
                : "return CaptionHelper.GetLocalizedText(";

            string escapedGroup = EscapeVerbatim(groupName);
            string escapedItem = EscapeRegular(originalPropertyName);
            string callArgs = $@"@""\{escapedGroup}"", ""{escapedItem}""";
            if (arguments.Count > 0)
            {
                callArgs += $", new object[] {{ {string.Join(", ", arguments)} }}";
            }

            string regionIndent = Tabs(indentLevel);
            string memberIndent = Tabs(indentLevel + 1);

            CodeBuilder.AppendLine($"{regionIndent}#region Function {memberName}");
            CodeBuilder.AppendLine($"{memberIndent}public static string {memberName}({string.Join(", ", parameters)}) {{ {getterPrefix}{callArgs}); }}");
            CodeBuilder.AppendLine($"{regionIndent}#endregion");
            CodeBuilder.AppendLine();
        }

        protected override void WriteProperty(
            string memberName,
            string groupName,
            string originalPropertyName,
            int indentLevel)
        {
            string escapedGroup = EscapeVerbatim(groupName);
            string escapedItem = EscapeRegular(originalPropertyName);
            string regionIndent = Tabs(indentLevel);
            string memberIndent = Tabs(indentLevel + 1);

            CodeBuilder.AppendLine($"{regionIndent}#region Readonly Property {memberName}");
            CodeBuilder.AppendLine($@"{memberIndent}public static string {memberName} {{ get => CaptionHelper.GetLocalizedText(@""\{escapedGroup}"", ""{escapedItem}""); }}");
            CodeBuilder.AppendLine($"{regionIndent}#endregion");
            CodeBuilder.AppendLine();
        }

        private static string EscapeVerbatim(string value) => value.Replace("\"", "\"\"");

        private static string EscapeRegular(string value) => value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }
}
