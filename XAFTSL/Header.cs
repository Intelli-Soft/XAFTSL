//-----------------------------------------------------------------------
// <copyright file="Header.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace XAFTSL
{
    internal static class Header
    {
        public static void ShowToConsole()
        {
            Console.WriteLine();
            Console.WriteLine(@"//|-----------------------------------------------------------|");
            Console.WriteLine(@"//| This software generates type safe localization code       |");
            Console.WriteLine(@"//|                                                           |");
            Console.WriteLine(@"//| This software comes without warranty                      |");
            Console.WriteLine(@"//| (c) by Intell!Soft / Harald Bacik, All rights reserved.   |");
            Console.WriteLine($"//| Created: {DateTime.Now}                              |");
            Console.WriteLine(@"//|                                                           |");
            Console.WriteLine(@"//| Thank you for using my XAFTSL software.                   |");
            Console.WriteLine(@"//| The project is hosted on GitHub:                          |");
            Console.WriteLine(@"//| https://github.com/Intelli-Soft/XAFTSL                    |");
            Console.WriteLine(@"//|-----------------------------------------------------------|");
        }
    }
}
