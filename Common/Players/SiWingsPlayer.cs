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
		// 天界星盘：垂直加速度 153 mph/s ≈ 0.5 px/tick²
		private const float AscendAccel = 0.5f;
		private const float MaxAscent = 24.64f;

		// 下坠：81 mph ≈ 15.84 px/tick
		private const float FallAccel = 0.5f;
		private const float MaxFall = 15.84f;

		// 悬停
		private const float HoverVerticalDecay = 0.8f;
		private const float HoverTinyFall = 0.00001f;
		private const float HoverHorizontalMultiplier = 1.5f;

		// 水平：天界星盘 16× 基础加速度（0.08 × 16 = 1.28），悬停 4.5×（0.36）
		private const float HorizontalAccel = 1.28f;
		private const float HorizontalAccelHover = 0.36f;
		private const float HorizontalMax = 20.14f;
		private const float HorizontalDecay = 1.28f;

		/// <summary>本帧是否装备了祀岁翼。</summary>
		public bool WingsEquipped;

		/// <summary>是否显示翅膀外观。</summary>
		public bool WingsVisible;

		/// <summary>自定义飞行是否生效（有其它翅膀时让位）。</summary>
		public bool SiWingsFlightActive;

		/// <summary>是否处于悬停状态。</summary>
		public bool Hovering;

		private float hoverY;
		private bool wasHovering;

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
			SiWingsFlightActive = false;

			if (!WingsEquipped) {
				return;
			}

			// 有其它翅膀时：飞行交给原版翅膀，但把翅膀能量补满，实现无限飞行
			// （与原版翱翔之证同样的做法：每帧把 wingTime 回满）
			if (HasOtherWing()) {
				Player.wingTimeMax = 999999;
				Player.wingTime = Player.wingTimeMax;
				return;
			}

			SiWingsFlightActive = true;

			// 下坠时抬高原版下落上限（默认 10 px/tick ≈ 51 mph）
			if (Player.controlDown && !Player.controlJump) {
				Player.maxFallSpeed = MathHelper.Max(Player.maxFallSpeed, MaxFall);
			}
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
				wasHovering = false;
				return;
			}

			UpdateFlight(p);
		}

		/// <summary>悬停期间锁住高度，避免原版重力造成的缓慢漂移。</summary>
		public override void PostUpdate()
		{
			if (Hovering && SiWingsFlightActive && !Player.dead) {
				Player.position.Y = hoverY;
				Player.velocity.Y = HoverTinyFall;
			}
		}

		private void UpdateFlight(Player p)
		{
			if (IsStanding(p)) {
				Hovering = false;
				wasHovering = false;
				return;
			}

			bool jump = p.controlJump;
			bool down = p.controlDown;
			bool nowHover = jump && down;

			if (nowHover && !wasHovering) {
				hoverY = p.position.Y;
			}

			wasHovering = nowHover;
			Hovering = nowHover;

			// 垂直
			if (Hovering) {
				// 与原版双足翼龙之翼一致：速度按系数衰减，再保留一个极小的下落速度
				// 这样姿态仍然是下落/飞行，而不是站立；位移小到可以忽略
				p.velocity.Y *= HoverVerticalDecay;
				if (p.velocity.Y > -2f && p.velocity.Y < 1f) {
					p.velocity.Y = HoverTinyFall;
				}

				p.gravity = 0f;
			}
			else if (jump) {
				p.velocity.Y = MathHelper.Max(p.velocity.Y - AscendAccel, -MaxAscent);
			}
			else if (down) {
				p.velocity.Y = MathHelper.Min(p.velocity.Y + FallAccel, MaxFall);
			}
			// 不按上下：交给原版重力

			// 水平
			float max = HorizontalMax * (Hovering ? HoverHorizontalMultiplier : 1f);
			float accel = Hovering ? HorizontalAccelHover : HorizontalAccel;
			if (p.controlLeft || p.controlRight) {
				float direction = p.controlRight ? 1f : -1f;
				p.velocity.X = MathHelper.Clamp(p.velocity.X + direction * accel, -max, max);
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
