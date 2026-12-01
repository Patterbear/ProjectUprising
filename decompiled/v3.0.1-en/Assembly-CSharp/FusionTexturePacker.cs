using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200070B RID: 1803
public static class FusionTexturePacker
{
	// Token: 0x06003560 RID: 13664 RVA: 0x0012B9B8 File Offset: 0x00129BB8
	private static void setReadWriteFlag(Texture2D tx, bool isReadable)
	{
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x0012B9BC File Offset: 0x00129BBC
	private static void undoImportChanges()
	{
	}

	// Token: 0x06003562 RID: 13666 RVA: 0x0012B9C0 File Offset: 0x00129BC0
	public static Rect[] PackTexturesFusion(this Texture2D atlasTexture, Texture2D[] textures, int padding, int maxAtlasSize, ProgressUpdateDelegate updateDelegate, out bool status, string atlasType, string relativeAtlasPath)
	{
		FusionTexturePacker._continueShrink = false;
		FusionTexturePacker._continueResizeAtlas = false;
		if (textures.Length < 1)
		{
			DebugSystem.LogError("Attempting to pack textures, but input texture array is blank");
			status = false;
			return null;
		}
		FusionTexturePacker._padding = padding;
		updateDelegate("Fixing incorrect import settings", 0f);
		int[] array = new int[textures.Length];
		List<int> list = new List<int>();
		for (int i = 0; i < textures.Length; i++)
		{
			updateDelegate("Fixing incorrect import settings", (float)i / (float)textures.Length);
			FusionTexturePacker.setReadWriteFlag(textures[i], true);
			if (i == 0)
			{
				list.Add(i);
			}
			else
			{
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (textures[i].width > textures[list[j]].width)
					{
						flag = true;
						list.Insert(j, i);
						break;
					}
				}
				if (!flag)
				{
					list.Add(i);
				}
			}
		}
		array = list.ToArray();
		FusionTexturePacker._freeRectangles = new List<Rect>();
		FusionTexturePacker._usedRectangles = new List<Rect>();
		FusionTexturePacker.outRects = new Rect[textures.Length];
		FusionTexturePacker._currentAtlas = null;
		int[] array2 = new int[]
		{
			16,
			32,
			64,
			128,
			256,
			512,
			1024,
			2048,
			4096
		};
		int num = -1;
		int num2 = 0;
		Texture2D[] array3 = new Texture2D[textures.Length];
		textures.CopyTo(array3, 0);
		foreach (Texture2D texture2D in textures)
		{
			num2 += texture2D.width * texture2D.height;
		}
		for (int l = 0; l < array2.Length; l++)
		{
			if (array2[l] * array2[l] > num2 && array2[l] <= maxAtlasSize)
			{
				num = l;
				break;
			}
		}
		if (num == -1)
		{
			for (int m = 0; m < array2.Length; m++)
			{
				if (array2[m] == maxAtlasSize)
				{
					num = m;
					break;
				}
			}
		}
		if (num == -1)
		{
			Debug.LogError(textures[0].name);
			Debug.LogError("FusionTexturePacker: Unable to build atlas. Can't determine correct atlas size.");
			status = false;
			return null;
		}
		atlasTexture.Resize(array2[num], array2[num]);
		atlasTexture.Apply();
		FusionTexturePacker._currentAtlas = atlasTexture;
		Rect item = new Rect(0f, 0f, (float)atlasTexture.width, (float)atlasTexture.height);
		updateDelegate("Resizing Textures", 0f);
		FusionTexturePacker._freeRectangles.Add(item);
		for (int n = 0; n < array.Length; n++)
		{
			updateDelegate(string.Concat(new object[]
			{
				"Packing Texture Rectangles ",
				n,
				" of ",
				array.Length
			}), (float)n / (float)array.Length);
			int num3 = array[n];
			bool flag2;
			Rect rect = FusionTexturePacker.Insert(new Rect(0f, 0f, (float)array3[num3].width, (float)array3[num3].height), out flag2);
			if (!flag2)
			{
				if (!FusionTexturePacker._continueShrink && !FusionTexturePacker._continueResizeAtlas)
				{
					FusionTexturePacker._continueShrink = true;
				}
				if (FusionTexturePacker._continueShrink)
				{
					if (array2[num] < maxAtlasSize)
					{
						num++;
						atlasTexture.Resize(array2[num], array2[num]);
						atlasTexture.SetPixels(new Color[atlasTexture.width * atlasTexture.height]);
						atlasTexture.Apply();
						FusionTexturePacker._currentAtlas = atlasTexture;
						FusionTexturePacker._freeRectangles.Clear();
						FusionTexturePacker._usedRectangles.Clear();
						item = new Rect(0f, 0f, (float)FusionTexturePacker._currentAtlas.width, (float)FusionTexturePacker._currentAtlas.height);
						FusionTexturePacker._freeRectangles.Add(item);
						n = 0;
					}
					else
					{
						TextureScale.Bilinear(array3[num3], array3[num3].width / 2, array3[num3].height / 2);
						n--;
					}
				}
				else
				{
					if (atlasTexture.height > maxAtlasSize)
					{
						Debug.Log("Halving the texture size");
						foreach (int num5 in array)
						{
							if (array3[num5].width >= 16 && array3[num5].height >= 16)
							{
								TextureScale.Bilinear(array3[num5], Mathf.Max(1, array3[num5].width / 2), Mathf.Max(1, array3[num5].height / 2));
							}
						}
					}
					else
					{
						atlasTexture.Resize(atlasTexture.width, atlasTexture.height * 2);
						atlasTexture.Apply();
						FusionTexturePacker._currentAtlas = atlasTexture;
					}
					item = new Rect(0f, 0f, (float)atlasTexture.width, (float)atlasTexture.height);
					FusionTexturePacker._freeRectangles.Clear();
					FusionTexturePacker._usedRectangles.Clear();
					FusionTexturePacker._freeRectangles.Add(item);
					n = -1;
				}
			}
			else
			{
				FusionTexturePacker.outRects[num3] = rect;
			}
		}
		Color color = new Color(0.5f, 0.5f, 0.5f, 1f);
		Color[] array4 = new Color[atlasTexture.width * atlasTexture.height];
		for (int num6 = 0; num6 < array4.Length; num6++)
		{
			array4[num6] = color;
		}
		atlasTexture.SetPixels(array4);
		for (int num7 = 0; num7 < array.Length; num7++)
		{
			updateDelegate(string.Concat(new object[]
			{
				"Writing Atlas Texture ",
				num7,
				" of ",
				array.Length
			}), (float)num7 / (float)array.Length);
			Texture2D texture2D2 = array3[array[num7]];
			TextureScale.Bilinear(texture2D2, texture2D2.width - padding * 2, texture2D2.height - padding * 2);
			Color[] pixels = texture2D2.GetPixels();
			Rect rect2 = FusionTexturePacker.outRects[array[num7]];
			FusionTexturePacker.DrawTexturePadding(rect2, texture2D2, atlasTexture, padding);
			if (rect2.width > 0f && rect2.height > 0f)
			{
				atlasTexture.SetPixels((int)(rect2.x + (float)padding), (int)(rect2.y + (float)padding), (int)(rect2.width - (float)(padding * 2)), (int)(rect2.height - (float)(padding * 2)), pixels);
				rect2.x += (float)padding;
				rect2.y += (float)padding;
				rect2.width -= (float)(padding * 2);
				rect2.height -= (float)(padding * 2);
				rect2.x /= (float)atlasTexture.width;
				rect2.y /= (float)atlasTexture.height;
				rect2.width /= (float)atlasTexture.width;
				rect2.height /= (float)atlasTexture.height;
				FusionTexturePacker.outRects[array[num7]] = rect2;
			}
		}
		status = true;
		atlasTexture.Apply();
		updateDelegate("Undoing import setting changes", 1f);
		FusionTexturePacker.undoImportChanges();
		return FusionTexturePacker.outRects;
	}

