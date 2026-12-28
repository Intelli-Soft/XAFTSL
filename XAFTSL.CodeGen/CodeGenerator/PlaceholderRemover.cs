//-----------------------------------------------------------------------
// <copyright file="PlaceholderRemover.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Text.RegularExpressions;

namespace XAFTSL.CodeGen.CodeGenerator
{
    internal class PlaceholderRemover
    {
        private static readonly Regex s_irregularCharsRegex = new(@"[<>'""/;`%@]", RegexOptions.Compiled);
        private static readonly Regex s_placeholderRegex = new(@"\{\s*(\d+)\s*\}", RegexOptions.Compiled);

        private readonly string myName;
        private readonly List<string> myListOfPlaceHolders = new();
        private int myCountOfPlaceHolder;
        private string myReturnNameWithoutPlaceHolder = string.Empty;

        public PlaceholderRemover(string name)
        {
            myName = name ?? string.Empty;
            myReturnNameWithoutPlaceHolder = myName;
            CheckForPlaceHolder();
        }

        internal void CheckForPlaceHolder()
        {
            myCountOfPlaceHolder = s_placeholderRegex.Matches(myName).Count;
            if (myCountOfPlaceHolder > 0)
            {
                PartGivenString();
            }
            else
            {
                myReturnNameWithoutPlaceHolder = RemoveIrregularCharacters(myName);
            }
        }

        internal void PartGivenString()
        {
            var locMatch = s_placeholderRegex.Match(myName);
            myReturnNameWithoutPlaceHolder = myName;
            while (locMatch.Success)
            {
                string normalizedPlaceholder = $"{{{locMatch.Groups[1].Value}}}";
                if (!myListOfPlaceHolders.Contains(normalizedPlaceholder))
                {
                    myListOfPlaceHolders.Add(normalizedPlaceholder);
                }

                myReturnNameWithoutPlaceHolder = myReturnNameWithoutPlaceHolder.Replace(locMatch.Value, "_");
                locMatch = locMatch.NextMatch();
            }

            if (myReturnNameWithoutPlaceHolder.EndsWith("_"))
            {
                myReturnNameWithoutPlaceHolder = myReturnNameWithoutPlaceHolder.TrimEnd('_');
            }

            myReturnNameWithoutPlaceHolder = RemoveIrregularCharacters(myReturnNameWithoutPlaceHolder);
        }

        internal static string RemoveIrregularCharacters(string stringToCheck)
        {
            return s_irregularCharsRegex.Replace(stringToCheck, string.Empty);
        }

        public int Count() => myCountOfPlaceHolder;

        public List<string> GetListOfPlaceHolders() => myListOfPlaceHolders;

        public bool HasPlaceholder() => myListOfPlaceHolders.Count > 0;

        public string NameWithoutPlaceHolder() => myReturnNameWithoutPlaceHolder;

        public override string ToString() => myReturnNameWithoutPlaceHolder;
    }
}
