using Celeste.Mod.Entities;
using Microsoft.Xna.Framework;
using Monocle;
using System;

namespace Celeste.Mod.BreadHelper.Entities;

[CustomEntity("BreadHelper/CloudBlock")]

public class CloudBlock : Solid
{
    //initialized then unchanged
    
    private bool dashBased;

    private bool returns;

    private bool fragile = false;

    private bool collideTiles;

    private char tileType;

    private float width;

    private float height;

    private float nonreturnSpeed;

    private float initialSpeed;

    private ParticleType particleType;

    //changed up

    private float startX;

    private float startY;

    private float cos;

    private float sin;

    private float angle;

    private float speedY;

    private float speedX;

    private float respawnTimer;

    private bool returning;

    private bool canRumble;

    private bool waiting = true;

    private bool dashedInto = false;

    public CloudBlock(EntityData data, Vector2 offset) : base(offset + data.Position, data.Width, data.Height, false)
    {
        dashBased = data.Bool("dashMode");
        returns = data.Bool("returning");
        collideTiles = data.Bool("collideTiles");
        //fragile = data.Bool("fragile");
        //I'll do a fragile mode later tm
        //this code assumes default cloud behaviour is 270, (angle of initial movement)
        angle = 180 + data.Float("angle");
        nonreturnSpeed = data.Float("nonreturnSpeed");
        initialSpeed = data.Float("initialSpeed");
        width = data.Width;
        height = data.Height;
        cos = (float)Math.Cos(angle * (Math.PI / 180));
        sin = (float)Math.Sin(angle * (Math.PI / 180));
        startX = X;
        startY = Y;
        particleType = new ParticleType
        {
            Source = GFX.Game["particles/cloud"],
            Color = Calc.HexToColor((fragile) ? "5e22ae" : "2c5fcc"),
            FadeMode = ParticleType.FadeModes.None,
            LifeMin = 0.25f,
            LifeMax = 0.3f,
            Size = 0.7f,
            SizeRange = 0.25f,
            ScaleOut = true,
            Direction = 4.712389f,
            DirectionRange = 0.17453292f,
            SpeedMin = 10f,
            SpeedMax = 20f,
            SpeedMultiplier = 0.01f,
            Acceleration = new Vector2(0f, 90f)
        };
        tileType = data.Char("tiletype");
        SurfaceSoundIndex = SurfaceIndex.TileToIndex[tileType];
        TileGrid tileGrid = GFX.FGAutotiler.GenerateBox(tileType, (int)width / 8, (int)height / 8).TileGrid;
        Add(new LightOcclude());
        Add(tileGrid);
        Add(new TileInterceptor(tileGrid, highPriority: true));
        if (dashBased)
        {
            OnDashCollide = OnDashed;
        }
    }

