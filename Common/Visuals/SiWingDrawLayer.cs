using EndfieldWings.Common.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace EndfieldWings.Common.Visuals
{
	/// <summary>
	/// 祀岁翼的自定义外观：不再依赖原版翅膀槽位，直接按帧绘制贴图。
	/// </summary>
	public class SiWingDrawLayer : PlayerDrawLayer
	{
		private static readonly string TexturePath =
			"EndfieldWings/Content/Items/Accessories/SiWings_Wings";

		private static Texture2D texture;

		public override void Load()
		{
			try {
				texture = ModContent.Request<Texture2D>(TexturePath,
					AssetRequestMode.ImmediateLoad).Value;
			}
			catch {
				texture = null;
			}
		}

		public override void Unload()
		{
			texture = null;
		}

		public override Position GetDefaultPosition()
		{
			// 画在身体后方、原版翅膀附近
			return new AfterParent(PlayerDrawLayers.Wings);
		}

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
		{
			Player player = drawInfo.drawPlayer;
			return !player.dead && player.GetModPlayer<SiWingsPlayer>().WingsVisible;
		}

		protected override void Draw(ref PlayerDrawSet drawInfo)
		{
			if (texture == null) {
				return;
			}

			const int frameWidth = 86;
			const int frameHeight = 62;

			Player player = drawInfo.drawPlayer;
			SiWingsPlayer wings = player.GetModPlayer<SiWingsPlayer>();

			int frame = 0;
			if (!player.dead && !IsStanding(player)) {
				frame = 1 + (int)(Main.GlobalTimeWrappedHourly * 8f) % 3;
			}

			if (texHeight(texture) < frameHeight * 4) {
				frame = 0;
			}

			Rectangle source = new(0, frame * frameHeight, frameWidth, frameHeight);
			Vector2 center = drawInfo.Center + new Vector2(0f, -6f) - Main.screenPosition;
			Vector2 origin = new(frameWidth / 2f, frameHeight / 2f);
			Color color = Color.White;
            float rotation = player.velocity.X * 0.02f;

			DrawData left = new(texture, center, source, color, rotation, origin, 1f,
				SpriteEffects.FlipHorizontally, 0);
			DrawData right = new(texture, center, source, color, -rotation, origin, 1f,
				SpriteEffects.None, 0);

			drawInfo.DrawDataCache.Add(left);
			drawInfo.DrawDataCache.Add(right);
		}

		private static int texHeight(Texture2D tex)
		{
			return tex.Height;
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
	}
}
