# TODOs

- **Make the private-field refs in patch classes degrade**: `Verb_MeleeAttackDamage_Parry_Patch`
  (`Verb.surpriseAttack`) and `StatPart_GearStatOffset_WeaponRelevantGear_Patch` (`apparelStat`,
  `includeWeapon`) resolve private vanilla fields through `AccessTools.FieldRefAccess` in static
  initialisers. That throws on a renamed field, and the initialiser runs when the patch first
  executes in play, so the guarded patch pass never sees it: the failure would be a
  `TypeInitializationException` out of the patched vanilla method on every call (every vanilla
  melee hit, for the parry patch). Inferred from the Harmony decompile, not reproduced. Resolve
  them at apply time and skip the patch with a logged error on a miss.

## Later

- **Update/Add workshop images** with new VFEP uniques/katanas/CE/Eltex traits/settings page
- Test earlier revisions of VFEP unique masks since 1.7 rolled DXT5->BC7
- Rewrite ComplexCutoutMix to GLSL source under 1.7
- CE, non-English games: ship DefInjected for the tools CE relabels (spear head and shaft-1,
  warcasket broadsword edge) once the probe can boot official CE on 1.7; today they show in
  English (`1.6/Mods/CombatExtended/Patches/WeaponTraits_CE.xml` header, "Tool labels under CE")

- Explore mace and axe trait roster depth

- Consider more Mod integration
  - Alpha Armory? Installed locally
  - Investigate possible VWE integration. Installed locally via steam (1814383360). Can we reuse any of their thematically generic traits without reimplementing their functional code? akimbo etc would be nice.
