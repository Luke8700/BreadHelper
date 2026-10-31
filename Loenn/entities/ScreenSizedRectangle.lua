local drawable_rectangle = require('structs.drawable_rectangle')

local ScreenSizedRectangle = {}

ScreenSizedRectangle.name = "BreadHelper/ScreenSizedRectangle"
ScreenSizedRectangle.depth =-1000000
ScreenSizedRectangle.fillColor= {0.5, 0.8, 1.0, 0.3}
ScreenSizedRectangle.borderColor={1.0, 1.0, 1.0, 1.0}
ScreenSizedRectangle.placements = {
	name = "ScreenSizedRectangle",
}

ScreenSizedRectangle.sprite = function(room,entity)
	local fcolor1 = {0.5, 0.8, 1.0, 0.3}
	local bcolor1 = {1.0, 1.0, 1.0, 1.0}
	local fcolor2 = {0.5, 0.8, 1.0, 0.3}
	local bcolor2 = {1.0, 1.0, 1.0, 1.0}

	return 
	{drawable_rectangle.fromRectangle("bordered",entity.x,entity.y, 320, 180, fcolor1, bcolor1),
	drawable_rectangle.fromRectangle("bordered",entity.x + 156,entity.y + 86, 8, 8, fcolor2, bcolor2)}
end

return ScreenSizedRectangle