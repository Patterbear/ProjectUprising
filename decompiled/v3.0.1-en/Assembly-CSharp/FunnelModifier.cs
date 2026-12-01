using System;
using System.Collections.Generic;
using Pathfinding;
using Pathfinding.Util;
using UnityEngine;

// Token: 0x020000A0 RID: 160
[AddComponentMenu("Pathfinding/Modifiers/Funnel")]
[Serializable]
public class FunnelModifier : MonoModifier
{
	// Token: 0x17000098 RID: 152
	// (get) Token: 0x0600061B RID: 1563 RVA: 0x0003AA34 File Offset: 0x00038C34
	public override ModifierData input
	{
		get
		{
			return ModifierData.StrictVectorPath;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x0600061C RID: 1564 RVA: 0x0003AA38 File Offset: 0x00038C38
	public override ModifierData output
	{
		get
		{
			return ModifierData.VectorPath;
		}
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0003AA3C File Offset: 0x00038C3C
	public override void Apply(Path p, ModifierData source)
	{
		List<GraphNode> path = p.path;
		List<Vector3> vectorPath = p.vectorPath;
		if (path == null || path.Count == 0 || vectorPath == null || vectorPath.Count != path.Count)
		{
			return;
		}
		List<Vector3> list = ListPool<Vector3>.Claim();
		List<Vector3> list2 = ListPool<Vector3>.Claim(path.Count + 1);
		List<Vector3> list3 = ListPool<Vector3>.Claim(path.Count + 1);
		list2.Add(vectorPath[0]);
		list3.Add(vectorPath[0]);
		for (int i = 0; i < path.Count - 1; i++)
		{
			bool portal = path[i].GetPortal(path[i + 1], list2, list3, false);
			bool flag = false;
			if (!portal && !flag)
			{
				list2.Add((Vector3)path[i].position);
				list3.Add((Vector3)path[i].position);
				list2.Add((Vector3)path[i + 1].position);
				list3.Add((Vector3)path[i + 1].position);
			}
		}
		list2.Add(vectorPath[vectorPath.Count - 1]);
		list3.Add(vectorPath[vectorPath.Count - 1]);
		if (!this.RunFunnel(list2, list3, list))
		{
			list.Add(vectorPath[0]);
			list.Add(vectorPath[vectorPath.Count - 1]);
		}
		if (this.obstaclePadding != 0f)
		{
			this.PadFunnelPath(ref list, ref path, p);
		}
		ListPool<Vector3>.Release(p.vectorPath);
		p.vectorPath = list;
		ListPool<Vector3>.Release(list2);
		ListPool<Vector3>.Release(list3);
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0003AC04 File Offset: 0x00038E04
	public bool RunFunnel(List<Vector3> left, List<Vector3> right, List<Vector3> funnelPath)
	{
		if (left == null)
		{
			throw new ArgumentNullException("left");
		}
		if (right == null)
		{
			throw new ArgumentNullException("right");
		}
		if (funnelPath == null)
		{
			throw new ArgumentNullException("funnelPath");
		}
		if (left.Count != right.Count)
		{
			throw new ArgumentException("left and right lists must have equal length");
		}
		if (left.Count <= 3)
		{
			return false;
		}
		while (left[1] == left[2] && right[1] == right[2])
		{
			left.RemoveAt(1);
			right.RemoveAt(1);
			if (left.Count <= 3)
			{
				return false;
			}
		}
		Vector3 vector = left[2];
		if (vector == left[1])
		{
			vector = right[2];
		}
		while (Polygon.IsColinear(left[0], left[1], right[1]) || Polygon.Left(left[1], right[1], vector) == Polygon.Left(left[1], right[1], left[0]))
		{
			left.RemoveAt(1);
			right.RemoveAt(1);
			if (left.Count <= 3)
			{
				return false;
			}
			vector = left[2];
			if (vector == left[1])
			{
				vector = right[2];
			}
		}
		if (!Polygon.IsClockwise(left[0], left[1], right[1]) && !Polygon.IsColinear(left[0], left[1], right[1]))
		{
			List<Vector3> list = left;
			left = right;
			right = list;
		}
		funnelPath.Add(left[0]);
		Vector3 vector2 = left[0];
		Vector3 vector3 = left[1];
		Vector3 vector4 = right[1];
		int num = 1;
		int num2 = 1;
		int i = 2;
		while (i < left.Count)
		{
			if (funnelPath.Count > 2000)
			{
				Debug.LogWarning("Avoiding infinite loop. Remove this check if you have this long paths.");
				break;
			}
			Vector3 vector5 = left[i];
			Vector3 vector6 = right[i];
			if (Polygon.TriangleArea2(vector2, vector4, vector6) < 0f)
			{
				goto IL_279;
			}
			if (vector2 == vector4 || Polygon.TriangleArea2(vector2, vector3, vector6) <= 0f)
			{
				vector4 = vector6;
				num = i;
				goto IL_279;
			}
			funnelPath.Add(vector3);
			vector2 = vector3;
			int num3 = num2;
			vector3 = vector2;
			vector4 = vector2;
			num2 = num3;
			num = num3;
			i = num3;
			IL_2DD:
			i++;
			continue;
			IL_279:
			if (Polygon.TriangleArea2(vector2, vector3, vector5) > 0f)
			{
				goto IL_2DD;
			}
			if (vector2 == vector3 || Polygon.TriangleArea2(vector2, vector4, vector5) >= 0f)
			{
				vector3 = vector5;
				num2 = i;
				goto IL_2DD;
			}
			funnelPath.Add(vector4);
			vector2 = vector4;
			num3 = num;
			vector3 = vector2;
			vector4 = vector2;
			num2 = num3;
			num = num3;
			i = num3;
			goto IL_2DD;
		}
		funnelPath.Add(left[left.Count - 1]);
		return true;
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x0003AF18 File Offset: 0x00039118
	private void PadFunnelPath(ref List<Vector3> funnelPath, ref List<GraphNode> path, Path _p)
	{
		ABPath abpath = _p as ABPath;
		bool flag = false;
		bool flag2 = false;
		if (abpath != null && funnelPath.Count > 0)
		{
			if (AstarMath.SqrMagnitudeXZ(funnelPath[0], abpath.originalStartPoint) < 1.0000001E-06f)
			{
				flag = true;
			}
			if (AstarMath.SqrMagnitudeXZ(funnelPath[funnelPath.Count - 1], abpath.originalEndPoint) < 1.0000001E-06f)
			{
				flag2 = true;
			}
		}
		int num = 0;
		for (int i = 0; i < funnelPath.Count; i++)
		{
			Vector3 vector = funnelPath[i];
			if (i != 0 || !flag)
			{
				if (funnelPath.Count - 1 != i || !flag2)
				{
					bool flag3 = false;
					num++;
					for (int j = num; j < path.Count - 1; j++)
					{
						if (j >= 0 && j < path.Count)
						{
							TriangleMeshNode triangleMeshNode = path[j] as TriangleMeshNode;
							Vector3[] array = new Vector3[]
							{
								(Vector3)triangleMeshNode.GetVertex(0),
								(Vector3)triangleMeshNode.GetVertex(1),
								(Vector3)triangleMeshNode.GetVertex(2)
							};
							for (int k = 0; k < 3; k++)
							{
								if (AstarMath.SqrMagnitudeXZ(vector, array[k]) < 1.0000001E-06f)
								{
									bool flag4 = false;
									if (i < funnelPath.Count - 1)
									{
										Vector3 vector2 = funnelPath[i + 1];
										Vector3 vector3 = default(Vector3);
										if (AstarMath.SqrMagnitudeXZ(array[(k + 2) % 3], vector2) < 1.0000001E-06f)
										{
											flag4 = true;
											vector3 = array[(k + 1) % 3];
										}
										else if (AstarMath.SqrMagnitudeXZ(array[(k + 1) % 3], vector2) < 1.0000001E-06f)
										{
											flag4 = true;
											vector3 = array[(k + 2) % 3];
										}
										if (flag4)
										{
											Vector3 a = vector3 - AstarMath.NearestPoint(vector, vector2, vector3);
											a.y = 0f;
											a.Normalize();
											Vector3 vector4 = vector + (vector2 - vector) * 0.25f;
											Vector3 vector5 = vector4 + a * this.obstaclePadding;
											float d = FunnelModifier.CalculateMaxLineLengthXZ(vector4, vector5, vector2, vector3, new Vector3?(array[k]));
											vector5 = vector4 + a * d;
											this.AddPadPointToFunnelPath(ref funnelPath, ref i, ref flag3, vector5);
											vector4 = vector + (vector2 - vector) * 0.75f;
											Vector3 vector6 = vector4 + a * this.obstaclePadding;
											d = FunnelModifier.CalculateMaxLineLengthXZ(vector4, vector6, vector2, vector3, new Vector3?(array[k]));
											vector6 = vector4 + a * d;
											this.AddPadPointToFunnelPath(ref funnelPath, ref i, ref flag3, vector6);
										}
									}
									if (!flag4)
									{
										Vector3 vector7 = array[(k + 2) % 3] - array[k];
										Vector3 vector8 = array[(k + 1) % 3] - array[k];
										Vector3 vector9 = Vector3.Lerp(array[k] + vector7.normalized, array[k] + vector8.normalized, 0.5f);
										float b = FunnelModifier.CalculateMaxLineLengthXZ(array[k], vector9, array[(k + 1) % 3], array[(k + 2) % 3], null);
										Vector3 vector10 = vector9 - array[k];
										vector10.y = 0f;
										vector9 = array[k] + vector10.normalized * Mathf.Min(this.obstaclePadding, b);
										this.AddPadPointToFunnelPath(ref funnelPath, ref i, ref flag3, vector9);
									}
									num = j;
									break;
								}
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x0003B3B4 File Offset: 0x000395B4
	private void AddPadPointToFunnelPath(ref List<Vector3> funnelPath, ref int point, ref bool hasOriginalFunnelPointBeenRemoved, Vector3 newFunnelPathPoint)
	{
		if (!hasOriginalFunnelPointBeenRemoved)
		{
			funnelPath.RemoveAt(point);
		}
		if (hasOriginalFunnelPointBeenRemoved)
		{
			point++;
		}
		funnelPath.Insert(point, newFunnelPathPoint);
		hasOriginalFunnelPointBeenRemoved = true;
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x0003B3E4 File Offset: 0x000395E4
	private static float CalculateMaxLineLengthXZ(Vector3 lineStart, Vector3 lineEnd, Vector3 barrierVertZero, Vector3 barrierVertOne, Vector3? barrierVertTwo = null)
	{
		lineStart.y = (lineEnd.y = (barrierVertZero.y = (barrierVertOne.y = 0f)));
		float num = (lineStart - lineEnd).magnitude;
		bool flag = false;
		Vector3 a = Polygon.SegmentIntersectionPoint(lineStart, lineEnd, barrierVertZero, barrierVertOne, out flag);
		if (flag)
		{
			num = (a - lineStart).magnitude;
		}
		if (barrierVertTwo != null)
		{
			Vector3 valueOrDefault = barrierVertTwo.GetValueOrDefault();
			valueOrDefault.y = 0f;
			a = Polygon.SegmentIntersectionPoint(lineStart, lineEnd, barrierVertOne, valueOrDefault, out flag);
			if (flag)
			{
				num = Mathf.Min(num, (a - lineStart).magnitude);
			}
		}
		return num;
	}

	// Token: 0x040004BA RID: 1210
	[HideInInspector]
	public float obstaclePadding;
}
