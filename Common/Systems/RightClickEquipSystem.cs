using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EndfieldWings.Common.Systems
{
	/// <summary>
	/// 只特殊处理祀岁翼的右键装备：
	/// 右键祀岁翼时直接放进空饰品槽，不受“已有翅膀”影响。
	/// 其他饰品与翅膀完全走原版右键逻辑，不做任何干预。
	/// </summary>
	public class RightClickEquipSystem : ModSystem
	{
		private delegate void orig_RightClick(Item[] inv, int context, int slot);
		private delegate void RightClickHook(orig_RightClick orig, Item[] inv, int context, int slot);

		private static Hook hook;
		private static Mod mod;

		public override void Load()
		{
			mod = Mod;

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

			// 只在真正的右键释放帧介入，避免其他界面/模组在悬停等时机误调用
			if (!Main.mouseRightRelease) {
				orig(inv, context, slot);
				return;
			}

			if (player != null && player.active && inv == player.inventory
				&& TryCustomEquip(player, inv, slot)) {
				mod?.Logger.Info($"RightClickEquipSystem: equipped SiWings (context={context}, slot={slot})");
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

			// 只特殊处理祀岁翼；其他饰品和翅膀完全走原版右键逻辑
			int siType = ModContent.ItemType<Content.Items.Accessories.SiWings>();
			if (item.type != siType) {
				return false;
			}

			// 已经戴着祀岁翼时不再处理，交给原版（避免重复佩戴）
			if (HasSiWings(player)) {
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
