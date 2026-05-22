# MrBigNum.Net

MrBigNum.Net will provide three separate managed .NET APIs over arbitrary-precision native math libraries:

- `Gmp.Net`
- `Mpir.Net`
- `Mpfr.Net`

This repository currently contains the Wave 0 scaffold only: solution layout, shared MSBuild conventions, a reusable native `.makeproj` template, TUnit test conventions, and CI plumbing. Native GMP/MPIR/MPFR source clones, P/Invoke declarations, and public managed API implementations land in later waves.

## Repository layout

- `MrBigNum.Net.slnx` — root SLNX solution.
- `src/Gmp/Gmp.Net` — placeholder managed package project for GMP.
- `src/Mpir/Mpir.Net` — placeholder managed package project for MPIR.
- `src/Mpfr/Mpfr.Net` — placeholder managed package project for MPFR.
- `tests/MrBigNum.Scaffold.Tests` — minimal TUnit project establishing test conventions.
- `build/MrBigNum.NativeBuild.*` — reusable MSBuild native-build template imports.
- `native/smoke/hello.makeproj` — hello-world native smoke project proving the template.

## Verify locally

```bash
dotnet restore MrBigNum.Net.slnx
dotnet build MrBigNum.Net.slnx --no-restore
dotnet test --solution MrBigNum.Net.slnx --no-build
dotnet build native/smoke/hello.makeproj /p:NativeRid=osx-arm64
```

Use the RID that matches your local host for the native smoke command. Wave 0 CI covers `osx-arm64`, `osx-x64`, `linux-x64`, `linux-arm64`, and `win-x64`.
