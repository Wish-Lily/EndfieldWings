using EndfieldWings.Common.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EndfieldWings.Content.Items.Accessories
{
	/// <summary>
	/// 岁醒天时：解锁十二时辰轮盘的饰品。
	/// 来源为「岁时」Boss 掉落（Boss 尚未实现，暂时没有获取途径）。
	/// </summary>
	public class SuiXingTianshi : ModItem
	{
		public override void SetDefaults()
		{
			Item.width = 32;
			Item.height = 32;
			Item.value = Item.sellPrice(gold: 10);
			Item.rare = ItemRarityID.Master;
			Item.accessory = true;
		}

		public override void UpdateAccessory(Player player, bool hideVisual)
		{
			player.GetModPlayer<ShichenWheelPlayer>().WheelUnlocked = true;
		}
	}
}
