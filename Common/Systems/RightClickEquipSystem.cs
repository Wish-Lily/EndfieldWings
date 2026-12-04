using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EndfieldWings.Common.Systems
{
	/// <summary>
	/// 只接管“右键装备”这一个动作：
	/// 当目标是祀岁翼，或已戴着祀岁翼再右键其他翅膀时，直接放进空饰品槽。
	/// 不修改任何兼容性判断，因此拖拽卸下、普通装备流程都不受影响；
	/// 同时限制最多两个翅膀，避免出现三个翅膀。
	/// </summary>
	public class RightClickEquipSystem : ModSystem
	{
		private delegate void orig_RightClick(Item[] inv, int context, int slot);
		private delegate void RightClickHook(orig_RightClick orig, Item[] inv, int context, int slot);

		private static Hook hook;

		public override void Load()
		{
			try {
				MethodInfo method = typeof(ItemSlot).GetMethod("RightClick",
					BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static, null,
					new[] { typeof(Item[]), typeof(int), typeof(int) }, null);

				if (method == null) {
					Mod.Logger.Warn("RightClickEquipSystem: ItemSlot.RightClick(Item[], int, int) not found");
					return;
				}

				hook = new Hook(method, new RightClickHook(Detour));
				Mod.Logger.Info("RightClickEquipSystem: detour installed");
			}
			catch (Exception e) {
				hook = null;
				Mod.Logger.Warn($"RightClickEquipSystem: detour failed: {e}");
			}
		}

		public override void Unload()
		{
			try {
				hook?.Dispose();
			}
			catch {
			}

			hook = null;
		}

		private static void Detour(orig_RightClick orig, Item[] inv, int context, int slot)
		{
			Player player = Main.LocalPlayer;

			if (player != null && player.active && inv == player.inventory
				&& TryCustomEquip(player, inv, slot)) {
				return;
			}

			orig(inv, context, slot);
		}

		private static bool TryCustomEquip(Player player, Item[] inv, int slot)
		{
			if (inv == null || slot < 0 || slot >= inv.Length) {
				return false;
			}

			Item item = inv[slot];
			if (item == null || item.IsAir) {
				return false;
			}

			int siType = ModContent.ItemType<Content.Items.Accessories.SiWings>();
			bool itemIsSi = item.type == siType;
			bool itemIsWing = item.wingSlot > 0;
			bool hasSi = HasSiWings(player);

			if (!itemIsSi && !(itemIsWing && hasSi)) {
				return false;
			}

			// 最多两个翅膀：祀岁翼 + 一个其他翅膀
			if (CountWings(player) >= 2) {
				return false;
			}

			int target = FindEmptyAccessorySlot(player);
			if (target < 0) {
				return false;
			}

			player.armor[target] = item.Clone();
			player.armor[target].stack = 1;

			item.stack--;
			if (item.stack <= 0) {
				item.TurnToAir();
			}

			return true;
		}

		private static int FindEmptyAccessorySlot(Player player)
		{
			int last = Math.Min(10, player.armor.Length);
			for (int i = 3; i < last; i++) {
				if (!player.armor[i].IsAir) {
					continue;
				}

				if (!player.IsItemSlotUnlockedAndUsable(i)) {
					continue;
				}

				return i;
			}

			return -1;
		}

		private static int CountWings(Player player)
		{
			int count = 0;
			int last = Math.Min(10, player.armor.Length);
			for (int i = 3; i < last; i++) {
				Item item = player.armor[i];
				if (item != null && !item.IsAir && item.wingSlot > 0) {
					count++;
				}
			}

			return count;
		}

		private static bool HasSiWings(Player player)
		{
			int siType = ModContent.ItemType<Content.Items.Accessories.SiWings>();
			int last = Math.Min(10, player.armor.Length);
			for (int i = 3; i < last; i++) {
				Item item = player.armor[i];
				if (item != null && !item.IsAir && item.type == siType) {
					return true;
				}
			}

			return false;
		}
	}
}
