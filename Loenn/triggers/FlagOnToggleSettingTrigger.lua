local settingDropdown = {
  ["Rumble"] = "Rumble",
  ["GrabMode"] = "GrabMode",
  ["CrouchDashMode"] = "CrouchDashMode",
  ["Fullscreen"] = "Fullscreen",
  ["VSync"] = "VSync",
  ["ScreenShake"] = "ScreenShake",
  ["Timer"] = "Timer",
  ["MirrorMode"] = "MirrorMode",
  ["Dashing360"] = "Dashing360",
  ["InvisibleMotion"] = "InvisibleMotion",
  ["NoGrabbing"] = "NoGrabbing",
  ["LowFriction"] = "LowFriction",
  ["SuperDashing"] = "SuperDashing",
  ["Hiccups"] = "Hiccups",
  ["OtherSelf"] = "OtherSelf",
  ["InfiniteStamina"] = "InfiniteStamina",
  ["DashAssist"] = "DashAssist",
  ["Invincibility"] = "Invincibility",
}

local optionDropdown = {
  ["On"] = "On",
  ["Off"] = "Off",
  ["Half"] = "Half",
  ["Hold"] = "Hold",
  ["Invert"] = "Invert",
  ["Toggle"] = "Toggle",
  ["Press"] = "Press",
  ["Chapter"] = "Chapter",
  ["File"] = "File",
}

local FlagOnToggleSettingTrigger = {}

FlagOnToggleSettingTrigger.name = "BreadHelper/FlagOnToggleSettingTrigger"
FlagOnToggleSettingTrigger.placements = {
	name = "FlagOnToggleSettingTrigger",
	data = {
		flagName = "settingMatch",
		setting = "Fullscreen",
		option = "On"
	}
}

function FlagOnToggleSettingTrigger.fieldInformation()
  return {
    setting = {
      options = settingDropdown,
      editable = false
    },
	option = {
      options = optionDropdown,
      editable = false
    }
  }
end

return FlagOnToggleSettingTrigger