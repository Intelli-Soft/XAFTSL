//-----------------------------------------------------------------------
// <copyright file="Header.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

using System.Text;

namespace XAFTSL.CodeGen.CodeGenerator.CSharp
{
    internal static class Header
    {
        internal static void AddHeader(StringBuilder codeBuilder)
        {
            codeBuilder.AppendLine(
                @"//|----------------------------------------------------------------------------------------------------------------------------|");
            codeBuilder.AppendLine(
                @"//| This file was created by software generation                              ╭━━┳━╮╱╭┳━━━━┳━━━┳╮╱╱╭╮╱╱╭┳━━━┳━━━┳━━━┳━━━━╮     |");
            codeBuilder.AppendLine(
                @"//| Each change of code within this file,                                     ╰┫┣┫┃╰╮┃┃╭╮╭╮┃╭━━┫┃╱╱┃┃╱╱┃┃╭━╮┃╭━╮┃╭━━┫╭╮╭╮┃     |");
            codeBuilder.AppendLine(
                @"//| will be rewritten, when a new build is done                               ╱┃┃┃╭╮╰╯┣╯┃┃╰┫╰━━┫┃╱╱┃┃╱╱┃┃╰━━┫┃╱┃┃╰━━╋╯┃┃╰╯     |");
            codeBuilder.AppendLine(
                @"//| (c) by Intell!Soft / Harald Bacik, All rights reserved.                   ╱┃┃┃┃╰╮┃┃╱┃┃╱┃╭━━┫┃╱╭┫┃╱╭╋┻━━╮┃┃╱┃┃╭━━╯╱┃┃       |");
            codeBuilder.AppendLine(
                $"//| Created: {DateTime.Now}                                              ╭┫┣┫┃╱┃┃┃╱┃┃╱┃╰━━┫╰━╯┃╰━╯┣┫╰━╯┃╰━╯┃┃╱╱╱╱┃┃       |");
            codeBuilder.AppendLine(
                @"//|                                                                           ╰━━┻╯╱╰━╯╱╰╯╱╰━━━┻━━━┻━━━┻┻━━━┻━━━┻╯╱╱╱╱╰╯       |");
            codeBuilder.AppendLine(
                @"//|----------------------------------------------------------------------------------------------------------------------------|");
            codeBuilder.AppendLine();
        }
    }
}
