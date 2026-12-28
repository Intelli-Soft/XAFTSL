//-----------------------------------------------------------------------
// <copyright file="Preparation.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Text;
using XAFTSL.CodeGen.CodeGenerator;
using XAFTSL.CodeGen.Domain;
using XAFTSL.CodeGen.Enums;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL
{
    internal class Preparation
    {
        private static readonly string[] s_knownPrefixes =
        {
            "/n:", "/d:", "/x:", "/l:", "/t:", "/f:", "/pre:", "/post:"
        };

        private string myDestinationArgument = string.Empty;
        private string myFrameworkArgument = string.Empty;
        private string myLanguageArgument = string.Empty;
        private string myNameSpaceArgument = string.Empty;
        private NodePreparation? myNodePreparation;
        private string myPostFixArgument = string.Empty;
        private string myPrefixArgument = string.Empty;
        private string myTextOptionsArgument = string.Empty;
        private TypeOfCodeGenerator myTypeOfCodeGenerator;
        private TypeOfTextChange myTypeOfTextChange;
        private TypeOfVersion myTypeOfVersion;
        private string myXafmlArgument = string.Empty;

        private static string GetArgumentValue(string[] args, string prefix)
        {
            string? match = args.FirstOrDefault(arg => arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
            return match == null ? string.Empty : match.Substring(prefix.Length);
        }

        public bool CheckArgumentsAreCorrect(string[] args)
        {
            bool locReturnValue = true;

            foreach (string arg in args)
            {
                if (!s_knownPrefixes.Any(prefix => arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                {
                    Console.WriteLine($"Unknown argument: {arg}");
                    locReturnValue = false;
                }
            }

            myNameSpaceArgument = GetArgumentValue(args, "/n:");
            myDestinationArgument = GetArgumentValue(args, "/d:");
            myXafmlArgument = GetArgumentValue(args, "/x:");
            myLanguageArgument = GetArgumentValue(args, "/l:");
            myTextOptionsArgument = GetArgumentValue(args, "/t:");
            myFrameworkArgument = GetArgumentValue(args, "/f:");
            myPrefixArgument = GetArgumentValue(args, "/pre:");
            myPostFixArgument = GetArgumentValue(args, "/post:");

            if (string.IsNullOrEmpty(myNameSpaceArgument))
            {
                Console.WriteLine("Missing argument: /n:namespace");
                locReturnValue = false;
            }

            if (string.IsNullOrEmpty(myDestinationArgument))
            {
                Console.WriteLine("Missing argument: /d:destination");
                locReturnValue = false;
            }

            if (string.IsNullOrEmpty(myXafmlArgument))
            {
                Console.WriteLine("Missing argument: /x:xafml file");
                locReturnValue = false;
            }

            if (string.IsNullOrEmpty(myLanguageArgument))
            {
                Console.WriteLine("Missing argument: /l:language");
                locReturnValue = false;
            }

            if (string.IsNullOrEmpty(myTextOptionsArgument))
            {
                Console.WriteLine("Missing argument: /t:textoptions");
                locReturnValue = false;
            }

            if (string.IsNullOrEmpty(myFrameworkArgument))
            {
                Console.WriteLine("Missing argument: /f:framework");
                locReturnValue = false;
            }

            return locReturnValue;
        }

        public bool CheckXAFMLFile(string fileName)
        {
            if (!File.Exists(fileName))
                return false;

            try
            {
                myNodePreparation = new NodePreparation(fileName);
                return myNodePreparation.FileIsXAFMLFile;
            }
            catch
            {
                return false;
            }
        }

        public bool ConvertArgumentToEnumAreCorrect()
        {
            bool locReturnValue = true;

            if (!Enum.TryParse(myLanguageArgument, ignoreCase: true, out myTypeOfCodeGenerator)
                || !Enum.IsDefined(typeof(TypeOfCodeGenerator), myTypeOfCodeGenerator))
            {
                Console.WriteLine("Wrong argument: /l:language");
                locReturnValue = false;
            }

            if (!Enum.TryParse(myTextOptionsArgument, ignoreCase: true, out myTypeOfTextChange)
                || !Enum.IsDefined(typeof(TypeOfTextChange), myTypeOfTextChange))
            {
                Console.WriteLine("Wrong argument: /t:textoptions");
                locReturnValue = false;
            }

            if (!Enum.TryParse(myFrameworkArgument, ignoreCase: true, out myTypeOfVersion)
                || !Enum.IsDefined(typeof(TypeOfVersion), myTypeOfVersion))
            {
                Console.WriteLine("Wrong argument: /f:framework");
                locReturnValue = false;
            }

            return locReturnValue;
        }

        public bool GenerateCode()
        {
            if (!CheckXAFMLFile(myXafmlArgument))
            {
                Console.WriteLine("Wrong argument: /x:xafml file does not exist or is not a xafml file");
                return false;
            }

            if (myNodePreparation == null)
            {
                Console.WriteLine("Missing node preparation");
                return false;
            }

            ICodeGenProperties locCodeProperty = new CodeGenProperties
            {
                CodeGenerator = myTypeOfCodeGenerator,
                Namespace = myNameSpaceArgument,
                FrameworkVersion = myTypeOfVersion,
                TextChange = myTypeOfTextChange,
                Postfix = myPostFixArgument,
                Prefix = myPrefixArgument
            };

            using ICodeGenerator locCodeGenerator = locCodeProperty.CodeGenerator == TypeOfCodeGenerator.C
                ? new CodeGen.CodeGenerator.CSharp.Factory()
                : new CodeGen.CodeGenerator.VisualBasic.Factory();

            locCodeGenerator.GenerateCode(locCodeProperty, myNodePreparation.GetNodes());
            string locReturn = locCodeGenerator.GetCode();

            string? destinationDir = Path.GetDirectoryName(myDestinationArgument);
            if (!string.IsNullOrEmpty(destinationDir))
            {
                Directory.CreateDirectory(destinationDir);
            }

            File.WriteAllText(myDestinationArgument, locReturn, Encoding.UTF8);
            return true;
        }
    }
}
