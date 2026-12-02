# Changelog

## v1.2.0

[compare changes](https://github.com/UnDotNet/BootstrapEmail/compare/v1.1.2...v1.2.0)

### 🚀 Enhancements

- Target netstandard2.0 and net10.0, update dependencies, strong-name sign ([#2](https://github.com/UnDotNet/BootstrapEmail/pull/2))
  - Targets netstandard2.0 and net10.0 (was net6.0 and net8.0); .NET Framework 4.6.2+ uses the netstandard2.0 build
  - Strong-name signed, public key token `b133da57fcd6cae9`; AssemblyVersion stays 1.1.2.0, so apps built against 1.1.2 keep working
  - UnDotNet.HtmlToText 1.3.1: text output puts each table row on its own line and spaces its cells
  - No longer depends on Microsoft.Extensions.FileProviders.Embedded (it was unused); reference it directly if your app used it through this package

### 🩹 Fixes

- Update AngleSharp to 1.11.0 (GHSA-pgww-w46g-26qg), plus AngleSharp.XPath, NUglify and PreMailer.Net ([#2](https://github.com/UnDotNet/BootstrapEmail/pull/2))
- Build with the current .NET SDK, where `Reverse()` on an array no longer compiled ([#2](https://github.com/UnDotNet/BootstrapEmail/pull/2))

## v1.1.2

[compare changes](https://github.com/UnDotNet/BootstrapEmail/compare/v1.1.1...v1.1.2)

### 🩹 Fixes

- Add dark mode headers ([8da4b3b](https://github.com/UnDotNet/BootstrapEmail/commit/8da4b3b))
- Div with bg-color not being rendered ([562f7e0](https://github.com/UnDotNet/BootstrapEmail/commit/562f7e0))
- Ordering of element traversal ([4c3fcb3](https://github.com/UnDotNet/BootstrapEmail/commit/4c3fcb3))
- Text-centering classes were being incorrectly rendered ([f8f1acb](https://github.com/UnDotNet/BootstrapEmail/commit/f8f1acb))

## v1.1.1

[compare changes](https://github.com/UnDotNet/BootstrapEmail/compare/v1.1.0...v1.1.1)

### 🩹 Fixes

- Build mistake ([62bae75](https://github.com/UnDotNet/BootstrapEmail/commit/62bae75))

## v1.1.0

[compare changes](https://github.com/UnDotNet/BootstrapEmail/compare/v1.0.0...v1.1.0)

### 🚀 Enhancements

- Add dark mode, tailwind colors, shadows ([039706a](https://github.com/UnDotNet/BootstrapEmail/commit/039706a))

## v1.0.0

### 🚀 Enhancements

- Version 1 ([6ae4de9](https://github.com/UnDotNet/BootstrapEmail/commit/6ae4de9))

## v1.0.0

- Initial Release
