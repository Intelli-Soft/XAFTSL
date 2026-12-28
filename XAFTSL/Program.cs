//-----------------------------------------------------------------------
// <copyright file="Program.cs" company="Intell!Soft">
//     Author: Harald Bacik
//     Copyright (c) Intell!Soft. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace XAFTSL
{
    internal class Program
    {
        static int Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            if (args.Length > 0 && args[0] == "/?")
            {
                Help.Show();
                return 0;
            }

            if (args.Length < 6 || args.Length > 8)
            {
                Help.Show();
                return 1;
            }

            Header.ShowToConsole();
            var locPreparation = new Preparation();

            if (!locPreparation.CheckArgumentsAreCorrect(args))
                return 1;

            if (!locPreparation.ConvertArgumentToEnumAreCorrect())
                return 1;

            try
            {
                if (locPreparation.GenerateCode())
                {
                    Console.WriteLine("Code generation done successfully.");
                    Console.WriteLine("Have fun, using strong typed localization now!");
                    return 0;
                }

                Console.WriteLine("Code generation failed.");
                return 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 1;
            }
        }
    }
}
