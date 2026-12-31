# TraderGen (Continued)

[![RimWorld](https://img.shields.io/badge/RimWorld-1.7-informational)](https://rimworldgame.com/) [![Steam Downloads](https://img.shields.io/steam/downloads/3867314584)](https://steamcommunity.com/sharedfiles/filedetails/?id=3867314584) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT) [![Contributor Covenant](https://img.shields.io/badge/Contributor%20Covenant-2.1-4baaaa.svg)](CODE_OF_CONDUCT.md)

[TraderGen (Continued)](https://steamcommunity.com/sharedfiles/filedetails/?id=3867314584) is an unofficial fork of [TraderGen](https://steamcommunity.com/sharedfiles/filedetails/?id=3525848981) (1.6 update) and [TraderGen](https://steamcommunity.com/sharedfiles/filedetails/?id=2804121197) (original by joseasoler), updated for RimWorld 1.7.

TraderGen is a [RimWorld](https://rimworldgame.com/) mod focused on improving trader variety and mod compatibility. Every trader will feel different and unique!

## Orbital trader specializations

Orbital traders get a random specialization. In addition to their normal stock, they will have extra items fitting their specialization. Some of these specializations carry rare or useful items! Keep an eye out for them.

## Orbital ship names

Orbital ships gets an improved range of randomly generated names. Each different type has their own selection, so you will see more fitting names as well.

## Ideology support

With the [Ideology DLC](https://rimworldgame.com/ideology/), traders will expand their stock depending on the ideoligion they follow. For example, Tunnelers will sell insect meat and raw fungus, while Transhumanists will have bionics in stock. Ideologies against cannibalism will refuse to purchase human meat, while those with Tree connection will never commerce with wood. More than 50 precepts from Vanilla and multiple Ideology mods are supported!

## Mod compatibility

TraderGen features extensive mod compatibility, with a growing selection of mods having additional effects on trader stock.

## Customization

You can tweak TraderGen to your liking; every feature can be tweaked, enabled or disabled in the mod settings.

## Do you want to know more?

You can find a detailed description of specializations, ideology features, trader tweaks and mod compatibility features in the [FEATURES](FEATURES.md) file.

Development
---

The source in `Source/` targets RimWorld 1.7, which runs on .NET 10. To compile it, install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and run:

```
dotnet build Source/TraderGen.sln -c 1.7 -p:Platform=x64
```

This works on Windows and Linux. Dependencies, including the RimWorld reference assemblies, are managed using NuGet, so the checkout does not need to be inside the RimWorld/Mods folder. The compiled assembly is written to `1.7/Assemblies`.

The assemblies for older RimWorld versions are kept prebuilt in their version folders and are not rebuilt from the current source.

Contributions
---

This project encourages community involvement and contributions. Check the [CONTRIBUTING](CONTRIBUTING.md) file for details. Existing contributors can be checked in the [contributors list](https://github.com/joseasoler/tradergen/graphs/contributors).

License
---

This project is licensed under the MIT license. Check the [LICENSE](LICENSE) file for details.

Acknowledgements
---

Read the [ACKNOWLEDGEMENTS](ACKNOWLEDGEMENTS.md) file for details.
