using System;
using EndfieldWings.Common.Shichen;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace EndfieldWings.Common.Players
{
	/// <summary>
	/// 岁醒天时：十二时辰轮盘。
	///
	/// 装备后按当前时辰提供常驻被动：
	/// 子 近战 +8% / 丑 暴击 +5% / 寅 移速 +8% / 卯 负面时间 -20%
	/// 辰 魔法 +8% / 巳 生命再生 +1 / 午 金币 +10% / 未 放置速度 +20%
	/// 申 防御 +4 / 酉 药水效果 +15% / 戌 召唤 +10% / 亥 饱腹时间 +50%
	///
	/// 卯 / 酉 / 亥 通过每帧微调 buff 剩余时间实现，是近似值。
	/// </summary>
	public class ShichenWheelPlayer : ModPlayer
	{
		/// <summary>本帧装备了岁醒天时（由 UpdateAccessory 设置，供 HUD 使用）。</summary>
		public bool WheelUnlocked;

		/// <summary>当前时辰（0–11；-1 表示未激活）。</summary>
		public int CurrentIndex = -1;

		/// <summary>
		/// 直接扫装备栏判断是否佩戴岁醒天时。
		/// PostUpdateBuffs 早于 UpdateEquips，不能依赖本帧的 WheelUnlocked。
		/// </summary>
		public bool HasWheel {
			get {
				int type = ModContent.ItemType<Content.Items.Accessories.SuiXingTianshi>();
				for (int i = 3; i < Player.armor.Length; i++) {
					if (Player.armor[i].type == type) {
						return true;
					}
				}

				return false;
			}
		}

		/// <summary>轮盘是否生效（佩戴岁醒天时且存活）。</summary>
		public bool WheelActive => HasWheel && !Player.dead;

		// buff 时间微调的累加器（避免每次取整造成漂移）
		private float debuffTick;
		private float potionTick;
		private float wellFedTick;

		public override void ResetEffects()
		{
			WheelUnlocked = false;
		}

		public override void PostUpdateEquips()
		{
			CurrentIndex = -1;

			if (!WheelUnlocked) {
				return;
			}

			CurrentIndex = ShichenWheel.GetIndex(out _);
			ApplyPassive(CurrentIndex);
		}

		private void ApplyPassive(int index)
		{
			switch (index) {
				case 0: // 子：近战伤害 +8%
					Player.GetDamage(DamageClass.Melee) += 0.08f;
					break;
				case 1: // 丑：暴击率 +5%
					Player.GetCritChance(DamageClass.Generic) += 5f;
					break;
				case 2: // 寅：移速 +8%
					Player.moveSpeed += 0.08f;
					break;
				case 4: // 辰：魔法伤害 +8%
					Player.GetDamage(DamageClass.Magic) += 0.08f;
					break;
				case 5: // 巳：生命再生 +1
					Player.lifeRegen += 1;
					break;
				case 7: // 未：放置速度 +20%（摔伤 -50% 暂未实现）
					Player.tileSpeed += 0.20f;
					break;
				case 8: // 申：防御 +4
					Player.statDefense += 4;
					break;
				case 10: // 戌：召唤伤害 +10%
					Player.GetDamage(DamageClass.Summon) += 0.10f;
					break;
				// 3 卯 / 6 午 / 9 酉 / 11 亥 分别在 PostUpdateBuffs / GlobalNPC 里处理
			}
		}

		public override void PostUpdateBuffs()
		{
			if (!WheelActive) {
				return;
			}

			int index = ShichenWheel.GetIndex(out _);
			switch (index) {
				case 3: // 卯：负面状态持续时间 -20%
					TickDebuffShorten();
					break;
				case 9: // 酉：药水效果 +15%（近似：正向 buff 时间延长 15%）
					TickPotionExtend();
					break;
				case 11: // 亥：饱腹时间 +50%
					TickWellFedExtend();
					break;
			}
		}

		private void TickDebuffShorten()
		{
			debuffTick += 0.25f;
			if (debuffTick < 1f) {
				return;
			}

			debuffTick -= 1f;
			int count = Math.Min(Player.buffType.Length, Player.buffTime.Length);
			for (int i = 0; i < count; i++) {
				int type = Player.buffType[i];
				if (type <= 0 || type >= Main.debuff.Length || !Main.debuff[type]) {
					continue;
				}

				if (Player.buffTime[i] > 2) {
					Player.buffTime[i]--;
				}
			}
		}

		private void TickPotionExtend()
		{
			potionTick += 0.15f;
			if (potionTick < 1f) {
				return;
			}

			potionTick -= 1f;
			int count = Math.Min(Player.buffType.Length, Player.buffTime.Length);
			for (int i = 0; i < count; i++) {
				int type = Player.buffType[i];
				if (type <= 0 || type >= Main.debuff.Length || Main.debuff[type]) {
					continue;
				}

				if (IsWellFed(type)) {
					continue;
				}

				Player.buffTime[i]++;
			}
		}

		private void TickWellFedExtend()
		{
			wellFedTick += 0.5f;
			if (wellFedTick < 1f) {
				return;
			}

			wellFedTick -= 1f;
			int count = Math.Min(Player.buffType.Length, Player.buffTime.Length);
			for (int i = 0; i < count; i++) {
				if (IsWellFed(Player.buffType[i])) {
					Player.buffTime[i]++;
				}
			}
		}

		private static bool IsWellFed(int type)
		{
			return type == BuffID.WellFed || type == BuffID.WellFed2 || type == BuffID.WellFed3;
		}
	}
}
