# CrabTemplate
A project template for modding Crab Game with BepInEx.

## Getting Started
You'll need:
- Visual Studio 2022 with the ".NET desktop development" workload, or the [.NET SDK](https://dotnet.microsoft.com/download) and any editor if you're [on Linux](#linux)
- [r2modman](https://thunderstore.io/package/ebkr/r2modman/) with a Crab Game profile that has BepInEx, which you've started the game with at least once

[Download](https://github.com/lammas321/CrabTemplate/archive/refs/heads/main.zip) and extract this template, then open a terminal in the folder with `CrabTemplate.sln` and run:
```
dotnet new install .
```

You only need to do that once. From then on, choose "Crab Game Mod" when you create a new project in Visual Studio, and it'll ask for your Thunderstore team's name (or your own). The mod's name and your team's name are filled in everywhere for you.

You can also make one from a terminal, then open `MyMod/MyMod.sln`:
```
dotnet new crabmod -n MyMod --team MyTeam
```

Mods are plugins unless you choose Patcher as the mod type, or add `--modtype patcher` in a terminal. See [Making a Patcher](#making-a-patcher) for what that is.

Now start making your mod! `Plugin.cs` is where it starts, and `Patches.cs` is where it changes what the game does.

Keep the template's folder where it is, as that's where new mods are copied from.

## Your Profile
The template uses the r2modman profile named `Default`. To use another one for all of your mods, make a file named `Directory.Build.props` in the folder you keep them in:
```xml
<Project>
	<PropertyGroup>
		<ProfileDir>$(AppData)/r2modmanPlus-local/CrabGame/profiles/ProfileName</ProfileDir>

		<!-- Optional: the folder with your mods' projects, to use your own builds of them over the ones installed in the profile -->
		<ModProjectsDir>$(MSBuildThisFileDirectory)</ModProjectsDir>
	</PropertyGroup>
</Project>
```

## Building
Building only compiles your mod. Everything else is something you choose, from the list next to the green arrow in Visual Studio or from a terminal:

| Visual Studio | Terminal | What it does |
|---|---|---|
| Build | `dotnet build` | Compiles the mod |
| Install | `dotnet build -t:Install` | Compiles it and copies it into your profile, with any [other files it ships](#shipping-other-files) |
| Install and Play | `dotnet build -t:Play` | Does that, then starts the game through Steam |
| Package for Thunderstore | `dotnet build -t:Package` | Makes the `.zip` to upload, in the `Thunderstore` folder |

In Visual Studio, pick one from the list and use Start Without Debugging (Ctrl+F5, or the outlined green arrow). The result shows up in the Output window, and any problems in the Error List.

The solid green arrow (F5) does the same, but also attaches a debugger that has nothing to debug. That switches the Output window to Debug, with a message about `rundll32.exe` that you can ignore. Pick Build in its "Show output from" list to see the result.

Steam has to start the game with your profile for Install and Play to load your mods, such as through Crab Game's launch options.

## Linux
Make and build your mods from a terminal, with the commands above. The run options list is only for Visual Studio.

The `Default` profile is looked for in `~/.config/r2modmanPlus-local/CrabGame/profiles`, where r2modman usually keeps them. `$(AppData)` doesn't exist on Linux, so write the whole path if you set `ProfileDir` yourself:
```xml
<ProfileDir>/home/yourname/.config/r2modmanPlus-local/CrabGame/profiles/ProfileName</ProfileDir>
```

## Using More of the Game
The `GameReference`s in your `.csproj` are the parts of the game and Unity your mod can use. It starts with the common ones, so add or remove any you like. The names are those of the `.dll`s in your profile's `BepInEx/unhollowed` folder:
```xml
<GameReference Include="UnityEngine.AssetBundleModule" />
```

## Using Other Mods
Add `--devkit` when making your mod to have it set up with [CrabDevKit](https://thunderstore.io/c/crab-game/p/lammas123/CrabDevKit/) already. You'll still need to install CrabDevKit in your profile.

To use another mod in yours, or to add CrabDevKit later:
1. Install it in your profile with r2modman.
2. Add it to your `.csproj`, with the name of its `.dll`:
   ```xml
   <ModReference Include="lammas123.CrabDevKit" />
   ```
3. Add it above your plugin's class in `Plugin.cs`, so BepInEx loads it first:
   ```cs
   [BepInDependency("lammas123.CrabDevKit")]
   ```
4. Add it to `dependencies` in `Thunderstore/manifest.json`, so it's installed along with your mod:
   ```json
   "lammas123-CrabDevKit-1.4.0"
   ```

If your mod also works without it, add `Optional="true"` to the `ModReference`, use `BepInDependency.DependencyFlags.SoftDependency`, and leave it out of the manifest.

## Shipping Other Files
Put any other files your mod needs in `Thunderstore/BepInEx/plugins`, in folders if you like. Installing and packaging both put them next to your mod's `.dll`.

Installing overwrites the files your mod ships, and removes ones it installed before but doesn't ship anymore. Any other files in your mod's folder are left alone. It keeps track of them in `obj/InstalledFiles.txt`.

If your mod is made of several projects, add the others to the main one's `.csproj` to install and package them along with it. They need the same `Version`:
```xml
<ItemGroup>
	<PackagedProject Include="../MyPatcher/MyPatcher.csproj" />
</ItemGroup>
```

In the other project's `.csproj`, set `PackageName` to the main mod's name on Thunderstore, so they're installed as one mod:
```xml
<PackageName>MyTeam-MyMod</PackageName>
```

## Making a Patcher
A patcher runs before the game starts, and can change the game's and Unity's assemblies before anything uses them. Most mods don't need one, as plugins can change nearly everything while the game runs.

This is what makes a project a patcher in its `.csproj`:
```xml
<ModType>Patcher</ModType>
```

`Patcher.cs` is where it starts. Add a method for each type you want to change, using [Mono.Cecil](https://www.mono-project.com/docs/tools+libraries/libraries/Mono.Cecil/):
```cs
[TargetType("UnityEngine.AssetBundleModule.dll", "UnityEngine.AssetBundle")]
public void PatchAssetBundle(TypeDefinition type)
{

}
```

## Updating Your Mods
`Build/CrabMod.targets` is the same in every mod, so newer versions of it can be copied over the one you have. To update every mod in the same folder as this template, run this in the template's folder:
```
powershell -ExecutionPolicy Bypass -File Update-Mods.ps1
```
If you keep your mods somewhere else, add `-ModProjectsDir "C:\path\to\your\mods"` to the end. On Linux, use `pwsh` instead of `powershell -ExecutionPolicy Bypass`, which needs [PowerShell](https://learn.microsoft.com/powershell/scripting/install/installing-powershell-on-linux), or copy the file yourself.

## Releasing
1. Change `Version` in your `.csproj`. The manifest gets the same version when packaging.
2. Write what's new at the top of `CHANGELOG.md`.
3. Package it, check the Error List for anything you've missed, and upload the `.zip` to Thunderstore.

To let others test it first, share the same `.zip`, such as in a GitHub pre-release. They can import it with r2modman's Import local mod setting, and it replaces the version they have.

`README.md` is your mod's page on Thunderstore, and `Thunderstore` has the manifest and a placeholder `icon.png` for you to replace.