using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace EndfieldWings.Common.Players
{
	/// <summary>
	/// 祀岁翼的飞行控制器（自定义飞行，不依赖原版翅膀系统）。
	///
	/// 模式 0「巡航」：按住跳跃向上加速，松开后正常下落；跳跃 + ↓ 悬停。
	/// 模式 1「悬浮」：垂直/水平即时响应，松开立即停住。
	/// 空中连按两次跳跃切换模式。
	/// </summary>
	public class SiWingsPlayer : ModPlayer
	{
		public const int Cruise = 0;
		public const int Hover = 1;

		private const int DoubleTapWindow = 15;

		// 巡航
		private const float CruiseAscendAccel = 0.45f;
		private const float CruiseMaxAscent = 9f;
		private const float CruiseMaxDescent = 6.5f;

		// 悬浮
		public const float HoverAscendSpeed = 6.5f;
		public const float HoverDescendSpeed = 6.5f;
		public const float HoverHorizontalSpeed = 8f;

		/// <summary>本帧是否装备了祀岁翼。</summary>
		public bool WingsEquipped;

		/// <summary>是否显示翅膀外观。</summary>
		public bool WingsVisible;

		/// <summary>自定义飞行是否生效（有其它翅膀时让位）。</summary>
		public bool SiWingsFlightActive;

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

		public int FlightMode = Cruise;
		public bool HoverEngaged;

		private bool _prevJump;
		private int _doubleTapTimer;

		public override void ResetEffects()
		{
			WingsEquipped = false;
			WingsVisible = false;
			SiWingsFlightActive = false;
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
				HoverEngaged = false;
				_prevJump = p.controlJump;
				return;
			}

			UpdateModeSwitch(p);

			if (FlightMode == Hover) {
				UpdateHoverFlight(p);
			}
			else {
				HoverEngaged = false;
				UpdateCruiseFlight(p);
			}

			ApplySpecialMechanics(p);
		}

		private void UpdateModeSwitch(Player p)
		{
			bool pressed = p.controlJump && !_prevJump;
			_prevJump = p.controlJump;

			if (pressed && !IsStanding(p)) {
				if (_doubleTapTimer > 0) {
					FlightMode = FlightMode == Cruise ? Hover : Cruise;
					HoverEngaged = false;
					_doubleTapTimer = 0;

					Main.NewText(
						Language.GetTextValue(FlightMode == Hover ? EndfieldWings.ModeHoverKey : EndfieldWings.ModeCruiseKey),
						FlightMode == Hover ? new Color(255, 214, 140) : new Color(120, 220, 255));
					return;
				}

				_doubleTapTimer = DoubleTapWindow;
				return;
			}

			if (_doubleTapTimer > 0) {
				_doubleTapTimer--;
			}
		}

		/// <summary>巡航：空中无重力悬停，跳跃上升、↓ 下降。</summary>
		private void UpdateCruiseFlight(Player p)
		{
			if (IsStanding(p)) {
				return;
			}

			if (p.controlJump) {
				p.velocity.Y = MathHelper.Max(p.velocity.Y - CruiseAscendAccel, -CruiseMaxAscent);
			}
			else if (p.controlDown) {
				p.velocity.Y = MathHelper.Min(p.velocity.Y + CruiseAscendAccel, CruiseMaxDescent);
			}
			else {
				// 不按上下：抵消重力，停在原地
				p.velocity.Y = 0f;
			}
		}

		/// <summary>悬浮：上下左右即时响应。</summary>
		private void UpdateHoverFlight(Player p)
		{
			if (IsStanding(p)) {
				HoverEngaged = false;
				return;
			}

			HoverEngaged = true;

			if (p.controlDown) {
				p.velocity.Y = HoverDescendSpeed;
			}
			else if (p.controlUp) {
				p.velocity.Y = -HoverAscendSpeed;
			}
			else {
				p.velocity.Y = 0f;
			}

			if (p.controlLeft) {
				p.velocity.X = -HoverHorizontalSpeed;
			}
			else if (p.controlRight) {
				p.velocity.X = HoverHorizontalSpeed;
			}
			else {
				p.velocity.X = 0f;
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

		private void ApplySpecialMechanics(Player p)
		{
			// TODO
		}
	}
}
