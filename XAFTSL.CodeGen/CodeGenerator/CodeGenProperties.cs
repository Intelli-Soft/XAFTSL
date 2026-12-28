//-----------------------------------------------------------------------
// <copyright file="CodeGenProperties.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using XAFTSL.CodeGen.Enums;
using XAFTSL.CodeGen.Interfaces;

namespace XAFTSL.CodeGen.CodeGenerator
{
    public class CodeGenProperties : ICodeGenProperties
    {
        public TypeOfCodeGenerator CodeGenerator { get; set; }
        public TypeOfVersion FrameworkVersion { get; set; }
        public string Namespace { get; set; } = string.Empty;
        public string Postfix { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public TypeOfTextChange TextChange { get; set; }

        public CodeGenProperties Clone()
        {
            return new CodeGenProperties
            {
                CodeGenerator = CodeGenerator,
                FrameworkVersion = FrameworkVersion,
                Namespace = Namespace,
                Postfix = Postfix,
                Prefix = Prefix,
                TextChange = TextChange
            };
        }
    }
}
