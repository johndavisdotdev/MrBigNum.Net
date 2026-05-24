# MrBigNum.Net

MrBigNum.Net provides three separate managed .NET APIs over arbitrary-precision native math libraries:

- `MrBigNum.Net.Gmp` — managed GMP integer/rational/random APIs.
- `MrBigNum.Net.Mpir` — managed MPIR integer/rational/random APIs.
- `MrBigNum.Net.Mpfr` — managed MPFR floating-point APIs.

The wrapper code is licensed under MIT. The bundled native libraries keep their upstream LGPLv3-family licenses.

## License notice for native dependencies

**I AM NOT A LAWYER / THIS IS NOT LEGAL ADVICE, but take notice:** these packages bundle native LGPLv3-family libraries. Dynamic-link redistribution is generally OK for many commercial and non-commercial uses when you preserve notices and relinking rights. Static-link redistribution generally requires source/object disclosure obligations so recipients can relink or modify the LGPL component. You are responsible for verifying your own use case, distribution model, and license obligations before shipping an application that uses these packages.

## Install

```bash
dotnet add package MrBigNum.Net.Gmp --version 0.1.0-preview.1
dotnet add package MrBigNum.Net.Mpir --version 0.1.0-preview.1
dotnet add package MrBigNum.Net.Mpfr --version 0.1.0-preview.1
```

## Native runtime assets

NuGet packages include native binaries under `runtimes/<rid>/native/` for these release RIDs:

- `osx-arm64`
- `osx-x64`
- `linux-x64`
- `linux-arm64`
- `win-x64`

Local development may only have the host RID populated. The release workflow builds all five RID native artifacts before packing.

## Repository layout

- `src/Gmp/Gmp.Net` — managed GMP package project.
- `src/Mpir/Mpir.Net` — managed MPIR package project.
- `src/Mpfr/Mpfr.Net` — managed MPFR package project.
- `src/*.Net.Native` — source-generated P/Invoke projects.
- `runtimes/<rid>/native/` — staged native libraries used by tests and NuGet packing.
- `build/MrBigNum.NativeBuild.*` — reusable MSBuild native-build template imports.

## Verify locally

```bash
dotnet build MrBigNum.Net.slnx
dotnet test --solution MrBigNum.Net.slnx
dotnet pack -c Release src/Gmp/Gmp.Net/Gmp.Net.csproj
dotnet pack -c Release src/Mpir/Mpir.Net/Mpir.Net.csproj
dotnet pack -c Release src/Mpfr/Mpfr.Net/Mpfr.Net.csproj
```
