local fakeTilesHelper = require("helpers.fake_tiles")

local CloudBlock = {}

CloudBlock.name = "BreadHelper/CloudBlock"
CloudBlock.depth = 0
CloudBlock.placements = {
    {
        name = "CloudBlock",
        data = {
            tiletype = fakeTilesHelper.getPlacementMaterial(),
            width = 8,
            height = 8,
            dashMode = false,
            --fragile = false,
            returning = true,
            collideTiles = false,
            angle = 90,
            nonreturnSpeed = 180,
            initialSpeed = 180
        }
    }
}

function CloudBlock.fieldInformation()
  return {
    tiletype = {
      options = fakeTilesHelper.getTilesOptions(),
      editable = false
    }
  }
end

CloudBlock.sprite = fakeTilesHelper.getEntitySpriteFunction("tiletype", false)

return CloudBlock