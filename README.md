
# XAFTSL

[![CI](https://github.com/Intelli-Soft/XAFTSL/actions/workflows/ci.yml/badge.svg)](https://github.com/Intelli-Soft/XAFTSL/actions/workflows/ci.yml)
![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%20Standard%202.0-512BD4)
![DevExpress XAF](https://img.shields.io/badge/DevExpress%20XAF-v19.x%20--%20v26.x%2B-FF7200)
![License](https://img.shields.io/badge/License-MIT-green.svg)

Welcome to XAFTSL => ***XAF*** ***T***ype ***S***afe ***L***ocalization

> **Looking for a Roslyn Source Generator + IDE extensions?** Check out the successor project [IntelliSoft.XAF.Localization](https://github.com/Intelli-Soft/IntelliSoft.XAF.Localization).

This software can help to create a type safe way for using custom string localization in DevExpress XAF.

When you have to work with "CaptionHelper.GetLocalizedText" method, this is for you!

The DevExpress documentation for this: https://docs.devexpress.com/eXpressAppFramework/112655/localization/how-to-localize-custom-string-constants

This software is based on my other repository:
https://github.com/Intelli-Soft/XAFCodeGenCustomLocalization

The big difference is, that with the other repository you have a WinForms UI to easy generate the code.
This software comes without UI and is fully .NET 8.0 supported.

## Supported DevExpress XAF Versions

XAFTSL has **no compile-time dependency on a specific DevExpress NuGet version** — it generates pure C# or VB.NET code targeting XAF's localization APIs:

| `/f:` Framework Option | Generated XAF API | Supported DevExpress XAF Versions | Target Frameworks & Platforms |
| --- | --- | --- | --- |
| `DotNetSixPlus` *(recommended)* | `ICaptionHelperProvider` (`DevExpress.ExpressApp.Services.Localization`) | **DevExpress XAF v22.1 – v26.x+** | .NET 6, .NET 7, .NET 8, .NET 9, .NET 10, .NET 11+ (Blazor Server, WinForms, Web API) |
| `DotNetFive` | `CaptionHelper.GetLocalizedText` (`DevExpress.ExpressApp.Utils`) | **DevExpress XAF v19.x – v26.x+** | .NET Framework 4.6.2+, .NET Core 3.1, .NET 5+ (WinForms, WebForms, legacy XAF modules) |


## Usage

```cmd
XAFTSL.exe [options]

 /?               - Show the help screen.
 /n:namespace     - Namespace of the generated code.
 /d:destination   - Filename of the generated code.
 /x:xafml file    - Filename of the xafml file.
 /l:language      - Language of the generated code.     Possible values: 'C', 'VB'
 /t:textoptions   - Text options of the generated code. Possible values: 'None', 'FirstToUpper', 'ToLower', 'ToUpper'
 /f:framework     - Framework of the generated code.    Possible values: 'DotNetFive', 'DotNetSixPlus'

All of the above arguments are needed to execute the application correctly.
Optional arguments:

 /pre:prefix      - Prefix of the generated code.
 /post:suffix     - Suffix of the generated code.
```


## Authors

- [@Intell!Soft](https://www.github.com/Intelli-Soft)


## License

[MIT](https://choosealicense.com/licenses/mit/)


## Support me

[I would be happy to get a pizza....](https://www.buymeacoffee.com/IntelliSoft)




