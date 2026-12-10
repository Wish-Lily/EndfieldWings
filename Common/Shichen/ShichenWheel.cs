using System;
using Terraria;

namespace EndfieldWings.Common.Shichen
{
	/// <summary>
	/// 十二时辰的时间计算。
	///
	/// Terraria 一天 24 分钟：白天 6 个时辰、夜晚 6 个时辰，各自等分
	/// （不按昼夜长度比例，避免昼夜不等长时错位）。
	/// 子时从世界每天开始算起，亥时收尾。
	/// </summary>
	public static class ShichenWheel
	{
		public const int Count = 12;

		public static readonly string[] FullNames = {
			"子时", "丑时", "寅时", "卯时", "辰时", "巳时",
			"午时", "未时", "申时", "酉时", "戌时", "亥时"
		};

		public static readonly string[] ShortNames = {
			"子", "丑", "寅", "卯", "辰", "巳",
			"午", "未", "申", "酉", "戌", "亥"
		};

		/// <summary>当前时辰索引（0–11，子 = 0）。</summary>
		public static int CurrentIndex => GetIndex(out _);

		/// <summary>
		/// 取当前时辰索引，并给出该时辰内的进度（0–1）。
		/// </summary>
		public static int GetIndex(out float progress)
		{
			progress = 0f;

			if (Main.gameMenu) {
				return 0;
			}

			bool day = Main.dayTime;
			double length = day ? Main.dayLength : Main.nightLength;
			if (length <= 0.0) {
				return day ? 0 : 6;
			}

			double p = Main.time / length;
			p = Math.Clamp(p, 0.0, 0.999999);
			double six = p * 6.0;
			int local = Math.Clamp((int)six, 0, 5);
			progress = (float)(six - local);
			return day ? local : 6 + local;
		}

		/// <summary>当前时辰剩余秒数。</summary>
		public static float SecondsLeft(float progress)
		{
			double length = Main.dayTime ? Main.dayLength : Main.nightLength;
			if (length <= 0.0) {
				return 0f;
			}

			return (float)((1.0 - progress) * (length / 6.0) / 60.0);
		}

		public static int NextIndex(int index)
		{
			return (index + 1) % Count;
		}

		public static string FullName(int index)
		{
			return index >= 0 && index < Count ? FullNames[index] : "—";
		}

		public static string ShortName(int index)
		{
			return index >= 0 && index < Count ? ShortNames[index] : "—";
		}
	}
}
