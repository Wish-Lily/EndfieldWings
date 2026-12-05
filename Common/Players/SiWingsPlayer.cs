using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EndfieldWings.Common.Players
{
	/// <summary>
	/// 祀岁翼的飞行控制器（单模式，参考双足翼龙之翼）。
	///
	/// 按住跳跃：上升
	/// 松开跳跃：下落
	/// 跳跃 + ↓：悬停，垂直速度快速衰减，水平速度提升
	/// 无限飞行，落地/站方块时交还普通移动。
	/// </summary>
	public class SiWingsPlayer : ModPlayer
	{
		// 上升
		private const float AscendAccel = 0.5f;
		private const float MaxAscent = 7f;

		// 悬停
		private const float HoverVerticalDecay = 0.828f;
		private const float HoverHorizontalMultiplier = 1.5f;

		// 水平
		private const float HorizontalAccel = 0.5f;
		private const float HorizontalMax = 8f;
		private const float HorizontalDecay = 0.5f;

		/// <summary>本帧是否装备了祀岁翼。</summary>
		public bool WingsEquipped;

		/// <summary>是否显示翅膀外观。</summary>
		public bool WingsVisible;

		/// <summary>自定义飞行是否生效（有其它翅膀时让位）。</summary>
		public bool SiWingsFlightActive;

		/// <summary>是否处于悬停状态。</summary>
		public bool Hovering;

		/// <summary>合并 HUD 的位置（-1 表示默认位置）。</summary>
		public float HudX = -1f;
		public float HudY = -1f;

		public override void SaveData(TagCompound tag)
		{
			tag["HudX"] = HudX;
			tag["HudY"] = HudY;
		}

		public override void LoadData(TagCompound tag)
		{
			if (tag.ContainsKey("HudX")) {
				HudX = tag.GetFloat("HudX");
			}

			if (tag.ContainsKey("HudY")) {
				HudY = tag.GetFloat("HudY");
			}
		}

		public override void ResetEffects()
		{
			WingsEquipped = false;
			WingsVisible = false;
			SiWingsFlightActive = false;
			Hovering = false;
		}

		public override void PostUpdateEquips()
		{
			// 有其它翅膀时，飞行交给原版翅膀，祀岁翼只保留属性加成
			SiWingsFlightActive = WingsEquipped && !HasOtherWing();
		}

		private bool HasOtherWing()
		{
			int last = System.Math.Min(10, Player.armor.Length);
			for (int i = 3; i < last; i++) {
				Item item = Player.armor[i];
				if (item != null && !item.IsAir && item.wingSlot > 0) {
					return true;
				}
			}

			return false;
		}

		public override void PreUpdateMovement()
		{
			Player p = Player;

			if (p.whoAmI != Main.myPlayer) {
				return;
			}

			if (!SiWingsFlightActive || p.mount.Active || p.dead) {
				Hovering = false;
				return;
			}

			UpdateFlight(p);
		}

		private void UpdateFlight(Player p)
		{
			if (IsStanding(p)) {
				Hovering = false;
				return;
			}

			bool jump = p.controlJump;
			bool down = p.controlDown;
			Hovering = jump && down;

			// 垂直
			if (Hovering) {
				// 原版重力会在本方法之后再加一次，这里先扣掉，保证悬停时净垂直速度为 0
				p.velocity.Y = p.velocity.Y * HoverVerticalDecay - p.gravity;
				if (System.Math.Abs(p.velocity.Y + p.gravity) < 0.1f) {
					p.velocity.Y = -p.gravity;
				}
			}
			else if (jump) {
				p.velocity.Y = MathHelper.Max(p.velocity.Y - AscendAccel, -MaxAscent);
			}
			// 不按跳跃：交给原版重力

			// 水平
			float max = HorizontalMax * (Hovering ? HoverHorizontalMultiplier : 1f);
			if (p.controlLeft || p.controlRight) {
				float direction = p.controlRight ? 1f : -1f;
				p.velocity.X = MathHelper.Clamp(p.velocity.X + direction * HorizontalAccel, -max, max);
			}
			else if (p.velocity.X > 0f) {
				p.velocity.X = MathHelper.Max(0f, p.velocity.X - HorizontalDecay);
			}
			else if (p.velocity.X < 0f) {
				p.velocity.X = MathHelper.Min(0f, p.velocity.X + HorizontalDecay);
			}
		}

		private static bool IsStanding(Player p)
		{
			int feetY = (int)((p.position.Y + p.height + 1f) / 16f);
			int leftX = (int)(p.position.X / 16f);
			int rightX = (int)((p.position.X + p.width - 1f) / 16f);

			for (int x = leftX; x <= rightX; x++) {
				if (!WorldGen.InWorld(x, feetY, 1)) {
					continue;
				}

				Tile tile = Main.tile[x, feetY];
				if (tile.HasTile && (Main.tileSolid[tile.TileType] || TileID.Sets.Platforms[tile.TileType])) {
					return true;
				}
			}

			return false;
		}
	}
}
