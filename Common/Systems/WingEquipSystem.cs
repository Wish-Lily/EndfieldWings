using System;
using System.Reflection;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace EndfieldWings.Common.Systems
{
	/// <summary>
	/// 原版 ItemSlot.CanEquipBothAccessories 会拒绝同时装备两个翅膀。
	/// 这里放行「祀岁翼 + 任意一个翅膀」，其他组合仍按原版规则判断。
	/// </summary>
	public class WingEquipSystem : ModSystem
	{
		private static Hook equipHook;

		public override void Load()
		{
			try {
				MethodInfo method = typeof(ItemSlot).GetMethod("CanEquipBothAccessories",
					BindingFlags.Public | BindingFlags.Static);
				if (method == null) {
					Mod.Logger.Warn("WingEquipSystem: ItemSlot.CanEquipBothAccessories not found");
					return;
				}

				equipHook = new Hook(method, new Func<Item, Item, bool, bool>(AllowSiWings));
				Mod.Logger.Info("WingEquipSystem: detour installed");
			}
			catch (Exception e) {
				equipHook = null;
				Mod.Logger.Warn($"WingEquipSystem: detour failed: {e}");
			}
		}

		public override void Unload()
		{
			try {
				equipHook?.Dispose();
			}
			catch {
			}

			equipHook = null;
		}

		private static bool AllowSiWings(Item acc1, Item acc2, bool vanity)
		{
			int siType = ModContent.ItemType<Content.Items.Accessories.SiWings>();
			if (acc1.type == siType || acc2.type == siType) {
				return true;
			}

			return VanillaCheck(acc1, acc2, vanity);
		}

		/// <summary>1.4.4 版 CanEquipBothAccessories 的等价判断。</summary>
		private static bool VanillaCheck(Item acc1, Item acc2, bool vanity)
		{
			if (acc1.type == acc2.type) {
				return false;
			}

			if (acc1.wingSlot > 0 && acc2.wingSlot > 0) {
				if (vanity && (acc1.type == ItemID.Yoraiz0rWings || acc2.type == ItemID.Yoraiz0rWings)) {
					return true;
				}

				return false;
			}

			return true;
		}
	}
}
