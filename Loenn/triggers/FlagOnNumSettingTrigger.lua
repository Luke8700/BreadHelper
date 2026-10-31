local settingDropdown = {
  ["Music"] = "Music",
  ["Sounds"] = "Sounds",
  ["GameSpeed"] = "GameSpeed",
  ["AirDashes"] = "AirDashes",
}

local FlagOnNumSettingTrigger = {}

FlagOnNumSettingTrigger.name = "BreadHelper/FlagOnNumSettingTrigger"
FlagOnNumSettingTrigger.placements = {
	name = "FlagOnNumSettingTrigger",
	data = {
		flagName = "settingMatch",
		setting = "Music",
		num = 0
	}
}

function FlagOnNumSettingTrigger.fieldInformation()
  return {
    setting = {
      options = settingDropdown,
      editable = false
    },
    num = {
      fieldType = "integer"
    }
  }
end

return FlagOnNumSettingTrigger