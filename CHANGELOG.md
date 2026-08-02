# Changelog

This project is in active development. Entries describe development milestones rather than stable releases.

## Unreleased

### Added

- Kingsmarch shipping advisor displayed while the Harbour is open.
- Favoured quota progress, partial-shipment status and missing-resource calculations.
- Destination-specific fill controls for the Prepare Shipment form.
- Refined-bar handling for ore quotas at a five-to-one quota ratio.
- Single-pass Theurgic Dust entry with a small safety buffer.
- Bulk shipment, Runegraft, Tattoo and Divine-focused strategy guides.
- Persistent quota status window covering all known destinations.
- Experimental Moti Aro quota detection from the visible Harbour interface.
- Worker replacement recommendations based on wage per unit of work.

### Changed

- Rebased the public project on the original `exApiTools/VillageHelper` history and published it as a proper GitHub fork.
- Renamed the plugin and public project from VillageHelper2 to VillageManager.
- Removed the duplicate Ship Strategy section from the main VillageManager window; shipping strategies now live exclusively in the Harbour advisor.
- Simplified worker recommendations to direct `current -> replacement` actions.
- Standardized worker recommendations around blue candidate frames and red replacement frames, with an on-screen legend.
- Clarified that blue frames mark every efficiency-improving candidate while connection lines show the selected best swaps.
- Corrected worker tooltip savings to hourly savings at equivalent output and removed a malformed market comparison line.
- Prevented frames and swap connections from being drawn for scrolled, off-screen worker cards.
- Removed persistent `++ Job` and market percentage labels from worker cards while retaining detailed statistics on hover.
- Limited recommendations to unique worker pairs that improve cost efficiency without lowering the relevant rank.
- Changed worker savings to an estimated hourly value at the current worker's output.
- Displayed all destination fill buttons in one advisor window.
- Added approximately 5% Dust headroom without probing or decreasing the entered Dust amount.
- Reduced Harbour UI scanning to avoid performance stalls.
- Removed transient quota text drawn directly beside active ships.

### Fixed

- Corrected Prepare Shipment row mapping for ores, bars, crops and Theurgic Dust.
- Corrected resource selection for destination-specific favoured quotas.
- Prevented automatic filling when the shipment form already contains cargo.
- Prevented the plugin from pressing **Done** or dispatching a ship.

### Known development issues

- Moti Aro quota data is missing from the current ExileCore request collection and relies on experimental UI detection.
- Strategy values and reward assumptions require continued validation against patch 3.29 gameplay.
- UI automation may require adjustments after game interface updates.
