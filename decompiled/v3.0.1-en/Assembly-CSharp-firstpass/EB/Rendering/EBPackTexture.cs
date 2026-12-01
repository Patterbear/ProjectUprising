using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x0200066F RID: 1647
	public class EBPackTexture
	{
		// Token: 0x06002DBA RID: 11706 RVA: 0x000BFFC4 File Offset: 0x000BE1C4
		public static EBPackTexture.PackTextureResults PackRectangles(int baseSize, EBPackTexture.PackRectData[] rects)
		{
			EBPackTexture.PackTextureResults packTextureResults = null;
			foreach (object obj in Enum.GetValues(typeof(MaxRectsBinPack.FreeRectChoiceHeuristic)))
			{
				MaxRectsBinPack.FreeRectChoiceHeuristic heuristic = (MaxRectsBinPack.FreeRectChoiceHeuristic)((int)obj);
				EBPackTexture.PackTextureResults packTextureResults2 = EBPackTexture.PackRectangles(baseSize, rects, heuristic);
				Debug.LogWarning(string.Concat(new object[]
				{
					"packing: ",
					packTextureResults2.size,
					" at ",
					packTextureResults2.efficiency,
					" using ",
					packTextureResults2.heuristic.ToString()
				}), new object[0]);
				if (packTextureResults == null)
				{
					packTextureResults = packTextureResults2;
				}
				else if (packTextureResults2.size < packTextureResults.size)
				{
					packTextureResults = packTextureResults2;
				}
				else if (packTextureResults2.size == packTextureResults.size && packTextureResults2.efficiency > packTextureResults.efficiency)
				{
					packTextureResults = packTextureResults2;
				}
			}
			Debug.Log(string.Concat(new object[]
			{
				"Best packing: ",
				packTextureResults.size,
				" at ",
				packTextureResults.efficiency,
				" using ",
				packTextureResults.heuristic.ToString()
			}), new object[0]);
			return packTextureResults;
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000C0148 File Offset: 0x000BE348
		public static EBPackTexture.PackTextureResults PackRectangles(int size, EBPackTexture.PackRectData[] rectData, MaxRectsBinPack.FreeRectChoiceHeuristic heuristic)
		{
			MaxRectsBinPack maxRectsBinPack = new MaxRectsBinPack(size, size, false);
			float num = 0f;
			for (int i = 0; i < rectData.Length; i++)
			{
				rectData[i].destRect = maxRectsBinPack.Insert((int)rectData[i].sourceRect.width, (int)rectData[i].sourceRect.height, heuristic);
				if (rectData[i].destRect.width == 0f || rectData[i].destRect.height == 0f)
				{
					return EBPackTexture.PackRectangles(size + 16, rectData, heuristic);
				}
				num += rectData[i].destRect.width * rectData[i].destRect.height;
			}
			return new EBPackTexture.PackTextureResults
			{
				heuristic = heuristic,
				size = size,
				efficiency = num / (float)(size * size)
			};
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000C021C File Offset: 0x000BE41C
		public static Texture2D Pack(int baseSize, EBPackTexture.PackRectData[] rectData, MaxRectsBinPack.FreeRectChoiceHeuristic heuristic)
		{
			MaxRectsBinPack maxRectsBinPack = new MaxRectsBinPack(baseSize, baseSize, false);
			for (int i = 0; i < rectData.Length; i++)
			{
				int num = (int)rectData[i].sourceRect.width;
				int num2 = (int)rectData[i].sourceRect.height;
				Rect destRect = maxRectsBinPack.Insert(num, num2, heuristic);
				if ((num != 0 && destRect.width == 0f) || (num2 != 0 && destRect.height == 0f))
				{
					return EBPackTexture.Pack(baseSize + 16, rectData, heuristic);
				}
				rectData[i].destRect = destRect;
			}
			Texture2D texture2D = new Texture2D(baseSize, baseSize, TextureFormat.RGBA32, true);
			texture2D.SetPixels(new Color[baseSize * baseSize]);
			for (int j = 0; j < rectData.Length; j++)
			{
				Rect sourceRect = rectData[j].sourceRect;
				Texture2D source = rectData[j].source;
				int x = (int)sourceRect.x;
				int y = (int)sourceRect.y;
				int blockWidth = (int)sourceRect.width;
				int blockHeight = (int)sourceRect.height;
				Color[] pixels = source.GetPixels(x, y, blockWidth, blockHeight);
				Rect destRect2 = rectData[j].destRect;
				texture2D.SetPixels((int)destRect2.x, (int)destRect2.y, (int)destRect2.width, (int)destRect2.height, pixels);
				EBPackTexture.PackRectData packRectData = rectData[j];
				packRectData.destRect.x = packRectData.destRect.x / (float)texture2D.width;
				EBPackTexture.PackRectData packRectData2 = rectData[j];
				packRectData2.destRect.y = packRectData2.destRect.y / (float)texture2D.height;
				EBPackTexture.PackRectData packRectData3 = rectData[j];
				packRectData3.destRect.width = packRectData3.destRect.width / (float)texture2D.width;
				EBPackTexture.PackRectData packRectData4 = rectData[j];
				packRectData4.destRect.height = packRectData4.destRect.height / (float)texture2D.height;
			}
			texture2D.Apply(true, false);
			return texture2D;
		}

		// Token: 0x02000670 RID: 1648
		public class PackTextureResults
		{
			// Token: 0x04001D4E RID: 7502
			public MaxRectsBinPack.FreeRectChoiceHeuristic heuristic;

			// Token: 0x04001D4F RID: 7503
			public int size;

			// Token: 0x04001D50 RID: 7504
			public float efficiency;
		}

		// Token: 0x02000671 RID: 1649
		public class PackRectData
		{
			// Token: 0x04001D51 RID: 7505
			public Texture2D source;

			// Token: 0x04001D52 RID: 7506
			public Rect sourceRect;

			// Token: 0x04001D53 RID: 7507
			public Rect destRect;
		}
	}
}
