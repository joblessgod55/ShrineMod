using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace MalevolenShrine.Content.Items
{
    public class MalevolenShrine : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 120;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 15;
            Item.width = 32;
            Item.height = 32;
            Item.useTime = 6; // Very fast attack speed for relentless slashes
            Item.useAnimation = 18;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.value = Item.sellPrice(gold: 10);
            Item.rare = ItemRarityID.Red;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.DomainSlash>();
            Item.shootSpeed = 16f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Spawns 3 slashes at random angles within a 250-pixel radius around the cursor
            for (int i = 0; i < 3; i++)
            {
                Vector2 spawnOffset = Main.rand.NextVector2Circular(250f, 250f);
                Vector2 spawnPos = Main.MouseWorld + spawnOffset;
                Vector2 slashVel = Main.rand.NextVector2Unit() * 14f;

                Projectile.NewProjectile(source, spawnPos, slashVel, type, damage, knockback, player.whoAmI);
            }
            return false;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.DirtBlock, 1) // Easy test recipe
                .Register();
        }
    }
}
