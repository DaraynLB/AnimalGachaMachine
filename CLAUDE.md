# Animal Gacha Machine

Studio rules come from `E:\RimWorldDev\CLAUDE.md` (loaded automatically). This file only adds facts about this mod.

- **Product docs:** `docs/PRD.md` (living), `docs/proposals/` (approved feature proposals), `docs/updates/` (progress reports).
- **Specs:** `specs/NNN-<feature>/`, one per feature.
- **Version:** RimWorld 1.7 only. No `LoadFolders.xml`, no 1.6 folder; the assembly goes in `Assemblies/` (net10.0, Harmony 3.0).
- **Dependencies:** Harmony (hard). No DLC required: DLC animals join the pool when the DLC is active. Modded animals are a core feature (PRD section 7). The vending machine look needs no DLC (`AncientVendingMachine` is a base game def); the machine has our own art and no metal tint (spec 001, research R12).