	// Token: 0x06003563 RID: 13667 RVA: 0x0012C0EC File Offset: 0x0012A2EC
	public static void DrawTexturePadding(Rect r, Texture2D t, Texture2D atlasTexture, int padding)
	{
		int num = 0;
		while ((float)num < r.width)
		{
			Color pixel = new Color(0.5f, 0.5f, 0.5f, 1f);
			int num2 = 0;
			while ((float)num2 < r.height)
			{
				if (num2 < padding)
				{
					pixel = t.GetPixel(Mathf.Max(0, num - padding), 0);
				}
				else if (num2 >= t.height + padding)
				{
					pixel = t.GetPixel(Mathf.Max(0, num - padding), t.height - 1);
				}
				else if (num < padding)
				{
					pixel = t.GetPixel(0, num2 - padding);
				}
				else if ((float)num >= r.width + (float)padding)
				{
					pixel = t.GetPixel(t.width - 1, num2 - padding);
				}
				atlasTexture.SetPixel((int)r.x + num, (int)r.y + num2, pixel);
				num2++;
			}
			num++;
		}
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x0012C1E4 File Offset: 0x0012A3E4
	private static Rect PadRect(Rect unpaddedRect, int padding)
	{
		return new Rect(unpaddedRect.x, unpaddedRect.y, unpaddedRect.width + (float)(padding * 2), unpaddedRect.height + (float)(padding * 2));
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x0012C21C File Offset: 0x0012A41C
	private static Rect GetUnpaddedInnerRect(Rect paddedRect, int padding)
	{
		return new Rect(paddedRect.x + (float)padding, paddedRect.y + (float)padding, paddedRect.width - (float)(padding * 2), paddedRect.height - (float)(padding * 2));
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x0012C25C File Offset: 0x0012A45C
	private static Rect Insert(Rect texRect, out bool status)
	{
		Rect rect = FusionTexturePacker.FindPositionForNewNodeContactPoint((int)texRect.width, (int)texRect.height, out status);
		if (!status)
		{
			return rect;
		}
		int count = FusionTexturePacker._freeRectangles.Count;
		for (int i = 0; i < count; i++)
		{
			if (FusionTexturePacker.SplitFreeRect(FusionTexturePacker._freeRectangles[i], ref rect))
			{
				FusionTexturePacker._freeRectangles.RemoveAt(i--);
				count = FusionTexturePacker._freeRectangles.Count;
			}
		}
		FusionTexturePacker.RemoveInvalidFreeRects();
		FusionTexturePacker._usedRectangles.Add(rect);
		return rect;
	}

	// Token: 0x06003567 RID: 13671 RVA: 0x0012C2E8 File Offset: 0x0012A4E8
	private static Rect FindPositionForNewNodeBottomLeft(int width, int height, ref int bestY, ref int bestX, out bool success)
	{
		Rect result = default(Rect);
		bestY = int.MaxValue;
		for (int i = 0; i < FusionTexturePacker._freeRectangles.Count; i++)
		{
			if (FusionTexturePacker._freeRectangles[i].width >= (float)width && FusionTexturePacker._freeRectangles[i].height >= (float)height)
			{
				int num = (int)FusionTexturePacker._freeRectangles[i].y + height;
				if (num < bestY || (num == bestY && FusionTexturePacker._freeRectangles[i].x < (float)bestX))
				{
					result.x = FusionTexturePacker._freeRectangles[i].x;
					result.y = FusionTexturePacker._freeRectangles[i].y;
					result.width = (float)width;
					result.height = (float)height;
					bestY = num;
					bestX = (int)FusionTexturePacker._freeRectangles[i].x;
				}
			}
		}
		success = (bestY != int.MaxValue);
		return result;
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x0012C40C File Offset: 0x0012A60C
	private static Rect FindPositionForNewNodeContactPoint(int width, int height, out bool foundValidPosition)
	{
		if (width < 1 || height < 1)
		{
			Debug.Log("Attempting to find position for rect with 0 width or height");
		}
		Rect result = default(Rect);
		int num = -1;
		for (int i = 0; i < FusionTexturePacker._freeRectangles.Count; i++)
		{
			if (FusionTexturePacker._freeRectangles[i].width >= (float)width && FusionTexturePacker._freeRectangles[i].height >= (float)height)
			{
				int num2 = FusionTexturePacker.ScoreCandidateRect((int)FusionTexturePacker._freeRectangles[i].x, (int)FusionTexturePacker._freeRectangles[i].y, width, height);
				if (num2 > num)
				{
					result.x = (float)((int)FusionTexturePacker._freeRectangles[i].x);
					result.y = (float)((int)FusionTexturePacker._freeRectangles[i].y);
					result.width = (float)width;
					result.height = (float)height;
					num = num2;
				}
			}
		}
		foundValidPosition = (num != -1);
		return result;
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x0012C520 File Offset: 0x0012A720
	private static bool PointInFreeRect(int x, int y)
	{
		bool result = true;
		foreach (Rect rect in FusionTexturePacker._usedRectangles)
		{
			if (rect.Contains(new Vector2((float)x, (float)y)))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	// Token: 0x0600356A RID: 13674 RVA: 0x0012C5A0 File Offset: 0x0012A7A0
	private static bool ColorsAreEqual(Color a, Color b)
	{
		return (int)(a.r * 100f) == (int)(b.r * 100f) && (int)(a.g * 100f) == (int)(b.g * 100f) && (int)(a.b * 100f) == (int)(b.b * 100f) && (int)(a.a * 100f) == (int)(b.a * 100f);
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x0012C634 File Offset: 0x0012A834
	public static void InterpBlankPixels(ref Texture2D atlasTexture, Color blankPixelColor, List<Rect> usedRectsExternal = null)
	{
		if (usedRectsExternal != null)
		{
			FusionTexturePacker._usedRectangles = usedRectsExternal;
		}
		bool flag = true;
		Texture2D texture2D = new Texture2D(atlasTexture.width, atlasTexture.height);
		texture2D.SetPixels(atlasTexture.GetPixels());
		if (flag)
		{
			atlasTexture.Apply();
			for (int i = 0; i < texture2D.width; i++)
			{
				for (int j = 0; j < texture2D.height; j++)
				{
					Color pixel = atlasTexture.GetPixel(i, j);
					if (FusionTexturePacker.ColorsAreEqual(pixel, blankPixelColor))
					{
						if (FusionTexturePacker.PointInFreeRect(i, j))
						{
							List<KeyValuePair<int, Color>> list = new List<KeyValuePair<int, Color>>();
							int num = i;
							while (++num < atlasTexture.width)
							{
								Color pixel2 = atlasTexture.GetPixel(num, j);
								if (!FusionTexturePacker.ColorsAreEqual(pixel2, blankPixelColor))
								{
									list.Add(new KeyValuePair<int, Color>(num - i, pixel2));
									break;
								}
							}
							int num2 = j;
							while (++num2 < atlasTexture.height)
							{
								Color pixel3 = atlasTexture.GetPixel(i, num2);
								if (!FusionTexturePacker.ColorsAreEqual(pixel3, blankPixelColor))
								{
									list.Add(new KeyValuePair<int, Color>(num2 - j, pixel3));
									break;
								}
							}
							int num3 = i;
							while (--num3 > -1)
							{
								Color pixel4 = atlasTexture.GetPixel(num3, j);
								if (!FusionTexturePacker.ColorsAreEqual(pixel4, blankPixelColor))
								{
									list.Add(new KeyValuePair<int, Color>(i - num3, pixel4));
									break;
								}
							}
							int num4 = j;
							while (--num4 > -1)
							{
								Color pixel5 = atlasTexture.GetPixel(i, num4);
								if (!FusionTexturePacker.ColorsAreEqual(pixel5, blankPixelColor))
								{
									list.Add(new KeyValuePair<int, Color>(j - num4, pixel5));
									break;
								}
							}
							if (list.Count != 0)
							{
								if (list.Count == 1)
								{
									texture2D.SetPixel(i, j, list[0].Value);
								}
								else
								{
									int[] array = new int[list.Count];
									for (int k = 0; k < array.Length; k++)
									{
										array[k] = list[k].Key;
									}
									Color color = blankPixelColor;
									int num5 = atlasTexture.width;
									for (int l = 0; l < array.Length; l++)
									{
										if (array[l] <= num5)
										{
											color = list[l].Value;
											num5 = array[l];
										}
									}
									color.a = 1f;
									texture2D.SetPixel(i, j, color);
								}
							}
						}
					}
				}
			}
		}
		texture2D.Apply();
		atlasTexture.SetPixels(texture2D.GetPixels());
		atlasTexture.Apply();
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x0012C904 File Offset: 0x0012AB04
	private static int EdgeOverlapLength(int edge1Start, int edge1End, int edge2Start, int edge2End)
	{
		if (edge1End < edge2Start || edge2End < edge1Start)
		{
			return 0;
		}
		return Mathf.Min(edge1End, edge2End) - Mathf.Max(edge1Start, edge2Start);
	}

	// Token: 0x0600356D RID: 13677 RVA: 0x0012C928 File Offset: 0x0012AB28
	private static int ScoreCandidateRect(int x, int y, int width, int height)
	{
		int num = 0;
		if (x == FusionTexturePacker._padding || x + width == FusionTexturePacker._currentAtlas.width - FusionTexturePacker._padding)
		{
		}
		if (y == FusionTexturePacker._padding)
		{
			num += width;
		}
		for (int i = 0; i < FusionTexturePacker._usedRectangles.Count; i++)
		{
			if (FusionTexturePacker._usedRectangles[i].x == (float)(x + width) || FusionTexturePacker._usedRectangles[i].x + FusionTexturePacker._usedRectangles[i].width == (float)x)
			{
				num += FusionTexturePacker.EdgeOverlapLength((int)FusionTexturePacker._usedRectangles[i].y, (int)FusionTexturePacker._usedRectangles[i].y + (int)FusionTexturePacker._usedRectangles[i].height, y, y + height) * 2;
			}
			if (FusionTexturePacker._usedRectangles[i].y == (float)(y + height) || FusionTexturePacker._usedRectangles[i].y + FusionTexturePacker._usedRectangles[i].height == (float)y)
			{
				num += FusionTexturePacker.EdgeOverlapLength((int)FusionTexturePacker._usedRectangles[i].x, (int)FusionTexturePacker._usedRectangles[i].x + (int)FusionTexturePacker._usedRectangles[i].width, x, x + width) * 2;
			}
		}
		return num;
	}

	// Token: 0x0600356E RID: 13678 RVA: 0x0012CABC File Offset: 0x0012ACBC
	private static bool SplitFreeRect(Rect freeRect, ref Rect usedRect)
	{
		if (usedRect.x >= freeRect.x + freeRect.width || usedRect.x + usedRect.width <= freeRect.x || usedRect.y >= freeRect.y + freeRect.height || usedRect.y + usedRect.height <= freeRect.y)
		{
			return false;
		}
		if (usedRect.x < freeRect.x + freeRect.width && usedRect.x + usedRect.width > freeRect.x)
		{
			if (usedRect.y > freeRect.y && usedRect.y < freeRect.y + freeRect.height)
			{
				Rect item = freeRect;
				item.height = usedRect.y - item.y;
				FusionTexturePacker._freeRectangles.Add(item);
			}
			if (usedRect.y + usedRect.height < freeRect.y + freeRect.height)
			{
				Rect item2 = freeRect;
				item2.y = usedRect.y + usedRect.height;
				item2.height = freeRect.y + freeRect.height - (usedRect.y + usedRect.height);
				FusionTexturePacker._freeRectangles.Add(item2);
			}
		}
		if (usedRect.y < freeRect.y + freeRect.height && usedRect.y + usedRect.height > freeRect.y)
		{
			if (usedRect.x > freeRect.x && usedRect.x < freeRect.x + freeRect.width)
			{
				Rect item3 = freeRect;
				item3.width = usedRect.x - item3.x;
				FusionTexturePacker._freeRectangles.Add(item3);
			}
			if (usedRect.x + usedRect.width < freeRect.x + freeRect.width)
			{
				Rect item4 = freeRect;
				item4.x = usedRect.x + usedRect.width;
				item4.width = freeRect.x + freeRect.width - (usedRect.x + usedRect.width);
				FusionTexturePacker._freeRectangles.Add(item4);
			}
		}
		return true;
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x0012CD00 File Offset: 0x0012AF00
	private static void RemoveInvalidFreeRects()
	{
		for (int i = 0; i < FusionTexturePacker._freeRectangles.Count; i++)
		{
			for (int j = i + 1; j < FusionTexturePacker._freeRectangles.Count; j++)
			{
				if (FusionTexturePacker.IsContainedIn(FusionTexturePacker._freeRectangles[i], FusionTexturePacker._freeRectangles[j]))
				{
					FusionTexturePacker._freeRectangles.RemoveAt(i--);
					break;
				}
				if (FusionTexturePacker.IsContainedIn(FusionTexturePacker._freeRectangles[j], FusionTexturePacker._freeRectangles[i]))
				{
					FusionTexturePacker._freeRectangles.RemoveAt(j--);
				}
			}
		}
	}

	// Token: 0x06003570 RID: 13680 RVA: 0x0012CDA8 File Offset: 0x0012AFA8
	private static bool IsContainedIn(Rect a, Rect b)
	{
		return a.x >= b.x && a.y >= b.y && a.x + a.width <= b.x + b.width && a.y + a.height <= b.y + b.height;
	}

	// Token: 0x04003D75 RID: 15733
	private static List<Rect> _freeRectangles;

	// Token: 0x04003D76 RID: 15734
	private static List<Rect> _usedRectangles;

	// Token: 0x04003D77 RID: 15735
	private static Texture2D _currentAtlas;

	// Token: 0x04003D78 RID: 15736
	private static bool _continueShrink;

	// Token: 0x04003D79 RID: 15737
	private static bool _continueResizeAtlas;

	// Token: 0x04003D7A RID: 15738
	private static int _padding;

	// Token: 0x04003D7B RID: 15739
	private static Rect[] outRects;
}
