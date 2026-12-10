# Taraz: plant monitoring software for flour mills (2015-2018)

Taraz was a Windows desktop platform I wrote for flour mills in Iran. One core program
talked to the PLCs on the packing lines and silos. Three applications ran on that core:

| Application | Folder | What it did |
| --- | --- | --- |
| Package Counter (`pCounter`) | `src/Package Counter` | Counted flour bags per packing line and shift; stock, lading, sales and lost-bag reports; charts |
| Flour silo level meter (`fsLevelMeter`) | `src/FlourSilo LevelMeter` | Front end for [Mizan](https://github.com/behmon1984/mizan-flour-silo-level-meter), an electromechanical level sensor for dusty flour silos |
| Grain silo level meter (`gsLevelMeter`) | `src/GrainSilo LevelMeter` | Early shell for wheat silos (see the [laser scanner](https://github.com/behmon1984/grain-silo-laser-scanner)) |

This is an archive, published as it was. It does not build as is (see
[Dependencies](#dependencies)).

## Why plugins

Taraz exists because of my previous project, Asiaban: wheat-purchase software for a flour
mill. It grew into purchasing, sales and the weighbridge, and then we sold it to other mills. New customers wanted their
own features and report changes, which often had to be enabled for the earlier customers
too, and some used different formulas for the same calculation. After five customers,
fixing bugs and supporting everyone became exhausting, and with one developer, further
development stopped.

I did not want to repeat that, so Taraz was built the other way round:

1. **A fixed core.** Database access, PLC settings, users and privileges, shared forms
   (`src/B.Modules`, `src/Global Forms`).
2. **Plugins for anything one factory wants.** A plugin is a DLL copied into the
   application's `AddOns` folder and loaded at start-up. It implements the `IAddon`
   contract (`src/B.Modules/iPlugIn/iAddOn/IAddon.vb`): it gets the main ribbon form and
   the connection string, adds its own ribbon buttons and opens its own forms.
3. **Per-factory projects.** `src/FactorySpecified Forms/FactoryA-FF` holds everything one
   mill needed: its own production-line schematic (`frmSchematic`, the line drawing in
   `Resources/`), its own daily report, PLC address settings and backup restore. The
   second factory's project (FactoryB) is not in the archive.
4. **Overridable base forms.** When both factories asked for different fields on the same
   shared report, the core forms became overridable. `clsMainFormOverride` in `pCounter`
   and `fsLevelMeter` inherits the main form and applies role-based visibility to the
   ribbon. A plugin can replace a base screen instead of only adding a new one.

Plugin discovery (scanning the folder, loading assemblies, the `PlugIn` attribute) used
Halil İbrahim Kalkan's open-source **Hik.Sps** library, not my own loader. The contracts,
the override pattern and the factory plugins are mine.

Factory names are replaced by FactoryA / FactoryB.

## Layout

```
src/
  B.Modules/            core modules: Authentication (users, roles, privileges),
                        XMLDatabaseManager (PLC settings, error texts), iPlugIn (IAddon,
                        IApplication), ErrorEffects, UserControls/TLabel
  Global Forms/         shared forms: silos, silo types, products, shifts, DB sync,
                        level indicator controls, formula evaluation
  Package Counter/      pCounter application
  FlourSilo LevelMeter/ fsLevelMeter application
  GrainSilo LevelMeter/ gsLevelMeter application
  FactorySpecified Forms/FactoryA-FF/  per-factory plugin project
  Taraz Demo/           test bench for the PLC link and the level meter motor
  Database Queries/     MySQL schema (TarazDB.sql, no data) and report views
  *.sln                 Visual Studio 2013 solutions
```

## Dependencies

Not included, because they are commercial or third-party:

- **DevExpress WinForms v15.1** (commercial): ribbon, grids, charts, editors.
- **Stimulsoft Reports** (commercial): the `.mrt` report templates.
- **AdvancedHMI** (GPL, by Manufacturing Automation, LLC): PLC drivers (Modbus TCP) and
  HMI controls. Get it from the upstream project.
- **Hik.Sps** (Halil İbrahim Kalkan): plugin loading.
- **Eval3** (Pascal Ganaye): expression evaluator for silo formulas.
- **SharpAESCrypt**: encrypted database backups.
- **MySQL Connector/NET**: database access (MySQL 5.6).

Also removed before publishing: compiled binaries, the SVN working copy, a production
database dump, stock icons and images embedded in the `.resx` files, and the database
password (now `CHANGE_ME` in the config files).

## Context

Written in VB.NET (.NET Framework, Visual Studio 2013) between 2015 and 2018. The
bag-counting work started at Samaneh Gostar Farabin Co. (registered 2015), where my partner
and I were designing a custom counter board around an ATmega128. When that company moved
to office services I handed it over. In 2016 I founded Samaneh Pardaz Faragir (SPF; formally
registered in February 2018 as Rayan Andish Pishgam Pouyesh) and built the counter with
Delta PLCs on the lines. Taraz is the software of that work. Neither company is active in
this field today.

## License

My code is MIT licensed (see `LICENSE`). The third-party libraries above keep their own
licenses.
