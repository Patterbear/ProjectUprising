using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000365 RID: 869
	internal class BitmapData
	{
		// Token: 0x06001555 RID: 5461 RVA: 0x00057698 File Offset: 0x00055898
		public BitmapData(Texture2D texture, float scale)
		{
			this._text = texture;
			this.height = Mathf.RoundToInt((float)texture.height * scale);
			this.width = Mathf.RoundToInt((float)texture.width * scale);
			this._invWidth = 1f / (float)this.width;
			this._invHeight = 1f / (float)this.height;
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x00057700 File Offset: 0x00055900
		public Color getPixelColor(int x, int y)
		{
			float u = Mathf.Clamp01((float)x * this._invWidth);
			float v = Mathf.Clamp01((float)y * this._invHeight);
			return this._text.GetPixelBilinear(u, v);
		}

		// Token: 0x04000DCD RID: 3533
		public int width;

		// Token: 0x04000DCE RID: 3534
		public int height;

		// Token: 0x04000DCF RID: 3535
		private Texture2D _text;

		// Token: 0x04000DD0 RID: 3536
		private float _scale;

		// Token: 0x04000DD1 RID: 3537
		private float _invWidth;

		// Token: 0x04000DD2 RID: 3538
		private float _invHeight;
	}
}
