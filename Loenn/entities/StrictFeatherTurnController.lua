local StrictFeatherTurnController = {}

StrictFeatherTurnController.name = "BreadHelper/StrictFeatherTurnController"
StrictFeatherTurnController.depth = -1000000
StrictFeatherTurnController.texture = "loenn/BreadHelper/StrictFeatherTurnController"
StrictFeatherTurnController.placements = {
	name = "StrictFeatherTurnController",
	data = {
		absoluteSteering = false,
		straightReboundLeniency = false,
		affectSteering = true,
		straightCardinals = true,
		straightReboundTime = 0.1,
		forwardAngle = 15,
		absoluteRefAngle = 90,
		reboundMultiplier = 0.5,
		steeringFlag = "",
		reboundFlag = ""
	}
}

return StrictFeatherTurnController