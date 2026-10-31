local FlagOnBerryHoldingController = {}

FlagOnBerryHoldingController.name = "BreadHelper/FlagOnBerryHoldingController"
FlagOnBerryHoldingController.depth = -1000000
FlagOnBerryHoldingController.texture = "loenn/BreadHelper/FlagHoldingBerryController"
FlagOnBerryHoldingController.placements = {
	name = "FlagOnBerryHoldingController",
	data = {
		flagName = "IsHoldingBerry",
		checkGolden = false,
		checkMoon = true
	}
}

return FlagOnBerryHoldingController