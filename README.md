# C# codegen writes geolocation values that do not compile

`Program.cs` is the unmodified output of Playwright 1.66.1:

```sh
npx playwright@1.66.1 codegen --target=csharp --channel=chrome --geolocation=37.819722,-122.478611 --output=Program.cs about:blank
```

## Steps

Requires the .NET 8 SDK or later. No browser is needed.

```sh
dotnet build
```

## Expected

The generated script compiles.

## Actual

```text
Program.cs(15,20): error CS0266: Cannot implicitly convert type 'decimal' to 'float'. An explicit conversion exists (are you missing a cast?)
Program.cs(16,21): error CS0266: Cannot implicitly convert type 'decimal' to 'float'. An explicit conversion exists (are you missing a cast?)
```

`Geolocation.Latitude` and `Geolocation.Longitude` are `float` in Playwright .NET, but the generated values end in `m`, which makes them `decimal`. The project builds after changing `m` to `f` on both lines.
