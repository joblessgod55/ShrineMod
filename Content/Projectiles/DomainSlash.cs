using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace MalevolenShrine.Content.Projectiles
{
    public class DomainSlash : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.penetrate = -1; // Hits multiple targets
            Projectile.timeLeft = 15; // Short lifespan for rapid slash flashes
            Projectile.tileCollide = false; // Open-barrier domain ignores walls
            Projectile.ignoreWater = true;
        }

        public override void AI()
        {
            // Points the slash in the direction it moves
            Projectile.rotation = Projectile.velocity.ToRotation();

            // Spawns dark red/black cursed energy dust
            int dust = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.CrimsonTorch, 0f, 0f, 100, default, 1.5f);
            Main.dust[dust].noGravity = true;
        }
    }
}
