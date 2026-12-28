//-----------------------------------------------------------------------
// <copyright file="Factory.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using XAFTSL.CodeGen.Enums;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.CodeGenerator.VisualBasic
{
    public class Factory : CodeGeneratorBase
    {
        protected override void WriteHeader()
        {
            Header.AddHeader(CodeBuilder);
        }

        protected override void WriteImports(ICodeGenProperties codeProperty)
        {
            CodeBuilder.AppendLine("Imports DevExpress.ExpressApp.Utils");
            if (codeProperty.FrameworkVersion == TypeOfVersion.DotNetSixPlus)
            {
                CodeBuilder.AppendLine("Imports DevExpress.ExpressApp.Services.Localization");
            }
            CodeBuilder.AppendLine();
        }

        protected override void WriteNamespaceStart(string namespaceName)
        {
            CodeBuilder.AppendLine($"Namespace {namespaceName}");
        }

        protected override void WriteNamespaceEnd()
        {
            CodeBuilder.AppendLine("End Namespace");
        }

        protected override void WriteClassStart(string className, int indentLevel)
        {
            CodeBuilder.AppendLine($"{Tabs(indentLevel)}Partial Public Class {className}");
        }

        protected override void WriteClassEnd(int indentLevel)
        {
            CodeBuilder.AppendLine($"{Tabs(indentLevel)}End Class");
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
                parameters.Add("captionHelperProvider As ICaptionHelperProvider");
            }

            for (int i = 1; i <= placeholderCount; i++)
            {
                parameters.Add($"Item{i} As String");
                arguments.Add($"Item{i}");
            }

            string getterPrefix = frameworkVersion == TypeOfVersion.DotNetSixPlus
                ? "Return captionHelperProvider.GetCaptionHelper().GetLocalizedText("
                : "Return CaptionHelper.GetLocalizedText(";

            string escapedGroup = EscapeVbString(groupName);
            string escapedItem = EscapeVbString(originalPropertyName);
            string callArgs = $@"""\{escapedGroup}"", ""{escapedItem}""";
            if (arguments.Count > 0)
            {
                callArgs += $", New Object() {{ {string.Join(", ", arguments)} }}";
            }

            string regionIndent = Tabs(indentLevel);
            string memberIndent = Tabs(indentLevel + 1);
            string bodyIndent = Tabs(indentLevel + 2);

            CodeBuilder.AppendLine($@"{regionIndent}#Region ""Function {memberName}""");
            CodeBuilder.AppendLine($"{memberIndent}Public Shared Function {memberName}({string.Join(", ", parameters)}) As String");
            CodeBuilder.AppendLine($"{bodyIndent}{getterPrefix}{callArgs})");
            CodeBuilder.AppendLine($"{memberIndent}End Function");
            CodeBuilder.AppendLine($"{regionIndent}#End Region");
            CodeBuilder.AppendLine();
        }

        protected override void WriteProperty(
            string memberName,
            string groupName,
            string originalPropertyName,
            int indentLevel)
        {
            string escapedGroup = EscapeVbString(groupName);
            string escapedItem = EscapeVbString(originalPropertyName);
            string regionIndent = Tabs(indentLevel);
            string memberIndent = Tabs(indentLevel + 1);
            string getIndent = Tabs(indentLevel + 2);
            string bodyIndent = Tabs(indentLevel + 3);

            CodeBuilder.AppendLine($@"{regionIndent}#Region ""Read-only Property {memberName}""");
            CodeBuilder.AppendLine($"{memberIndent}Public Shared ReadOnly Property {memberName} As String");
            CodeBuilder.AppendLine($"{getIndent}Get");
            CodeBuilder.AppendLine($@"{bodyIndent}Return CaptionHelper.GetLocalizedText(""\{escapedGroup}"", ""{escapedItem}"")");
            CodeBuilder.AppendLine($"{getIndent}End Get");
            CodeBuilder.AppendLine($"{memberIndent}End Property");
            CodeBuilder.AppendLine($"{regionIndent}#End Region");
            CodeBuilder.AppendLine();
        }

        private static string EscapeVbString(string value) => value.Replace("\"", "\"\"");
    }
}
