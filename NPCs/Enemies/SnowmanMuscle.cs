using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace RijamsMod.NPCs.Enemies
{
	class SnowmanMuscle : ModNPC
	{
		public override void SetStaticDefaults()
		{
			NPCID.Sets.BelongsToInvasionFrostLegion[NPC.type] = true; // Make it count towards Frost Legion for music playback and invasion progress
			NPCID.Sets.InvasionSlotCount[NPC.type] = 1; // Make it count as 1 enemies defeated for the invasion progress
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = false;

			// DisplayName.SetDefault("Snowman Muscle");
			Main.npcFrameCount[NPC.type] = Main.npcFrameCount[NPCID.SnowmanGangsta];

			// Influences how the NPC looks in the Bestiary
			NPCID.Sets.NPCBestiaryDrawModifiers drawModifiers = new()
			{
				Velocity = 1f, // Draws the NPC in the bestiary as if its walking +1 tiles in the x direction
				Direction = -1
			};

			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawModifiers);
		}

		public override void SetDefaults()
		{
			NPC.CloneDefaults(NPCID.SnowmanGangsta);
			NPC.damage = 30;
			NPC.defense = 0;
			NPC.lifeMax = 250;
			NPC.value = 500f;
			NPC.knockBackResist = 0.5f;
			NPC.aiStyle = -1;
			NPC.coldDamage = true;
			AIType = NPCID.SnowmanGangsta;
			AnimationType = NPCID.SnowmanGangsta;
			Banner = NPC.type;
			BannerItem = ModContent.ItemType<Items.Placeable.EnemyBanners.SnowmanMuscleBanner>();
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
		{
			bestiaryEntry.Info.AddRange(new IBestiaryInfoElement[]
			{
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Invasions.FrostLegion,
				new FlavorTextBestiaryInfoElement(NPCHelper.BestiaryPath(Name)),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot)
		{
			npcLoot.Add(ItemDropRule.Common(ItemID.Shotgun, 20));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Accessories.Vanity.CarrotNose>(), 25));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Accessories.Defense.FrostyRose>(), 25));
			npcLoot.Add(ItemDropRule.Common(ItemID.Present, 150));
			npcLoot.Add(ItemDropRule.Common(ItemID.SnowBlock, 1, 5, 10));
			npcLoot.Add(ItemDropRule.Common(ItemID.Fedora, 50));

			//From Spirit Mod FrostSaucer.cs
			/*if (Main.invasionType == InvasionID.SnowLegion)
			{
				Main.invasionSize -= 1;
				if (Main.invasionSize < 0)
				{
					Main.invasionSize = 0;
				}
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					//icon: 1 = Frost Moon, 2 = Pumpkin Moon, 3 = Old One's Army, 4 = Goblin Army, 5 = Frost Legion, 6 = Pirate Invasion, 7 = Martian Madness
					//Any other number (including 0) will be a generic invasion icon
					Main.ReportInvasionProgress(Main.invasionSizeStart - Main.invasionSize, Main.invasionSizeStart, 5, 0);
				}
				if (Main.netMode == NetmodeID.Server)
				{
					NetMessage.SendData(MessageID.InvasionProgressReport, -1, -1, null, Main.invasionProgress, (float)Main.invasionProgressMax, (float)Main.invasionProgressIcon, 0f, 0, 0, 0);
				}
			}*/
		}

		// AI copied from the Snowman Gangsta

		public override void AI()
		{
			float speed = 2f;
			float movementSpeedX = 0.6f;

			NPC.ai[2] += 1f;

			/* Snowman Gangsta doesn't shoot if confused.
			if (NPC.confused)
			{
				NPC.ai[2] = 0f;
			}
			*/

			if (NPC.ai[2] >= 180f)
			{
				NPC.ai[2] = 0f;
				Player target = Main.player[NPC.target];
				bool canShootAtTarget = target.active && !target.dead && NPC.AI_GlobalFiringDistanceCheck(NPC.Center, target.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient && canShootAtTarget)
				{
					Vector2 projectileVector = new(NPC.Center.X - (NPC.direction * 12), NPC.Center.Y);
					float speedX = target.Center.X - projectileVector.X;
					float speedY = target.Center.Y - projectileVector.Y;
					float sqrtX2Y2 = (float)Math.Sqrt(speedX * speedX + speedY * speedY);
					sqrtX2Y2 = 9f / sqrtX2Y2;
					speedX *= sqrtX2Y2;
					speedY *= sqrtX2Y2;

					if (speedX < 0 && NPC.direction == 1)
					{
						speedX *= -1;
					}
					if (speedX > 0 && NPC.direction == -1)
					{
						speedX *= -1;
					}

					projectileVector.X += speedX;
					projectileVector.Y += speedY;

					NPC.FaceTarget();
					int projectileDamage = 15;
					int projectileType = ProjectileID.BulletSnowman;

					ModContent.GetInstance<RijamsMod>().BroadcastSound(SoundID.Item36, NPC.position);

					for (int i = 0; i < 3; i++)
					{
						int newProjectile = Projectile.NewProjectile(Entity.GetSource_FromAI(), projectileVector.X, projectileVector.Y, speedX, speedY, projectileType, projectileDamage, 0.5f, Main.myPlayer);
						Main.projectile[newProjectile].ai[0] = 2f;
						Main.projectile[newProjectile].timeLeft = 300;
						Main.projectile[newProjectile].friendly = false;
						NetMessage.SendData(MessageID.SyncProjectile, -1, -1, null, newProjectile);
						NPC.netUpdate = true;
						speedY += Main.rand.Next(-60, 60) * sqrtX2Y2;
						speedX += Main.rand.Next(-20, 20) * sqrtX2Y2;
					}
				}
			}

			if (NPC.velocity.Y == 0f)
			{
				if (NPC.localAI[2] == NPC.position.X)
				{
					NPC.direction *= -1;
					NPC.ai[3] = 60f;
					NPC.netUpdate = true;
				}
				NPC.localAI[2] = NPC.position.X;
				if (NPC.ai[3] == 0f)
				{
					NPC.TargetClosest();
				}
				NPC.ai[0] += 1f;
				if (NPC.ai[0] > 2f)
				{
					NPC.ai[0] = 0f;
					NPC.ai[1] += 1f;
					NPC.velocity.Y = -8.2f;
					NPC.velocity.X += NPC.direction * movementSpeedX * 1.1f;
				}
				else
				{
					NPC.velocity.Y = -6f;
					NPC.velocity.X += NPC.direction * movementSpeedX * 0.9f;
				}
				NPC.spriteDirection = NPC.direction;
			}
			NPC.velocity.X += NPC.direction * movementSpeedX * 0.01f;

			if (NPC.ai[3] > 0f)
			{
				NPC.ai[3] -= 1f;
			}
			if (NPC.velocity.X > speed && NPC.direction > 0)
			{
				NPC.velocity.X = speed;
			}
			if (NPC.velocity.X < -speed && NPC.direction < 0)
			{
				NPC.velocity.X = -speed;
			}
		}

		public override float SpawnChance(NPC.Spawner spawner)
		{
			if (SpawnCondition.FrostLegion.Active)
			{
				return SpawnCondition.FrostLegion.Chance * 0.2f;
			}
			return 0;
		}
	}
}