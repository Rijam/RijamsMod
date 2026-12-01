using Mono.Cecil.Cil;
using MonoMod.Cil;
using RijamsMod.Items.Armor.RedSkyware;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace RijamsMod.Items.Accessories
{
	// This file shows a very simple example of a GlobalItem class. GlobalItem hooks are called on all items in the game and are suitable for sweeping changes like 
	// adding additional data to all items in the game. Here we simply adjust the damage of the Copper Shortsword item, as it is simple to understand. 
	// See other GlobalItem classes in ExampleMod to see other ways that GlobalItem can be used.
	public class GlobalAccessoryItems : GlobalItem
	{
		public override void PickAmmo(Item weapon, Item ammo, Player player, ref int type, ref float speed, ref StatModifier weaponDamage, ref StatModifier ammoDamage, ref float knockback)
		{
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_RocketBooster && (ammo.type == AmmoID.Rocket || weapon.useAmmo == AmmoID.Rocket || 
					ammo.type == ItemID.ExplosiveJackOLantern || weapon.useAmmo == ItemID.ExplosiveJackOLantern || ammo.type == ItemID.Nail ||
					weapon.useAmmo == ItemID.Nail || ammo.type == ItemID.StyngerBolt || weapon.useAmmo == ItemID.StyngerBolt) && !player.GetModPlayer<RijamsModPlayer>().Accessory_GamutApparatus)
			{
				ammoDamage += 0.1f;
				knockback *= 1.1f;
				speed *= 1.5f;
			}
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_GamutApparatus)
			{
				knockback *= 1.2f;
				if (ammo.type == AmmoID.Rocket || weapon.useAmmo == AmmoID.Rocket ||
					ammo.type == ItemID.ExplosiveJackOLantern || weapon.useAmmo == ItemID.ExplosiveJackOLantern || ammo.type == ItemID.Nail ||
					weapon.useAmmo == ItemID.Nail || ammo.type == ItemID.StyngerBolt || weapon.useAmmo == ItemID.StyngerBolt)
				{
					speed *= 1.5f;
				}
				else
				{
					speed *= 1.2f;
				}
				if (type == ProjectileID.WoodenArrowFriendly)
				{
					type = ProjectileID.FireArrow;
					ammoDamage.Flat += 2;
				}
			}
			if (player.armor[0].type == ModContent.ItemType<RedSkywareHelmet>()) // If the Red Skyware Helmet is equipped in the helmet slot
			{
				speed *= 1.1f;
				knockback *= 1.1f;
			}
		}
		public override void ModifyItemScale(Item item, Player player, ref float scale)
		{
			if (player.armor[0].type == ModContent.ItemType<RedSkywareMask>() && (player.HeldItem.DamageType.CountsAsClass(DamageClass.Melee) || Main.mouseItem.DamageType.CountsAsClass(DamageClass.Melee)))
			{
				scale *= 1.1f;
			}
		}
	}

	public class SummonersGloveUpdate : GlobalItem
	{
		public override bool? CanAutoReuseItem(Item item, Player player)
		{
			/* Old behavior
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_ControlGlove)
			{
				if ((item.sentry || ProjectileID.Sets.MinionShot[item.shoot] || ProjectileID.Sets.MinionSacrificable[item.shoot]) && item.CountsAsClass(DamageClass.Summon))
				{
					return true;
				}
			}
			*/
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_SummonersGlove)
			{
				if (item.CountsAsClass(DamageClass.Summon))
				{
					return true;
				}
			}
			return base.CanAutoReuseItem(item, player);
		}
	}
	public class GuideToProperFlightTechniquesUpdate : GlobalItem
	{
		public override void HorizontalWingSpeeds(Item item, Player player, ref float speed, ref float acceleration)
		{
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_GuideToProperFlightTechniques)
			{
				if (player.wingTimeMax > 0)
				{
					speed += 1f;
					acceleration *= 2f;
				}
			}
		}
		public override void VerticalWingSpeeds(Item item, Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
		{
			if (player.GetModPlayer<RijamsModPlayer>().Accessory_GuideToProperFlightTechniques)
			{
				if (player.wingTimeMax > 0)
				{
					maxCanAscendMultiplier *= 1.1f;
					maxAscentMultiplier *= 1.1f;
				}
			}
		}
	}

	public class YoyoBackpackILEdit : GlobalItem
	{
		public override void Load()
		{
			Terraria.IL_Player.Counterweight += Player_Counterweight_YoyoBackpackEdit;
		}

		private static void Player_Counterweight_YoyoBackpackEdit(ILContext il)
		{
			ILCursor c = new(il);

			// Try to find where 2 is placed onto the stack
			if (!c.TryGotoNext(MoveType.After, i => i.MatchLdcI4(2)))
			{
				ModContent.GetInstance<RijamsMod>().Logger.Debug("Patch 1 of Player_Counterweight_YoyoBackpackEdit unable to be applied! ");
				return; // Patch unable to be applied
			}

			// Push the Player instance onto the stack
			c.Emit(OpCodes.Ldarg_0);
			// Call a delegate using the int and Player from the stack.
			c.EmitDelegate<Func<int, Player, int>>((returnValue, player) =>
			{
				// Regular c# code
				// Original code:

				// num is the Main.projectile index
				// num2 is the number of aiStyle 99 projectiles the player has (both yoyos and counterweights).
				// num3 is the number of counterweights the player has.

				// if (yoyoGlove && num2 < 2) {		<---- Editing this 2
				//	if (num >= 0)
				//	{
				//		Vector2 vector = hitPos - base.Center;
				//		vector.Normalize();
				//		vector *= 16f;
				//		Projectile.NewProjectile(Projectile.InheritSource(Main.projectile[num]), base.Center.X, base.Center.Y, vector.X, vector.Y, Main.projectile[num].type, Main.projectile[num].damage, Main.projectile[num].knockBack, whoAmI, 1f);
				//	}
				// With num2 being the number of counterweights that are alive.

				// Change the 2 to a 3 if the player has the Yoyo Backpack.
				// This will give the player an extra yoyo and extra counterweight.
				return returnValue + player.GetModPlayer<RijamsModPlayer>().Stat_BonusYoyosAndCounterweights;
			});

			if (!c.TryGotoNext(MoveType.After, i => i.MatchLdloc1()))
			{
				ModContent.GetInstance<RijamsMod>().Logger.Debug("Patch 2 of Player_Counterweight_YoyoBackpackEdit unable to be applied! ");
				return; // Patch unable to be applied
			}

			c.Emit(OpCodes.Ldarg_0);

			c.EmitDelegate<Func<int, Player, int>>((returnValue, player) =>
			{
				// Regular c# code
				// Original code:

				// else if (num3 < num2)		<---- Editing this num2
				// {
				//	Vector2 vector2 = hitPos - base.Center;
				//	vector2.Normalize();
				//	vector2 *= 16f;
				//	float knockBack = (kb + 6f) / 2f;
				//	IEntitySource spawnSource = Projectile.InheritSource(Main.projectile[num]);
				//	if (num3 > 0)
				// 		Projectile.NewProjectile(spawnSource, base.Center.X, base.Center.Y, vector2.X, vector2.Y, counterWeight, (int)((double)dmg * 0.8), knockBack, whoAmI, 1f);
				//	else
				// 		Projectile.NewProjectile(spawnSource, base.Center.X, base.Center.Y, vector2.X, vector2.Y, counterWeight, (int)((double)dmg * 0.8), knockBack, whoAmI);
				// }

				// This will give the player an extra counterweight (no extra yoyo, though).
				return returnValue + player.GetModPlayer<RijamsModPlayer>().Stat_BonusCounterweights;
			});
		}
	}

	public class SummonTagDamageDetour : GlobalItem
	{
		public override void Load()
		{
			Terraria.GameContent.Items.IL_WhipTagEffect.ModifyTaggedHit += IL_WhipTagEffect_ModifyTaggedHit;
		}

		private void IL_WhipTagEffect_ModifyTaggedHit(ILContext il)
		{
			// Original code
			// modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[optionalProjectile.type];

			// if (Main.rand.Next(100) < CritChance)
			//	modifiers.SetCrit();

			ILCursor c = new(il);

			// Try to find where TagDamage is placed onto the stack
			if (!c.TryGotoNext(MoveType.After, i => i.MatchLdfld<Terraria.GameContent.Items.WhipTagEffect>(nameof(Terraria.GameContent.Items.WhipTagEffect.TagDamage))))
			{
				ModContent.GetInstance<RijamsMod>().Logger.Debug("Patch 1 of IL_WhipTagEffect_ModifyTaggedHit unable to be applied! ");
				return; // Patch unable to be applied
			}

			c.Emit(OpCodes.Ldarg_1); // owner parameter
			c.EmitDelegate<Func<int, Player, int>>((tagDamage, owner) =>
			{
				return tagDamage + owner.GetModPlayer<RijamsModPlayer>().Stat_BonusWhipTagDamage;
			});

			// Try to find where CritChance is placed onto the stack
			if (!c.TryGotoNext(MoveType.After, i => i.MatchLdfld<Terraria.GameContent.Items.WhipTagEffect>(nameof(Terraria.GameContent.Items.WhipTagEffect.CritChance))))
			{
				ModContent.GetInstance<RijamsMod>().Logger.Debug("Patch 2 of IL_WhipTagEffect_ModifyTaggedHit unable to be applied! ");
				return; // Patch unable to be applied
			}

			c.Emit(OpCodes.Ldarg_1); // owner parameter
			c.EmitDelegate<Func<int, Player, int>>((critChance, owner) =>
			{
				return critChance + owner.GetModPlayer<RijamsModPlayer>().Stat_BonusWhipTagCritChance;
			});
		}
	}
}
