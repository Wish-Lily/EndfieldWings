using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace EndfieldWings.Common.Systems
{
	/// <summary>
	/// 原版通过 ItemSlot.AccCheck 拒绝同时装备两个翅膀。
	/// 这里放行「祀岁翼 + 任意一个翅膀」，其他组合仍走原版判断。
	/// </summary>
	public class WingEquipSystem : ModSystem
	{
		private delegate bool orig_AccCheck(Item[] itemCollection, Item item, int slot);

		private static Hook accHook;

		public override void Load()
		{
			try {
				MethodInfo method = typeof(ItemSlot).GetMethod("AccCheck",
					BindingFlags.Public | BindingFlags.Static, null,
					new[] { typeof(Item[]), typeof(Item), typeof(int) }, null);

				if (method == null) {
					Mod.Logger.Warn("WingEquipSystem: ItemSlot.AccCheck not found");
					return;
				}

				accHook = new Hook(method,
					new Func<orig_AccCheck, Item[], Item, int, bool>(Detour));
				Mod.Logger.Info("WingEquipSystem: AccCheck detour installed");
			}
			catch (Exception e) {
				accHook = null;
				Mod.Logger.Warn($"WingEquipSystem: detour failed: {e}");
			}
		}

		public override void Unload()
		{
			try {
				accHook?.Dispose();
			}
			catch {
			}

			accHook = null;
		}

		private static bool Detour(orig_AccCheck orig, Item[] itemCollection, Item item, int slot)
		{
			int siType = ModContent.ItemType<Content.Items.Accessories.SiWings>();

			// 正在装备祀岁翼：无论是否已有其他翅膀都放行
			if (item.type == siType) {
				return true;
			}

			// 已经戴着祀岁翼时，允许再装备其他翅膀
			if (itemCollection != null) {
				for (int i = 0; i < itemCollection.Length; i++) {
					Item worn = itemCollection[i];
					if (worn != null && !worn.IsAir && worn.type == siType) {
						return true;
					}
				}
			}

			return orig(itemCollection, item, slot);
		}
	}
}
