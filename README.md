# Package Symbols Manager

Automatic system for managing conditional compilation symbols based on Unity packages present in the project.

## Description

**PackageSymbolsManager** automatically monitors installed Unity packages and adds/removes conditional compilation symbols in `Project Settings > Player > Scripting Define Symbols`.

This allows you to write code that depends on optional packages by wrapping it with preprocessor directives `#if SYMBOLNAME / #endif`. If a package is removed, the code that uses it is simply excluded from compilation, avoiding errors.

## How It Works

1. When the Unity editor starts, the system checks which packages are installed
2. For each package configured in the `PACKAGE_DEFINES` dictionary, it adds the corresponding symbol if the package is present
3. If a package is removed, the symbol is automatically removed from Scripting Define Symbols
4. The check can be executed manually from the menu `Tools > Package Symbols > Check packages`

## Configuration

Edit the `PACKAGE_DEFINES` dictionary in `PackageSymbolsManager.cs` to add new packages:

```csharp
private static readonly Dictionary<string, string> PACKAGE_DEFINES = new Dictionary<string, string>()
{
    { "com.inimart.sessionlogger", "SESSION_LOGGER" },
    { "com.unity.textmeshpro", "TEXTMESHPRO_PRESENT" }
};
```

- **Key**: Unity package name (as it appears in `manifest.json`)
- **Value**: name of the conditional compilation symbol to define

## Usage

Once configured, you can use the symbols in your code:

```csharp
#if SESSION_LOGGER
using SessionLogger;

public class MyClass
{
    public void LogSomething()
    {
        SessionLog.Info("Log message");
    }
}
#endif
```

If the `com.inimart.sessionlogger` package is removed, the `SESSION_LOGGER` symbol is automatically disabled and the code above is excluded from compilation, avoiding missing reference errors.

## Compatibility

- Unity 2019.1 or higher
- Supports both Unity 2021.2+ (new API) and previous versions

## Editor Menu

- **Tools > Package Symbols > Check packages**: forces a manual package check and updates symbols
