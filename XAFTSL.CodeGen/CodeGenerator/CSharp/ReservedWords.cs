//-----------------------------------------------------------------------
// <copyright file="ReservedWords.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.CodeGenerator.CSharp
{
    public struct ReservedWords : IReservedWords
    {
        // Reserved keywords in C# (case-sensitive)
        // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/
        private static readonly HashSet<string> s_reservedWords = new(StringComparer.Ordinal)
        {
            "abstract", "as", "base", "bool", "break", "byte", "case", "catch", "char", "checked",
            "class", "const", "continue", "decimal", "default", "delegate", "do", "double", "else", "enum",
            "event", "explicit", "extern", "false", "finally", "fixed", "float", "for", "foreach", "goto",
            "if", "implicit", "in", "int", "interface", "internal", "is", "lock", "long", "namespace",
            "new", "null", "object", "operator", "out", "override", "params", "private", "protected", "public",
            "readonly", "ref", "return", "sbyte", "sealed", "short", "sizeof", "stackalloc", "static", "string",
            "struct", "switch", "this", "throw", "true", "try", "typeof", "uint", "ulong", "unchecked",
            "unsafe", "ushort", "using", "virtual", "void", "volatile", "while"
        };

        public string GetPropertyName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return propertyName;

            return s_reservedWords.Contains(propertyName)
                ? $"@{propertyName}"
                : propertyName;
        }
    }
}
