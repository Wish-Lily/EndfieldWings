using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace EndfieldWings.Common.GlobalItems
{
	/// <summary>
	/// 本模组物品的中文名与效果说明。
	/// 直接写在代码里，避免 hjson 被 tML 的本地化导出追加坏之后整份失效。
	/// 仅在中文语言下生效，英文仍走 hjson。
	/// </summary>
	public class ChineseItemText : GlobalItem
	{
		private static readonly Dictionary<Type, (string Name, string[] Lines)> Data = new() {
			[typeof(Content.Items.Accessories.SiWings)] = ("祀岁翼", new[] {
				"无限飞行",
				"· 上升 126 mph，下坠 81 mph，水平 103 mph",
				"按住跳跃上升，按住 ↓ 加速下坠",
				"跳跃 + ↓：悬停（垂直速度快速归零）",
				"悬停时水平速度与加速度提升",
				"水平移动有加速与惯性",
				"",
				"属性加成",
				"· 防御力 +52",
				"· 全伤害 +40%",
				"· 暴击率 +20%",
				"· 伤害减免 +10%",
				"",
				"可与其它翅膀同时装备",
				"同时装备其它翅膀时，其它翅膀也会无限飞行",
				"本饰品只保留属性加成",
				"",
				"按 O 打开权能轮盘"
			}),
			[typeof(Content.Items.Accessories.Shichen.ZiWuSword)] = ("子武剑", new[] {
				"攻击时 20% 概率无视敌方防御",
				"十二权能物之一 · 子时"
			}),
			[typeof(Content.Items.Accessories.Shichen.ChouMouChess)] = ("丑谋棋", new[] {
				"受击时 20% 概率完全闪避该次伤害",
				"十二权能物之一 · 丑时"
			}),
			[typeof(Content.Items.Accessories.Shichen.YinShiPot)] = ("寅诗壶", new[] {
				"免疫常规负面状态",
				"特殊负面状态（药水病、窒息、微光、模组负面）持续时间减半",
				"十二权能物之一 · 寅时"
			}),
			[typeof(Content.Items.Accessories.Shichen.MaoLvBell)] = ("卯律钟", new[] {
				"受伤判定框缩小至 2/3",
				"十二权能物之一 · 卯时"
			}),
			[typeof(Content.Items.Accessories.Shichen.ChenWenBook)] = ("辰文书", new[] {
				"受到致命伤时免死一次",
				"立即恢复 25% 最大生命值并获得短暂无敌",
				"冷却 600 秒",
				"十二权能物之一 · 辰时"
			}),
			[typeof(Content.Items.Accessories.Shichen.SiNongStake)] = ("巳农桩", new[] {
				"命中敌人时种下「因」，同一敌人最多 2 层",
				"叠满 2 层后 5 秒结果：",
				"对目标造成期间伤害总和 60% 的伤害",
				"并回复其中 3% 的生命",
				"十二权能物之一 · 巳时"
			}),
			[typeof(Content.Items.Accessories.Shichen.WuShangShuttle)] = ("午商梭", new[] {
				"免疫摔落伤害、岩浆伤害与溺水",
				"在 NPC 处购买物品返还 50% 花费",
				"十二权能物之一 · 午时"
			}),
			[typeof(Content.Items.Accessories.Shichen.WeiJianRuler)] = ("未建尺", new[] {
				"近战武器额外获得魔法伤害加成",
				"魔法武器额外获得近战伤害加成",
				"十二权能物之一 · 未时"
			}),
			[typeof(Content.Items.Accessories.Shichen.ShenZhuWheel)] = ("申铸轮", new[] {
				"视为同时处于所有制作环境",
				"（工作台、熔炉、秘银砧、水 / 蜂蜜 / 岩浆等）",
				"十二权能物之一 · 申时"
			}),
			[typeof(Content.Items.Accessories.Shichen.YouLiaoScale)] = ("酉疗秤", new[] {
				"攻击额外造成目标 0.5% 最大生命值的伤害",
				"十二权能物之一 · 酉时"
			}),
			[typeof(Content.Items.Accessories.Shichen.XuHuiScroll)] = ("戌绘卷", new[] {
				"按 U 打开画卷空间：50 格随身储物",
				"点击格子与鼠标上的物品交换",
				"摘下绘卷，其中物品也不会丢失",
				"开启「意」时，每天天亮存量翻倍",
				"十二权能物之一 · 戌时"
			}),
			[typeof(Content.Items.Accessories.Shichen.HaiShiStove)] = ("亥食灶", new[] {
				"每秒回复自身 0.5% 最大生命值",
				"十二权能物之一 · 亥时"
			}),
			[typeof(Content.Items.Accessories.SuiXingTianshi)] = ("岁醒天时", new[] {
				"解锁十二时辰轮盘",
				"HUD 显示当前 / 下一时辰与十二格刻度",
				"按时辰轮转获得常驻被动：",
				"子 近战 +8% · 丑 暴击 +5% · 寅 移速 +8%",
				"卯 负面时间 -20% · 辰 魔法 +8% · 巳 生命再生 +1",
				"午 金币 +10% · 未 放置速度 +20% · 申 防御 +4",
				"酉 药水效果 +15% · 戌 召唤 +10% · 亥 饱腹时间 +50%",
				"「岁时」Boss 掉落（Boss 尚未实现）"
			}),
			[typeof(Content.Items.Test.TestMeleeBoost)] = ("测试·近战增幅", new[] {
				"近战伤害 +100%",
				"测试用（工作台：1 木材）"
			}),
			[typeof(Content.Items.Test.TestRangedBoost)] = ("测试·远程增幅", new[] {
				"远程伤害 +100%",
				"测试用（工作台：1 木材）"
			}),
			[typeof(Content.Items.Test.TestMagicBoost)] = ("测试·魔法增幅", new[] {
				"魔法伤害 +100%",
				"测试用（工作台：1 木材）"
			}),
			[typeof(Content.Items.Test.TestSummonBoost)] = ("测试·召唤增幅", new[] {
				"召唤伤害 +100%",
				"测试用（工作台：1 木材）"
			}),
			[typeof(Content.Items.Test.TestGun)] = ("测试步枪", new[] {
				"伤害 100",
				"测试用（工作台：1 木材）"
			})
		};

		private static bool IsChinese => Language.ActiveCulture != null
			&& Language.ActiveCulture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase);

		public override void SetDefaults(Item item)
		{
			if (!IsChinese || item.ModItem == null) {
				return;
			}

			if (Data.TryGetValue(item.ModItem.GetType(), out var data)) {
				item.SetNameOverride(data.Name);
			}
		}

		public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
		{
			if (!IsChinese || item.ModItem == null) {
				return;
			}

			if (!Data.TryGetValue(item.ModItem.GetType(), out var data)) {
				return;
			}

			// 只保留物品名这一行，其余用代码里的完整说明替换
			tooltips.RemoveAll(line => line.Name != "ItemName");

			for (int i = 0; i < data.Lines.Length; i++) {
				tooltips.Add(new TooltipLine(Mod, $"EndfieldChineseTip{i}", data.Lines[i]));
			}
		}
	}
}
