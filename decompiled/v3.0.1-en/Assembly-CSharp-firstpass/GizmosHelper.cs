using System;
using UnityEngine;

// Token: 0x02000691 RID: 1681
public static class GizmosHelper
{
	// Token: 0x06002E4B RID: 11851 RVA: 0x000C4C04 File Offset: 0x000C2E04
	public static void DrawString(Vector3 position, string val)
	{
		GizmosHelper.DrawString(position, Vector3.one, val);
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x000C4C14 File Offset: 0x000C2E14
	public static void DrawString(Vector3 position, Vector3 scale, string val)
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < val.Length; i++)
		{
			switch (val[i])
			{
			case '0':
				GizmosHelper.DrawChar_0(position + zero, scale);
				break;
			case '1':
				GizmosHelper.DrawChar_1(position + zero, scale);
				break;
			case '2':
				GizmosHelper.DrawChar_2(position + zero, scale);
				break;
			case '3':
				GizmosHelper.DrawChar_3(position + zero, scale);
				break;
			case '4':
				GizmosHelper.DrawChar_4(position + zero, scale);
				break;
			case '5':
				GizmosHelper.DrawChar_5(position + zero, scale);
				break;
			case '6':
				GizmosHelper.DrawChar_6(position + zero, scale);
				break;
			case '7':
				GizmosHelper.DrawChar_7(position + zero, scale);
				break;
			case '8':
				GizmosHelper.DrawChar_8(position + zero, scale);
				break;
			case '9':
				GizmosHelper.DrawChar_9(position + zero, scale);
				break;
			}
			zero.x += 0.3f * scale.x;
		}
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x000C4D4C File Offset: 0x000C2F4C
	private static void DrawChar_0(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d1_2;
		array[2, 1] = GizmosHelper.d0_2;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d0_0;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x000C4DD4 File Offset: 0x000C2FD4
	private static void DrawChar_1(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_1;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x000C4E28 File Offset: 0x000C3028
	private static void DrawChar_2(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d0_1;
		array[3, 1] = GizmosHelper.d0_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x000C4ECC File Offset: 0x000C30CC
	private static void DrawChar_3(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[4, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		array[2, 0] = GizmosHelper.d0_1;
		array[2, 1] = GizmosHelper.d1_1;
		array[3, 0] = GizmosHelper.d0_2;
		array[3, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 4, scale);
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x000C4F54 File Offset: 0x000C3154
	private static void DrawChar_4(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[3, 2];
		array[0, 0] = GizmosHelper.d1_1;
		array[0, 1] = GizmosHelper.d0_1;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_0;
		array[2, 0] = GizmosHelper.d1_0;
		array[2, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 3, scale);
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x000C4FC4 File Offset: 0x000C31C4
	private static void DrawChar_5(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[5, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 5, scale);
	}

	// Token: 0x06002E53 RID: 11859 RVA: 0x000C5068 File Offset: 0x000C3268
	private static void DrawChar_6(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_0;
		array[1, 1] = GizmosHelper.d0_1;
		array[2, 0] = GizmosHelper.d1_1;
		array[2, 1] = GizmosHelper.d0_1;
		array[3, 0] = GizmosHelper.d1_1;
		array[3, 1] = GizmosHelper.d1_2;
		array[4, 0] = GizmosHelper.d0_2;
		array[4, 1] = GizmosHelper.d1_2;
		array[5, 0] = GizmosHelper.d0_2;
		array[5, 1] = GizmosHelper.d0_1;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x000C5124 File Offset: 0x000C3324
	private static void DrawChar_7(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[2, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d1_0;
		array[1, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 2, scale);
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x000C5178 File Offset: 0x000C3378
	private static void DrawChar_8(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[7, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d0_1;
		array[5, 1] = GizmosHelper.d0_2;
		array[6, 0] = GizmosHelper.d1_1;
		array[6, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 7, scale);
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x000C5250 File Offset: 0x000C3450
	private static void DrawChar_9(Vector3 position, Vector3 scale)
	{
		Vector3[,] array = new Vector3[6, 2];
		array[0, 0] = GizmosHelper.d0_0;
		array[0, 1] = GizmosHelper.d1_0;
		array[1, 0] = GizmosHelper.d0_1;
		array[1, 1] = GizmosHelper.d1_1;
		array[2, 0] = GizmosHelper.d0_2;
		array[2, 1] = GizmosHelper.d1_2;
		array[3, 0] = GizmosHelper.d0_0;
		array[3, 1] = GizmosHelper.d0_1;
		array[4, 0] = GizmosHelper.d1_0;
		array[4, 1] = GizmosHelper.d1_1;
		array[5, 0] = GizmosHelper.d1_1;
		array[5, 1] = GizmosHelper.d1_2;
		GizmosHelper.DrawChar(position, ref array, 6, scale);
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x000C530C File Offset: 0x000C350C
	private static void DrawChar(Vector3 position, ref Vector3[,] points, int cols, Vector3 scale)
	{
		for (int i = 0; i < cols; i++)
		{
			points[i, 0].Scale(scale);
			points[i, 1].Scale(scale);
			Gizmos.DrawLine(position + points[i, 0] * 0.025f, position + points[i, 1] * 0.025f);
		}
	}

	// Token: 0x04001DB7 RID: 7607
	private static Vector3 d0_0 = new Vector3(-5f, 5f, 0f);

	// Token: 0x04001DB8 RID: 7608
	private static Vector3 d1_0 = new Vector3(5f, 5f, 0f);

	// Token: 0x04001DB9 RID: 7609
	private static Vector3 d0_1 = new Vector3(-5f, 0f, 0f);

	// Token: 0x04001DBA RID: 7610
	private static Vector3 d1_1 = new Vector3(5f, 0f, 0f);

	// Token: 0x04001DBB RID: 7611
	private static Vector3 d0_2 = new Vector3(-5f, -5f, 0f);

	// Token: 0x04001DBC RID: 7612
	private static Vector3 d1_2 = new Vector3(5f, -5f, 0f);
}
