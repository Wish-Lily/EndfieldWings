using EndfieldWings.Common.Players;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EndfieldWings.Content.Items.Accessories
{
	/// <summary>
	/// 祀岁翼：普通饰品，不再占用翅膀字段。
	/// 飞行由 SiWingsPlayer 自己实现，外观由 SiWingDrawLayer 自行绘制。
	/// </summary>
	public class SiWings : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.value = Item.sellPrice(gold: 20);
			Item.rare = ItemRarityID.Master;
			Item.accessory = true;

			// 名字固定为中文（本地化偶发不生效时兜底）
			Item.SetNameOverride("祀岁翼");
		}

		/// <summary>名字颜色随时间循环变化。</summary>
		public override void ModifyTooltips(System.Collections.Generic.List<TooltipLine> tooltips)
		{
			float hue = (Main.GlobalTimeWrappedHourly * 0.35f) % 1f;
			Color color = Main.hslToRgb(hue, 0.85f, 0.68f);
			foreach (TooltipLine line in tooltips) {
				if (line.Name == "ItemName") {
					line.OverrideColor = color;
				}
			}
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			SiWingsPlayer wings = player.GetModPlayer<SiWingsPlayer>();
			wings.WingsEquipped = true;
			wings.WingsVisible = !hideVisual;

			// ===== 数值加成 =====
			player.statDefense += 52;                        // 防御力 +52
			player.GetDamage(DamageClass.Generic) += 0.40f;  // 全伤害 +40%
			player.GetCritChance(DamageClass.Generic) += 20f; // 暴击率 +20%
			player.endurance += 0.10f;                       // 伤害减免 +10%
		}
	}
}
