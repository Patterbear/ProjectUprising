using System;
using UnityEngine;

namespace Pathfinding.Voxels
{
	// Token: 0x02000091 RID: 145
	public class Utility
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x0003702C File Offset: 0x0003522C
		public static Color GetColor(int i)
		{
			while (i >= Utility.colors.Length)
			{
				i -= Utility.colors.Length;
			}
			while (i < 0)
			{
				i += Utility.colors.Length;
			}
			return Utility.colors[i];
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00037080 File Offset: 0x00035280
		public static int Bit(int a, int b)
		{
			return (a & 1 << b) >> b;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00037090 File Offset: 0x00035290
		public static Color IntToColor(int i, float a)
		{
			int num = Utility.Bit(i, 1) + Utility.Bit(i, 3) * 2 + 1;
			int num2 = Utility.Bit(i, 2) + Utility.Bit(i, 4) * 2 + 1;
			int num3 = Utility.Bit(i, 0) + Utility.Bit(i, 5) * 2 + 1;
			return new Color((float)num * 0.25f, (float)num2 * 0.25f, (float)num3 * 0.25f, a);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000370F8 File Offset: 0x000352F8
		public static float TriangleArea2(Vector3 a, Vector3 b, Vector3 c)
		{
			return Mathf.Abs(a.x * b.z + b.x * c.z + c.x * a.z - a.x * c.z - c.x * b.z - b.x * a.z);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0003716C File Offset: 0x0003536C
		public static float TriangleArea(Vector3 a, Vector3 b, Vector3 c)
		{
			return (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x000371B8 File Offset: 0x000353B8
		public static float Min(float a, float b, float c)
		{
			a = ((a >= b) ? b : a);
			return (a >= c) ? c : a;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x000371D8 File Offset: 0x000353D8
		public static float Max(float a, float b, float c)
		{
			a = ((a <= b) ? b : a);
			return (a <= c) ? c : a;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000371F8 File Offset: 0x000353F8
		public static int Max(int a, int b, int c, int d)
		{
			a = ((a <= b) ? b : a);
			a = ((a <= c) ? c : a);
			return (a <= d) ? d : a;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00037234 File Offset: 0x00035434
		public static int Min(int a, int b, int c, int d)
		{
			a = ((a >= b) ? b : a);
			a = ((a >= c) ? c : a);
			return (a >= d) ? d : a;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00037270 File Offset: 0x00035470
		public static float Max(float a, float b, float c, float d)
		{
			a = ((a <= b) ? b : a);
			a = ((a <= c) ? c : a);
			return (a <= d) ? d : a;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000372AC File Offset: 0x000354AC
		public static float Min(float a, float b, float c, float d)
		{
			a = ((a >= b) ? b : a);
			a = ((a >= c) ? c : a);
			return (a >= d) ? d : a;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000372E8 File Offset: 0x000354E8
		public static string ToMillis(float v)
		{
			return (v * 1000f).ToString("0");
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0003730C File Offset: 0x0003550C
		public static void StartTimer()
		{
			Utility.lastStartTime = Time.realtimeSinceStartup;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00037318 File Offset: 0x00035518
		public static void EndTimer(string label)
		{
			Debug.Log(label + ", process took " + Utility.ToMillis(Time.realtimeSinceStartup - Utility.lastStartTime) + "ms to complete");
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00037340 File Offset: 0x00035540
		public static void StartTimerAdditive(bool reset)
		{
			if (reset)
			{
				Utility.additiveTimer = 0f;
			}
			Utility.lastAdditiveTimerStart = Time.realtimeSinceStartup;
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0003735C File Offset: 0x0003555C
		public static void EndTimerAdditive(string label, bool log)
		{
			Utility.additiveTimer += Time.realtimeSinceStartup - Utility.lastAdditiveTimerStart;
			if (log)
			{
				Debug.Log(label + ", process took " + Utility.ToMillis(Utility.additiveTimer) + "ms to complete");
			}
			Utility.lastAdditiveTimerStart = Time.realtimeSinceStartup;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x000373B0 File Offset: 0x000355B0
		public static void CopyVector(float[] a, int i, Vector3 v)
		{
			a[i] = v.x;
			a[i + 1] = v.y;
			a[i + 2] = v.z;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x000373E0 File Offset: 0x000355E0
		public static int ClipPoly(float[] vIn, int n, float[] vOut, float pnx, float pnz, float pd)
		{
			float[] array = Utility.clipPolygonCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = pnx * vIn[i * 3] + pnz * vIn[i * 3 + 2] + pd;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0f;
				bool flag2 = array[j] >= 0f;
				if (flag != flag2)
				{
					float num3 = array[num2] / (array[num2] - array[j]);
					vOut[num * 3] = vIn[num2 * 3] + (vIn[j * 3] - vIn[num2 * 3]) * num3;
					vOut[num * 3 + 1] = vIn[num2 * 3 + 1] + (vIn[j * 3 + 1] - vIn[num2 * 3 + 1]) * num3;
					vOut[num * 3 + 2] = vIn[num2 * 3 + 2] + (vIn[j * 3 + 2] - vIn[num2 * 3 + 2]) * num3;
					num++;
				}
				if (flag2)
				{
					vOut[num * 3] = vIn[j * 3];
					vOut[num * 3 + 1] = vIn[j * 3 + 1];
					vOut[num * 3 + 2] = vIn[j * 3 + 2];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00037508 File Offset: 0x00035708
		public static int ClipPolygon(float[] vIn, int n, float[] vOut, float multi, float offset, int axis)
		{
			float[] array = Utility.clipPolygonCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = multi * vIn[i * 3 + axis] + offset;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0f;
				bool flag2 = array[j] >= 0f;
				if (flag != flag2)
				{
					int num3 = num * 3;
					int num4 = j * 3;
					int num5 = num2 * 3;
					float num6 = array[num2] / (array[num2] - array[j]);
					vOut[num3] = vIn[num5] + (vIn[num4] - vIn[num5]) * num6;
					vOut[num3 + 1] = vIn[num5 + 1] + (vIn[num4 + 1] - vIn[num5 + 1]) * num6;
					vOut[num3 + 2] = vIn[num5 + 2] + (vIn[num4 + 2] - vIn[num5 + 2]) * num6;
					num++;
				}
				if (flag2)
				{
					int num7 = num * 3;
					int num8 = j * 3;
					vOut[num7] = vIn[num8];
					vOut[num7 + 1] = vIn[num8 + 1];
					vOut[num7 + 2] = vIn[num8 + 2];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0003762C File Offset: 0x0003582C
		public static int ClipPolygonY(float[] vIn, int n, float[] vOut, float multi, float offset, int axis)
		{
			float[] array = Utility.clipPolygonCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = multi * vIn[i * 3 + axis] + offset;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0f;
				bool flag2 = array[j] >= 0f;
				if (flag != flag2)
				{
					vOut[num * 3 + 1] = vIn[num2 * 3 + 1] + (vIn[j * 3 + 1] - vIn[num2 * 3 + 1]) * (array[num2] / (array[num2] - array[j]));
					num++;
				}
				if (flag2)
				{
					vOut[num * 3 + 1] = vIn[j * 3 + 1];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000376F4 File Offset: 0x000358F4
		public static int ClipPolygon(Vector3[] vIn, int n, Vector3[] vOut, float multi, float offset, int axis)
		{
			float[] array = Utility.clipPolygonCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = multi * vIn[i][axis] + offset;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0f;
				bool flag2 = array[j] >= 0f;
				if (flag != flag2)
				{
					float d = array[num2] / (array[num2] - array[j]);
					vOut[num] = vIn[num2] + (vIn[j] - vIn[num2]) * d;
					num++;
				}
				if (flag2)
				{
					vOut[num] = vIn[j];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x000377F0 File Offset: 0x000359F0
		public static int ClipPolygon(Int3[] vIn, int n, Int3[] vOut, int multi, int offset, int axis)
		{
			int[] array = Utility.clipPolygonIntCache;
			for (int i = 0; i < n; i++)
			{
				array[i] = multi * vIn[i][axis] + offset;
			}
			int num = 0;
			int j = 0;
			int num2 = n - 1;
			while (j < n)
			{
				bool flag = array[num2] >= 0;
				bool flag2 = array[j] >= 0;
				if (flag != flag2)
				{
					double rhs = (double)array[num2] / (double)(array[num2] - array[j]);
					vOut[num] = vIn[num2] + (vIn[j] - vIn[num2]) * rhs;
					num++;
				}
				if (flag2)
				{
					vOut[num] = vIn[j];
					num++;
				}
				num2 = j;
				j++;
			}
			return num;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000378E4 File Offset: 0x00035AE4
		public static bool IntersectXAxis(out Vector3 intersection, Vector3 start1, Vector3 dir1, float x)
		{
			float x2 = dir1.x;
			if (x2 == 0f)
			{
				intersection = Vector3.zero;
				return false;
			}
			float num = x - start1.x;
			float num2 = num / x2;
			num2 = Mathf.Clamp01(num2);
			intersection = start1 + dir1 * num2;
			return true;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0003793C File Offset: 0x00035B3C
		public static bool IntersectZAxis(out Vector3 intersection, Vector3 start1, Vector3 dir1, float z)
		{
			float num = -dir1.z;
			if (num == 0f)
			{
				intersection = Vector3.zero;
				return false;
			}
			float num2 = start1.z - z;
			float num3 = num2 / num;
			num3 = Mathf.Clamp01(num3);
			intersection = start1 + dir1 * num3;
			return true;
		}

		// Token: 0x0400044B RID: 1099
		public static Color[] colors = new Color[]
		{
			Color.green,
			Color.blue,
			Color.red,
			Color.yellow,
			Color.cyan,
			Color.white,
			Color.black
		};

		// Token: 0x0400044C RID: 1100
		public static float lastStartTime;

		// Token: 0x0400044D RID: 1101
		public static float lastAdditiveTimerStart;

		// Token: 0x0400044E RID: 1102
		public static float additiveTimer;

		// Token: 0x0400044F RID: 1103
		private static float[] clipPolygonCache = new float[21];

		// Token: 0x04000450 RID: 1104
		private static int[] clipPolygonIntCache = new int[21];
	}
}
