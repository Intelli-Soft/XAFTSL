//-----------------------------------------------------------------------
// <copyright file="Rename.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Globalization;
using System.Text;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.Domain
{
    internal static class Rename
    {
        private static readonly IReservedWords s_csharpReservedWords = new CodeGenerator.CSharp.ReservedWords();
        private static readonly IReservedWords s_vbReservedWords = new CodeGenerator.VisualBasic.ReservedWords();

        public static string PropertyName(string originalName, ICodeGenProperties generatorProperty)
        {
            if (string.IsNullOrWhiteSpace(originalName))
                return string.Empty;

            string locReturnName = originalName.Trim();

            var locAllWords = locReturnName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int locItemIndex = 0; locItemIndex < locAllWords.Length; locItemIndex++)
            {
                string word = locAllWords[locItemIndex];
                switch (generatorProperty.TextChange)
                {
                    case Enums.TypeOfTextChange.None:
                        break;

                    case Enums.TypeOfTextChange.FirstToUpper:
                        locAllWords[locItemIndex] = word.Length == 1
                            ? char.ToUpper(word[0]).ToString()
                            : char.ToUpper(word[0]) + word.Substring(1);
                        break;

                    case Enums.TypeOfTextChange.ToLower:
                        locAllWords[locItemIndex] = word.ToLower();
                        break;

                    case Enums.TypeOfTextChange.ToUpper:
                        locAllWords[locItemIndex] = word.ToUpper();
                        break;
                }
            }

            locReturnName = SanitizeIdentifier(string.Concat(locAllWords));

            if (!string.IsNullOrEmpty(generatorProperty.Prefix))
            {
                locReturnName = SanitizeIdentifier(generatorProperty.Prefix.Trim()) + locReturnName;
            }
            if (!string.IsNullOrEmpty(generatorProperty.Postfix))
            {
                locReturnName += SanitizeIdentifier(generatorProperty.Postfix.Trim());
            }

            if (locReturnName.Length > 0 && char.IsDigit(locReturnName[0]))
            {
                locReturnName = "_" + locReturnName;
            }

            IReservedWords? locReservedWords = generatorProperty.CodeGenerator switch
            {
                Enums.TypeOfCodeGenerator.C => s_csharpReservedWords,
                Enums.TypeOfCodeGenerator.VB => s_vbReservedWords,
                _ => null
            };

            return locReservedWords?.GetPropertyName(locReturnName) ?? locReturnName;
        }

        private static string SanitizeIdentifier(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (IsValidIdentifierChar(c))
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static bool IsValidIdentifierChar(char c)
        {
            if (char.IsLetterOrDigit(c) || c == '_')
                return true;

            UnicodeCategory category = CharUnicodeInfo.GetUnicodeCategory(c);
            return category is UnicodeCategory.NonSpacingMark
                or UnicodeCategory.SpacingCombiningMark
                or UnicodeCategory.ConnectorPunctuation;
        }
    }
}
