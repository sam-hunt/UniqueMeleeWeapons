# TODOs

- **Update/Add workshop images** with new VFEP uniques/katanas/CE/Eltex traits/settings page
- **Guard the Harmony patch pass** before the next release: the `UniqueMeleeWeaponsMod` constructor
  (`Source/1.6/Core/UniqueMeleeWeaponsMod.cs`) applies every patch class through one
  `PatchAll(assembly)` call, so a class that throws leaves every later class unpatched. Swap the
  call for the template's class-by-class loop (`~/dev/RimworldModTemplate/Source/1.7/ModInit.cs`:
  each Harmony-attributed type through `CreateClassProcessor(type).Patch()` in its own try/catch, a
  failure logged and skipped). The loop stays in the Mod constructor, ahead of
  `ShaderDatabase_LoadShader_Fallback_Patch.Apply`, and the patch headers that say PatchAll
  discovers them are reworded with it.

## Later

- Test earlier revisions of VFEP unique masks since 1.7 rolled DXT5->BC7
- Rewrite ComplexCutoutMix to GLSL source under 1.7
- CE, non-English games: ship DefInjected for the tools CE relabels (spear head and shaft-1,
  warcasket broadsword edge) once the probe can boot official CE on 1.7; today they show in
  English (`1.6/Mods/CombatExtended/Patches/WeaponTraits_CE.xml` header, "Tool labels under CE")

- Explore mace and axe trait roster depth

- Consider more Mod integration
  - Alpha Armory? Installed locally
  - Investigate possible VWE integration. Installed locally via steam (1814383360). Can we reuse any of their thematically generic traits without reimplementing their functional code? akimbo etc would be nice.
