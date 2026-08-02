# VillageManager

VillageManager is an experimental [ExileCore](https://github.com/exCore2/ExileCore) plugin for Path of Exile's Kingsmarch systems. It provides resource and worker information, worker replacement recommendations, and a shipping advisor for the 3.29 Kingsmarch shipping mechanics.

VillageManager is a fork and continued development of [exApiTools/VillageHelper](https://github.com/exApiTools/VillageHelper). The original plugin and its commit history remain the foundation of this project.

> [!WARNING]
> This plugin is in an active development stage. Calculations, UI detection and automatic form filling may change or break after game or ExileCore updates. Always review cargo values before pressing **Done**. The plugin never dispatches a ship automatically.

## Current features

- Kingsmarch resource overview and status overlay.
- Worker, wage and settlement information.
- Simplified worker cost-efficiency recommendations.
- Favoured resource quota status for all shipping destinations.
- Shipping strategy guides for bulk rewards, Runegrafts, Tattoos and Divine-focused shipments.
- Assisted filling of the **Prepare Shipment** form.
- Theurgic Dust recommendations based on the shipment value.
- Missing-resource calculations for the selected strategy.

## Worker replacement advisor

The worker advisor is intentionally action-oriented. It only displays replacements that improve cost efficiency without lowering the relevant job rank.

- **Red frame:** remove or replace this assigned worker.
- **Blue frame:** this candidate can improve cost efficiency for at least one assigned worker.
- **Connection:** marks the best unique one-to-one replacement.
- **Connection label:** shows `current worker -> replacement`, the job, and estimated gold saved per hour.

An on-screen legend explains the colours and connection. Multiple useful candidates may have a blue frame, but the advisor selects unique best pairings for its replacement lines. Market percentage labels and `++ Job` markers are no longer drawn permanently beside worker cards. Detailed wage, rank and efficiency statistics remain available by hovering a worker.

Savings are estimated by comparing gold cost per unit of work and scaling the difference to the current worker's output. They are guidance rather than a guarantee of exact settlement expenses.

## Shipping advisor

The advisor appears while the Harbour interface is open. It reads available settlement resources and presents cargo plans for the selected strategy.

### Favoured quotas

- Shows every destination in one window.
- Displays quota progress, available cargo and the amount still missing.
- Supports partial shipments; quota progress is cumulative.
- Treats one refined bar as five units of the corresponding ore for quota progress.
- Prefers refined bars for ore quotas, then uses raw ore for any remaining amount.
- Adds Theurgic Dust once, using approximately 105% of the measured dust-free shipment value.
- Never reduces Dust after entering it.
- Never presses **Done** and never sends the ship.

The current ExileCore data wrapper exposes only five destination quota groups even though six destinations exist. Moti Aro therefore uses experimental UI-based detection and may require hovering its Harbour pylon before its quota becomes available.

### Bulk and reward strategies

The available strategies are:

| Strategy | Destination | Intended reward focus |
| --- | --- | --- |
| Compare all 4M + 4M routes | Multiple ports | Compare the configured bulk shipment target across routes |
| DEX Runegrafts | Riben Fell | DEX Runegraft pool; Bismuth targets Vaal/quality skill gems and Verisium targets Scarabs |
| INT Runegrafts | Pondium | INT Runegraft pool; Bismuth targets flasks and Verisium targets catalysts, oils, fossils, contracts and blueprints |
| STR Runegrafts | Kalguur | STR Runegraft pool; Bismuth targets ward armour and Verisium targets splinters |
| STR Tattoos | Ngakanu | STR tattoo pool; Bismuth targets quality support gems and Verisium targets stacked decks |
| DEX Tattoos | Te Onui | DEX tattoo pool; Bismuth targets jewels and Verisium targets unique items |
| INT Tattoos | Moti Aro | INT tattoo pool; Bismuth and Verisium target currency |
| Divines - Verisium to Kalguur | Kalguur | Divine-focused Verisium Bar shipment |

The default bulk target is configurable and currently set to 4,000,000 bar value. Bulk strategies recommend matching the selected bar value with Theurgic Dust.

The strategy data is based on the community reference [PoE 3.29 Kingsmarch Shipping Cheat Sheet](https://www.aoeah.com/news/4707--poe-329-kingsmarch-shipping-cheat-sheet-atlas-scarabs--plan-strat). Community mechanics and reward interpretations can change; use the recommendations as guidance.

## Assisted shipment filling

When **Prepare Shipment** is visible, the advisor displays a fill button for every destination.

Before using a fill button:

1. Make sure the shipment form is completely empty.
2. Select the destination you intend to use.
3. Click the corresponding fill button.
4. Review every entered resource and the resulting shipment value.
5. Press **Done** yourself only if the values are correct.

The fill operation uses the game's text input fields and clipboard paste. Moving the mouse or interacting with the form while it is running can produce incorrect input.

## Installation

1. Install and configure ExileCore.
2. Place this repository in:

   ```text
   ExileCore/Plugins/Source/VillageManager
   ```

3. Start or reload ExileCore.
4. Enable **VillageManager** in the plugin menu.

The project currently targets `net10.0-windows` and references `ExileCore.dll` and `GameOffsets.dll` through the `exapiPackage` MSBuild property.

Example development build:

```powershell
dotnet build -p:exapiPackage="D:\Path\To\ExileCore"
```

## Configuration

Important settings include:

- enabling the main VillageManager window;
- resource, action and worker panels;
- worker upgrade recommendations;
- Harbour advisor visibility;
- target shipment value;
- selected shipping strategy;
- expected sailors, miners and smelters;
- overlay position, update period and colours.

## Known limitations

- This is a development build and has not been validated against every Harbour and worker UI state.
- UI element layouts can change with Path of Exile or ExileCore updates.
- Moti Aro quota detection is experimental because its request data is absent from the current ExileCore wrapper.
- Worker savings are estimates based on speed and hourly wage.
- Shipping reward outcomes remain probabilistic.
- Automatic cargo entry depends on the current row order of the shipment interface.
- Localization other than the English game client has not been tested.

## Safety and scope

VillageManager is an informational and input-assistance plugin. It does not press **Done**, dispatch ships, reroll quotas or make irreversible settlement decisions. Users remain responsible for reviewing all recommendations and entered values.

This is an unofficial community project. It is not affiliated with or endorsed by Grinding Gear Games or the ExileCore project.

## Development status

The project is under active development. The current priority is to validate calculations, stabilize UI detection, simplify recommendations and improve compatibility with future ExileCore builds. Bug reports should include:

- the affected screen;
- the selected strategy or job;
- a screenshot;
- expected and actual values;
- the ExileCore and Path of Exile versions.

## Upstream and licensing

This repository is derived from [exApiTools/VillageHelper](https://github.com/exApiTools/VillageHelper) and preserves its upstream history. The upstream repository does not currently declare an open-source license. No additional license is asserted here over the upstream code; contributors and users should take that into account before redistribution.
