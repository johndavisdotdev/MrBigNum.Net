# MrBigNum.Net.Gmp

Managed GMP APIs for MrBigNum.Net, including arbitrary-precision integer, rational, and random helpers backed by bundled native GMP runtime assets.

## License notice for native dependencies

**I AM NOT A LAWYER / THIS IS NOT LEGAL ADVICE, but take notice:** this package bundles native LGPLv3-family GMP binaries. Dynamic-link redistribution is generally OK for many commercial and non-commercial uses when you preserve notices and relinking rights. Static-link redistribution generally requires source/object disclosure obligations so recipients can relink or modify the LGPL component. You are responsible for verifying your own use case, distribution model, and license obligations before shipping an application that uses this package.

## Install

```bash
dotnet add package MrBigNum.Net.Gmp --version 0.1.0-preview.1
```

Native binaries are included under `runtimes/<rid>/native/` for `osx-arm64`, `osx-x64`, `linux-x64`, `linux-arm64`, and `win-x64` in release packages.