    public override void Update()
    {
        base.Update();
        //respawns pink clouds
        if (respawnTimer > 0f)
        {
            respawnTimer -= Engine.DeltaTime;
            if (respawnTimer <= 0f)
            {
                waiting = true;
                Y = startY;
                X = startX;
                speedX = 0f;
                speedY = 0f;
                Collidable = true;
                Visible = true;
                Audio.Play("event:/game/04_cliffside/cloud_pink_reappear", Position);
            }
            return;
        }
        //sets waiting to false (starts the cloud movement)
        if (waiting)
        {
            Player playerRider = GetPlayerRider();
            if ((playerRider != null && playerRider.Speed.Y >= 0f && !dashBased) || (dashBased && dashedInto))
            {
                canRumble = true;
                speedX = initialSpeed * cos;
                speedY = initialSpeed * -sin;
                waiting = false;
                if (fragile)
                {
                    Audio.Play("event:/game/04_cliffside/cloud_pink_boost", Position);
                }
                else
                {
                    Audio.Play("event:/game/04_cliffside/cloud_blue_boost", Position);
                }
            }
            return;
        }
        //when returning, move back to start until 
        if (returning)
        {
            speedY = Calc.Approach(speedY, 180f * -sin, Math.Abs(600f * Engine.DeltaTime * sin));
            speedX = Calc.Approach(speedX, 180f * cos, Math.Abs(600f * Engine.DeltaTime * cos));
            //Ok soooo I know collide tiles isn't entirely thorough because of this not working but it's like so specific where this would be relevant and it looks so ass to impliment while also accounting for the liftspeed bs
            MoveTowardsY(startY, -Math.Sign(sin) * speedY * Engine.DeltaTime);
            //copying MoveTowardsX to fix liftspeed jank
            if (speedX * Math.Sign(cos) > 0)
            {
                float x2 = Calc.Approach(ExactPosition.X, startX, Math.Sign(cos) * speedX * Engine.DeltaTime);
                MoveToX(x2, 0);
            }
            else
            {
                MoveTowardsX(startX, Math.Sign(cos) * speedX * Engine.DeltaTime);
            }
            if (ExactPosition.Y == startY && Math.Abs(sin) > 1e-14)
            {
                returning = false;
                waiting = true;
                dashedInto = false;
                speedX = 0f;
                speedY = 0f;
            }
            else if (ExactPosition.X == startX && Math.Abs(cos) > 1e-14)
            {
                returning = false;
                waiting = true;
                dashedInto = false;
                speedX = 0f;
                speedY = 0f;
            }
            return;
        }
        // destroys pink clouds once the player leaves
        if (fragile && Collidable && !HasPlayerRider())
        {
            Collidable = false;
        }
        //Rumble
        if (speedY * Math.Sign(sin) > 0f && canRumble && Math.Abs(sin) > 1e-14)
        {
            canRumble = false;
            if (HasPlayerRider())
            {
                Input.Rumble(RumbleStrength.Medium, RumbleLength.Medium);
            }
        }
        else if (speedX * Math.Sign(cos) < 0f && canRumble)
        {
            canRumble = false;
            if (HasPlayerRider())
            {
                Input.Rumble(RumbleStrength.Medium, RumbleLength.Medium);
            }
        }
        //particles
        /*if ((speedY * Math.Sign(sin) > 0f && Scene.OnInterval(0.02f) && Math.Abs(sin) > 1e-14) || (speedX * Math.Sign(cos) < 0f && Scene.OnInterval(0.02f)))
        {
            //I'll worry about giving properly positioned particles another day :clueless:
            (Scene as Level).ParticlesBG.Emit(particleType, 1, Position + new Vector2(0f, 2f), new Vector2(width / 2f, 1f), (float) (angle * (Math.PI / 180)));
        }*/
        // check if position is *lower* than start, if so, *raise* speed
        if (Y * -Math.Sign(sin) >= startY * -Math.Sign(sin) && Math.Abs(sin) > 1e-14)
        {
            speedY -= 1200f * Engine.DeltaTime * -sin;
            speedX -= 1200f * Engine.DeltaTime * cos;
        }
        else if (X * Math.Sign(cos) >= startX * Math.Sign(cos) && Math.Abs(sin) < 1e-14)
        {
            speedX -= 1200f * Engine.DeltaTime * cos;
        }
        // if not, *lower* speed
        else if (returns)
        {
            speedY += 1200f * Engine.DeltaTime * -sin;
            speedX += 1200f * Engine.DeltaTime * cos;
            // final speed stop (starts returning)
            if ((Math.Abs(speedY) <= Math.Abs(100f * sin) && Math.Abs(sin) > 1e-14) || (Math.Abs(speedX) <= Math.Abs(100f * cos) && Math.Abs(cos) > 1e-14))
            {
                Player playerRider2 = GetPlayerRider();
                if (playerRider2 != null && playerRider2.Speed.Y >= 0f)
                {
                    playerRider2.Speed.Y = 200f * sin;
                    playerRider2.Speed.X = (Math.Abs(playerRider2.Speed.X) > Math.Abs(200f * cos)) ? playerRider2.Speed.X : -200f * cos;
                    //overrideRiding = true;
                }
                if (fragile)
                {
                    Collidable = false;
                    //sprite.Play("fade");
                    respawnTimer = 2.5f;
                }
                else
                {
                    returning = true;
                }
            }
        } else
        {
            speedY = Calc.Approach(speedY, -nonreturnSpeed * -sin, Math.Abs(600f * Engine.DeltaTime * sin));
            speedX = Calc.Approach(speedX, -nonreturnSpeed * cos, Math.Abs(600f * Engine.DeltaTime * cos));
        }
        float numY = speedY;
        float numX = speedX;
        if ((speedY * -sin < 0f) && returns)
        {
            numY = 130f * sin;
        }
        if (returning || !Collidable)
        {
            numX = 0f;
        }
        else if ((speedX * cos < 0f) && returns)
        {
            numX = -130f * cos;
        }
        if (collideTiles)
        {
            if (MoveHCollideSolids(speedX * Engine.DeltaTime, false) | MoveVCollideSolids(speedY * Engine.DeltaTime, false))
            {
                waiting = true;
                returning = false;
                dashedInto = false;
                startX = X;
                startY = Y;
                speedX = 0f;
                speedY = 0f;
            }
            LiftSpeed.X = numX;
            LiftSpeed.Y = numY;
        }
        else
        {
            MoveV(speedY * Engine.DeltaTime, numY);
            MoveH(speedX * Engine.DeltaTime, numX);
        }
        //finally, move the dang cloud
    }

    private DashCollisionResults OnDashed(Player player, Vector2 direction)
    {
        if (dashedInto)
        {
            return DashCollisionResults.NormalCollision;
        }
        dashedInto = true;
        angle = direction.Angle() * (float) (180 / Math.PI);
        cos = direction.X;
        sin = -direction.Y;
        return DashCollisionResults.Rebound;
    }
}