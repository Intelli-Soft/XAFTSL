//-----------------------------------------------------------------------
// <copyright file="CodeGeneratorBase.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Text;
using XAFTSL.CodeGen.Enums;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.CodeGenerator
{
    public abstract class CodeGeneratorBase : ICodeGenerator
    {
        protected StringBuilder CodeBuilder { get; } = new();

        public void GenerateCode(ICodeGenProperties codeProperty, List<INode> data)
        {
            CodeBuilder.Clear();

            WriteHeader();
            WriteImports(codeProperty);

            bool hasNamespace = !string.IsNullOrEmpty(codeProperty.Namespace);
            if (hasNamespace)
            {
                WriteNamespaceStart(codeProperty.Namespace);
            }

            var flattenedNames = Common.GetNames(data);
            var groupedNames = flattenedNames.GroupBy(item => item.GroupName);

            var classNamingProperties = new CodeGenProperties
            {
                CodeGenerator = codeProperty.CodeGenerator,
                FrameworkVersion = codeProperty.FrameworkVersion,
                Namespace = codeProperty.Namespace,
                TextChange = TypeOfTextChange.FirstToUpper,
                Prefix = string.Empty,
                Postfix = string.Empty
            };

            int baseIndent = hasNamespace ? 1 : 0;

            foreach (var group in groupedNames)
            {
                var classSegments = group.Key.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
                int classDepth = 0;

                foreach (var segment in classSegments)
                {
                    var lastItem = segment.Split('.').Last();
                    var className = Domain.Rename.PropertyName(lastItem, classNamingProperties);
                    if (string.IsNullOrEmpty(className))
                        continue;

                    WriteClassStart(className, baseIndent + classDepth);
                    classDepth++;
                }

                int memberIndent = baseIndent + classDepth;

                foreach (LocalizationNaming item in group)
                {
                    if (string.IsNullOrEmpty(item.PropertyName))
                        continue;

                    var placeholder = new PlaceholderRemover(item.PropertyName);
                    var memberName = Domain.Rename.PropertyName(placeholder.NameWithoutPlaceHolder(), codeProperty);
                    if (string.IsNullOrEmpty(memberName))
                        continue;

                    int placeholderCount = placeholder.GetListOfPlaceHolders().Count;
                    bool generateMethod = placeholder.HasPlaceholder()
                        || codeProperty.FrameworkVersion == TypeOfVersion.DotNetSixPlus;

                    if (generateMethod)
                    {
                        WriteMethod(memberName, item.GroupName, item.PropertyName, placeholderCount, codeProperty.FrameworkVersion, memberIndent);
                    }
                    else
                    {
                        WriteProperty(memberName, item.GroupName, item.PropertyName, memberIndent);
                    }
                }

                for (int level = classDepth - 1; level >= 0; level--)
                {
                    WriteClassEnd(baseIndent + level);
                }
            }

            if (hasNamespace)
            {
                WriteNamespaceEnd();
            }
        }

        public string GetCode() => CodeBuilder.ToString();

        public void Dispose()
        {
            // No unmanaged resources to release.
        }

        protected static string Tabs(int count) => new('\t', count);

        protected abstract void WriteHeader();
        protected abstract void WriteImports(ICodeGenProperties codeProperty);
        protected abstract void WriteNamespaceStart(string namespaceName);
        protected abstract void WriteNamespaceEnd();
        protected abstract void WriteClassStart(string className, int indentLevel);
        protected abstract void WriteClassEnd(int indentLevel);
        protected abstract void WriteMethod(string memberName, string groupName, string originalPropertyName, int placeholderCount, TypeOfVersion frameworkVersion, int indentLevel);
        protected abstract void WriteProperty(string memberName, string groupName, string originalPropertyName, int indentLevel);
    }
}
