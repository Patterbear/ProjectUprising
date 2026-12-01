using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002D1 RID: 721
	public class EBMeshUtils
	{
		// Token: 0x060010EC RID: 4332 RVA: 0x00045820 File Offset: 0x00043A20
		public static Mesh[] Split(Mesh mesh, Plane splitPlane, bool stripVerticesAfterSplit = true)
		{
			if (mesh == null)
			{
				return new Mesh[0];
			}
			Bounds bounds = mesh.bounds;
			bool side = splitPlane.GetSide(bounds.min);
			bool side2 = splitPlane.GetSide(bounds.max);
			if (side == side2)
			{
				return new Mesh[]
				{
					EBMeshUtils.Clone(mesh)
				};
			}
			bool flag = false;
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				flag |= (mesh.GetTopology(i) != MeshTopology.Triangles);
			}
			if (flag)
			{
				return new Mesh[]
				{
					EBMeshUtils.Clone(mesh)
				};
			}
			List<int>[] array = new List<int>[mesh.subMeshCount];
			List<int>[] array2 = new List<int>[mesh.subMeshCount];
			Vector3[] vertices = mesh.vertices;
			for (int j = 0; j < mesh.subMeshCount; j++)
			{
				array[j] = new List<int>();
				array2[j] = new List<int>();
				int[] indices = mesh.GetIndices(j);
				for (int k = 0; k < indices.Length; k += 3)
				{
					int num = indices[k];
					int num2 = indices[k + 1];
					int num3 = indices[k + 2];
					Vector3 inPt = (vertices[num] + vertices[num2] + vertices[num3]) / 3f;
					if (splitPlane.GetSide(inPt))
					{
						array[j].Add(num);
						array[j].Add(num2);
						array[j].Add(num3);
					}
					else
					{
						array2[j].Add(num);
						array2[j].Add(num2);
						array2[j].Add(num3);
					}
				}
			}
			Mesh mesh2 = EBMeshUtils.Clone(mesh);
			Mesh mesh3 = EBMeshUtils.Clone(mesh);
			bool flag2 = false;
			bool flag3 = false;
			for (int l = 0; l < mesh.subMeshCount; l++)
			{
				if (array[l].Count != 0)
				{
					flag2 = true;
				}
				if (array2[l].Count != 0)
				{
					flag3 = true;
				}
				mesh2.SetIndices(array[l].ToArray(), MeshTopology.Triangles, l);
				mesh3.SetIndices(array2[l].ToArray(), MeshTopology.Triangles, l);
			}
			if (stripVerticesAfterSplit)
			{
				if (flag2)
				{
					mesh2 = EBMeshUtils.StripUnusedVertices(mesh2);
				}
				if (flag3)
				{
					mesh3 = EBMeshUtils.StripUnusedVertices(mesh3);
				}
			}
			if (flag2 && flag3)
			{
				return new Mesh[]
				{
					mesh2,
					mesh3
				};
			}
			if (flag2)
			{
				return new Mesh[]
				{
					mesh2
				};
			}
			if (flag3)
			{
				return new Mesh[]
				{
					mesh3
				};
			}
			return new Mesh[0];
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00045AD8 File Offset: 0x00043CD8
		public static Mesh Clone(Mesh mesh)
		{
			return EBMeshUtils.StripStreams(mesh, new EBMeshUtils.Channels(true));
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x00045AE8 File Offset: 0x00043CE8
		public static Mesh StripStreams(Mesh mesh, EBMeshUtils.Channels channels)
		{
			Mesh mesh2 = new Mesh();
			mesh2.vertices = (Vector3[])mesh.vertices.Clone();
			if (channels.Has(EBMeshUtils.CHANNEL.COLOR) && mesh.colors != null && mesh.colors.Length > 0)
			{
				mesh2.colors = (Color[])mesh.colors.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.UV1) && mesh.uv != null && mesh.uv.Length > 0)
			{
				mesh2.uv = (Vector2[])mesh.uv.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.UV2) && mesh.uv2 != null && mesh.uv2.Length > 0)
			{
				mesh2.uv2 = (Vector2[])mesh.uv2.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.UV3) && mesh.uv3 != null && mesh.uv3.Length > 0)
			{
				mesh2.uv3 = (Vector2[])mesh.uv3.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.UV4) && mesh.uv4 != null && mesh.uv4.Length > 0)
			{
				mesh2.uv4 = (Vector2[])mesh.uv4.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.NORMAL) && mesh.normals != null && mesh.normals.Length > 0)
			{
				mesh2.normals = (Vector3[])mesh.normals.Clone();
			}
			if (channels.Has(EBMeshUtils.CHANNEL.TANGENT) && mesh.tangents != null && mesh.tangents.Length > 0)
			{
				mesh2.tangents = (Vector4[])mesh.tangents.Clone();
			}
			mesh2.subMeshCount = mesh.subMeshCount;
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				mesh2.SetIndices((int[])mesh.GetIndices(i).Clone(), mesh.GetTopology(i), i);
			}
			return mesh2;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x00045CF4 File Offset: 0x00043EF4
		public static Mesh Optimize(Mesh mesh, float tolerance = 0f)
		{
			bool flag = mesh.colors != null && mesh.colors.Length > 0;
			bool flag2 = mesh.normals != null && mesh.normals.Length > 0;
			bool flag3 = mesh.uv != null && mesh.uv.Length > 0;
			bool flag4 = mesh.uv2 != null && mesh.uv2.Length > 0;
			bool flag5 = mesh.uv3 != null && mesh.uv3.Length > 0;
			bool flag6 = mesh.uv4 != null && mesh.uv4.Length > 0;
			bool flag7 = mesh.tangents != null && mesh.tangents.Length > 0;
			Vector3[] vertices = mesh.vertices;
			Color[] colors = mesh.colors;
			Vector2[] uv = mesh.uv;
			Vector2[] uv2 = mesh.uv2;
			Vector2[] uv3 = mesh.uv3;
			Vector2[] uv4 = mesh.uv4;
			Vector3[] normals = mesh.normals;
			Vector4[] tangents = mesh.tangents;
			bool[] array = new bool[mesh.vertexCount];
			int[] array2 = new int[mesh.vertexCount];
			for (int i = 0; i < mesh.vertexCount - 1; i++)
			{
				if (!array[i])
				{
					for (int j = i + 1; j < mesh.vertexCount; j++)
					{
						if (!array[j])
						{
							if (EBMeshUtils.IsEqual(vertices[i], vertices[j], tolerance) && (!flag3 || EBMeshUtils.IsEqual(uv[i], uv[j], tolerance)) && (!flag4 || EBMeshUtils.IsEqual(uv2[i], uv2[j], tolerance)) && (!flag5 || EBMeshUtils.IsEqual(uv3[i], uv3[j], tolerance)) && (!flag6 || EBMeshUtils.IsEqual(uv4[i], uv4[j], tolerance)) && (!flag2 || EBMeshUtils.IsEqual(normals[i], normals[j], tolerance)) && (!flag7 || EBMeshUtils.IsEqual(tangents[i], tangents[j], tolerance)) && (!flag || colors[i] == colors[j]))
							{
								array[j] = true;
								array2[j] = i;
							}
						}
					}
				}
			}
			int[] array3 = new int[mesh.vertexCount];
			int num = 0;
			for (int k = 0; k < mesh.vertexCount; k++)
			{
				if (!array[k])
				{
					array3[k] = num;
					for (int l = 0; l < mesh.vertexCount; l++)
					{
						if (array2[l] == k)
						{
							array3[l] = num;
						}
					}
					num++;
				}
			}
			mesh = EBMeshUtils.StripVerts(mesh, array, array3);
			mesh = EBMeshUtils.StripUnusedVertices(mesh);
			mesh.Optimize();
			return mesh;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0004606C File Offset: 0x0004426C
		public static Mesh OptimizeCombine(Mesh mesh, float tolerance = 0f, bool considerColors = true, bool averagePositions = false, bool averageColors = false, bool averageNormals = false)
		{
			bool flag = mesh.colors != null && mesh.colors.Length > 0;
			bool flag2 = mesh.normals != null && mesh.normals.Length > 0;
			bool flag3 = mesh.uv != null && mesh.uv.Length > 0;
			bool flag4 = mesh.uv2 != null && mesh.uv2.Length > 0;
			bool flag5 = mesh.uv3 != null && mesh.uv3.Length > 0;
			bool flag6 = mesh.uv4 != null && mesh.uv4.Length > 0;
			bool flag7 = mesh.tangents != null && mesh.tangents.Length > 0;
			Vector3[] vertices = mesh.vertices;
			Color[] colors = mesh.colors;
			Vector2[] uv = mesh.uv;
			Vector2[] uv2 = mesh.uv2;
			Vector2[] uv3 = mesh.uv3;
			Vector2[] uv4 = mesh.uv4;
			Vector3[] normals = mesh.normals;
			Vector4[] tangents = mesh.tangents;
			bool[] array = new bool[mesh.vertexCount];
			int[] array2 = new int[mesh.vertexCount];
			int num = 0;
			Vector3[] array3 = new Vector3[mesh.vertexCount];
			int[] array4 = new int[mesh.vertexCount];
			Vector3[] array5 = new Vector3[mesh.vertexCount];
			int[] array6 = new int[mesh.vertexCount];
			Vector3[] array7 = new Vector3[mesh.vertexCount];
			int[] array8 = new int[mesh.vertexCount];
			for (int i = 0; i < mesh.vertexCount - 1; i++)
			{
				array3[i] = new Vector3(vertices[i].x, vertices[i].y, vertices[i].z);
				array4[i] = 1;
				if (flag2)
				{
					array5[i] = new Vector3(normals[i].x, normals[i].y, normals[i].z);
					array6[i] = 1;
				}
				if (flag)
				{
					array7[i] = new Vector3(colors[i].r, colors[i].g, colors[i].b);
					array8[i] = 1;
				}
				if (!array[i])
				{
					for (int j = i + 1; j < mesh.vertexCount; j++)
					{
						if (!array[j])
						{
							if (EBMeshUtils.IsEqual(vertices[i], vertices[j], tolerance) && (!flag3 || EBMeshUtils.IsEqual(uv[i], uv[j], tolerance)) && (!flag4 || EBMeshUtils.IsEqual(uv2[i], uv2[j], tolerance)) && (!flag5 || EBMeshUtils.IsEqual(uv3[i], uv3[j], tolerance)) && (!flag6 || EBMeshUtils.IsEqual(uv4[i], uv4[j], tolerance)) && (!flag2 || EBMeshUtils.IsEqual(normals[i], normals[j], tolerance)) && (!flag7 || EBMeshUtils.IsEqual(tangents[i], tangents[j], tolerance)) && (!flag || !considerColors || colors[i] == colors[j]))
							{
								array[j] = true;
								array2[j] = i;
								if (flag2)
								{
									array5[i] += new Vector3(normals[j].x, normals[j].y, normals[j].z);
									array6[i]++;
								}
								if (flag)
								{
									array7[i] += new Vector3(colors[j].r, colors[j].g, colors[j].b);
									array8[i]++;
								}
								array3[i] += new Vector3(vertices[j].x, vertices[j].y, vertices[j].z);
								array4[i]++;
								num++;
							}
						}
					}
				}
			}
			int[] array9 = new int[mesh.vertexCount];
			int num2 = 0;
			for (int k = 0; k < mesh.vertexCount; k++)
			{
				if (!array[k])
				{
					array9[k] = num2;
					for (int l = 0; l < mesh.vertexCount; l++)
					{
						if (array2[l] == k)
						{
							array9[l] = num2;
						}
					}
					num2++;
				}
			}
			if (averagePositions)
			{
				mesh = EBMeshUtils.Clone(mesh);
				for (int m = 0; m < array7.Length; m++)
				{
					array3[m] /= (float)array4[m];
				}
				mesh.vertices = array3;
			}
			if (averageNormals && flag2)
			{
				mesh = EBMeshUtils.Clone(mesh);
				for (int n = 0; n < array7.Length; n++)
				{
					array5[n] /= (float)array6[n];
					array5[n].Normalize();
				}
				mesh.normals = array5;
			}
			if (averageColors && flag)
			{
				mesh = EBMeshUtils.Clone(mesh);
				Color[] array10 = new Color[array7.Length];
				for (int num3 = 0; num3 < array7.Length; num3++)
				{
					array10[num3] = new Color(array7[num3].x / (float)array8[num3], array7[num3].y / (float)array8[num3], array7[num3].z / (float)array8[num3]);
				}
				mesh.colors = array10;
			}
			mesh = EBMeshUtils.StripVerts(mesh, array, array9);
			mesh = EBMeshUtils.StripUnusedVertices(mesh);
			mesh.Optimize();
			return mesh;
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x00046768 File Offset: 0x00044968
		private static Mesh StripVerts(Mesh mesh, bool[] toRemove, int[] indexRemap)
		{
			bool flag = mesh.colors != null && mesh.colors.Length > 0;
			bool flag2 = mesh.normals != null && mesh.normals.Length > 0;
			bool flag3 = mesh.uv != null && mesh.uv.Length > 0;
			bool flag4 = mesh.uv2 != null && mesh.uv2.Length > 0;
			bool flag5 = mesh.uv3 != null && mesh.uv3.Length > 0;
			bool flag6 = mesh.uv4 != null && mesh.uv4.Length > 0;
			bool flag7 = mesh.tangents != null && mesh.tangents.Length > 0;
			List<Vector3> list = new List<Vector3>(mesh.vertices);
			List<Color> list2 = new List<Color>(mesh.colors);
			List<Vector3> list3 = new List<Vector3>(mesh.normals);
			List<Vector2> list4 = new List<Vector2>(mesh.uv);
			List<Vector2> list5 = new List<Vector2>(mesh.uv2);
			List<Vector2> list6 = new List<Vector2>(mesh.uv3);
			List<Vector2> list7 = new List<Vector2>(mesh.uv4);
			List<Vector4> list8 = new List<Vector4>(mesh.tangents);
			for (int i = mesh.vertexCount - 1; i >= 0; i--)
			{
				if (toRemove[i])
				{
					list.RemoveAt(i);
					if (flag)
					{
						list2.RemoveAt(i);
					}
					if (flag2)
					{
						list3.RemoveAt(i);
					}
					if (flag3)
					{
						list4.RemoveAt(i);
					}
					if (flag4)
					{
						list5.RemoveAt(i);
					}
					if (flag5)
					{
						list6.RemoveAt(i);
					}
					if (flag6)
					{
						list7.RemoveAt(i);
					}
					if (flag7)
					{
						list8.RemoveAt(i);
					}
				}
			}
			Mesh mesh2 = new Mesh();
			mesh2.vertices = list.ToArray();
			if (flag)
			{
				mesh2.colors = list2.ToArray();
			}
			if (flag2)
			{
				mesh2.normals = list3.ToArray();
			}
			if (flag3)
			{
				mesh2.uv = list4.ToArray();
			}
			if (flag4)
			{
				mesh2.uv2 = list5.ToArray();
			}
			if (flag5)
			{
				mesh2.uv3 = list6.ToArray();
			}
			if (flag6)
			{
				mesh2.uv4 = list7.ToArray();
			}
			if (flag7)
			{
				mesh2.tangents = list8.ToArray();
			}
			mesh2.subMeshCount = mesh.subMeshCount;
			for (int j = 0; j < mesh.subMeshCount; j++)
			{
				List<int> list9 = new List<int>();
				int[] indices = mesh.GetIndices(j);
				for (int k = 0; k < indices.Length; k += 3)
				{
					int num = indexRemap[indices[k]];
					int num2 = indexRemap[indices[k + 1]];
					int num3 = indexRemap[indices[k + 2]];
					if (num != num2 && num != num3 && num2 != num3)
					{
						list9.Add(num);
						list9.Add(num2);
						list9.Add(num3);
					}
				}
				mesh2.SetIndices(list9.ToArray(), MeshTopology.Triangles, j);
			}
			return mesh2;
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x00046A94 File Offset: 0x00044C94
		private static Mesh StripVertsPositionOnly(Mesh mesh, bool[] toRemove, int[] indexRemap)
		{
			List<Vector3> list = new List<Vector3>(mesh.vertices);
			for (int i = mesh.vertexCount - 1; i >= 0; i--)
			{
				if (toRemove[i])
				{
					list.RemoveAt(i);
				}
			}
			Mesh mesh2 = new Mesh();
			mesh2.vertices = list.ToArray();
			mesh2.subMeshCount = mesh.subMeshCount;
			for (int j = 0; j < mesh.subMeshCount; j++)
			{
				List<int> list2 = new List<int>();
				int[] indices = mesh.GetIndices(j);
				for (int k = 0; k < indices.Length; k += 3)
				{
					int num = indexRemap[indices[k]];
					int num2 = indexRemap[indices[k + 1]];
					int num3 = indexRemap[indices[k + 2]];
					if (num != num2 && num != num3 && num2 != num3)
					{
						list2.Add(num);
						list2.Add(num2);
						list2.Add(num3);
					}
				}
				mesh2.SetIndices(list2.ToArray(), MeshTopology.Triangles, j);
			}
			return mesh2;
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00046BA0 File Offset: 0x00044DA0
		public static Mesh StripUnusedVertices(Mesh mesh)
		{
			bool[] array = new bool[mesh.vertexCount];
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				int[] indices = mesh.GetIndices(i);
				for (int j = 0; j < indices.Length; j++)
				{
					array[indices[j]] = true;
				}
			}
			bool[] array2 = new bool[array.Length];
			for (int k = 0; k < array.Length; k++)
			{
				array2[k] = !array[k];
			}
			int[] array3 = new int[mesh.vertexCount];
			int num = 0;
			for (int l = 0; l < mesh.vertexCount; l++)
			{
				if (array[l])
				{
					array3[l] = num;
					num++;
				}
			}
			return EBMeshUtils.StripVerts(mesh, array2, array3);
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x00046C6C File Offset: 0x00044E6C
		public static Mesh StripUnusedVerticesPositionOnly(Mesh mesh)
		{
			bool[] array = new bool[mesh.vertexCount];
			for (int i = 0; i < mesh.subMeshCount; i++)
			{
				int[] indices = mesh.GetIndices(i);
				for (int j = 0; j < indices.Length; j++)
				{
					array[indices[j]] = true;
				}
			}
			bool[] array2 = new bool[array.Length];
			for (int k = 0; k < array.Length; k++)
			{
				array2[k] = !array[k];
			}
			int[] array3 = new int[mesh.vertexCount];
			int num = 0;
			for (int l = 0; l < mesh.vertexCount; l++)
			{
				if (array[l])
				{
					array3[l] = num;
					num++;
				}
			}
			return EBMeshUtils.StripVertsPositionOnly(mesh, array2, array3);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x00046D38 File Offset: 0x00044F38
		private static bool IsEqual(Vector4 x, Vector4 y, float tolerance)
		{
			Vector4 vector = x - y;
			return Mathf.Abs(vector.x) <= tolerance && Mathf.Abs(vector.y) <= tolerance && Mathf.Abs(vector.z) <= tolerance && Mathf.Abs(vector.w) <= tolerance;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00046D98 File Offset: 0x00044F98
		private static bool IsEqual(Vector3 x, Vector3 y, float tolerance)
		{
			Vector3 vector = x - y;
			return Mathf.Abs(vector.x) <= tolerance && Mathf.Abs(vector.y) <= tolerance && Mathf.Abs(vector.z) <= tolerance;
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00046DE8 File Offset: 0x00044FE8
		private static bool IsEqual(Vector2 x, Vector2 y, float tolerance)
		{
			Vector2 vector = x - y;
			return Mathf.Abs(vector.x) <= tolerance && Mathf.Abs(vector.y) <= tolerance;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00046E24 File Offset: 0x00045024
		public static Vector3 GetPlaneMidpoint(Vector3 p1t1, Vector3 p1t2, Vector3 p2t1, Vector3 p2t2)
		{
			Vector3 lhs = p2t1 - p1t1;
			Vector3 rhs = p1t2 - p1t1;
			Vector3 b = Vector3.Cross(lhs, rhs);
			Vector3 vector = p1t1;
			Vector3 vector2 = p2t2;
			Vector3 vector3 = p1t1 + b;
			Vector3 vector4 = p1t2;
			Vector3 a = p2t1;
			Matrix4x4 m = default(Matrix4x4);
			m.SetColumn(0, new Vector4(1f, vector.x, vector.y, vector.z));
			m.SetColumn(1, new Vector4(1f, vector2.x, vector2.y, vector2.z));
			m.SetColumn(2, new Vector4(1f, vector3.x, vector3.y, vector3.z));
			m.SetColumn(3, new Vector4(1f, vector4.x, vector4.y, vector4.z));
			Matrix4x4 m2 = default(Matrix4x4);
			m2.SetColumn(0, new Vector4(1f, vector.x, vector.y, vector.z));
			m2.SetColumn(1, new Vector4(1f, vector2.x, vector2.y, vector2.z));
			m2.SetColumn(2, new Vector4(1f, vector3.x, vector3.y, vector3.z));
			m2.SetColumn(3, new Vector4(0f, a.x - vector4.x, a.y - vector4.y, a.z - vector4.z));
			float num = EBMeshUtils.DeterminantTop(m);
			float num2 = EBMeshUtils.DeterminantBottom(m2);
			float d = -num / num2;
			return vector4 + (a - vector4) * d;
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x00046FF0 File Offset: 0x000451F0
		public static float DeterminantTop(Matrix4x4 m)
		{
			return m.m12 * m.m21 * m.m30 - m.m13 * m.m21 * m.m30 - m.m11 * m.m22 * m.m30 + m.m13 * m.m22 * m.m30 + m.m11 * m.m23 * m.m30 - m.m12 * m.m23 * m.m30 - m.m12 * m.m20 * m.m31 + m.m13 * m.m20 * m.m31 + m.m10 * m.m22 * m.m31 - m.m13 * m.m22 * m.m31 - m.m10 * m.m23 * m.m31 + m.m12 * m.m23 * m.m31 + m.m11 * m.m20 * m.m32 - m.m13 * m.m20 * m.m32 - m.m10 * m.m21 * m.m32 + m.m13 * m.m21 * m.m32 + m.m10 * m.m23 * m.m32 - m.m11 * m.m23 * m.m32 - m.m11 * m.m20 * m.m33 + m.m12 * m.m20 * m.m33 + m.m10 * m.m21 * m.m33 - m.m12 * m.m21 * m.m33 - m.m10 * m.m22 * m.m33 + m.m11 * m.m22 * m.m33;
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0004723C File Offset: 0x0004543C
		public static float DeterminantBottom(Matrix4x4 m)
		{
			return -m.m13 * m.m21 * m.m30 + m.m13 * m.m22 * m.m30 + m.m11 * m.m23 * m.m30 - m.m12 * m.m23 * m.m30 + m.m13 * m.m20 * m.m31 + -m.m13 * m.m22 * m.m31 - m.m10 * m.m23 * m.m31 + m.m12 * m.m23 * m.m31 + -m.m13 * m.m20 * m.m32 + m.m13 * m.m21 * m.m32 + m.m10 * m.m23 * m.m32 - m.m11 * m.m23 * m.m32 - m.m11 * m.m20 * m.m33 + m.m12 * m.m20 * m.m33 + m.m10 * m.m21 * m.m33 - m.m12 * m.m21 * m.m33 - m.m10 * m.m22 * m.m33 + m.m11 * m.m22 * m.m33;
		}

		// Token: 0x04000BFB RID: 3067
		private const int CHANNEL_COUNT = 5;

		// Token: 0x020002D2 RID: 722
		public enum CHANNEL
		{
			// Token: 0x04000BFD RID: 3069
			UV1,
			// Token: 0x04000BFE RID: 3070
			UV2,
			// Token: 0x04000BFF RID: 3071
			UV3,
			// Token: 0x04000C00 RID: 3072
			UV4,
			// Token: 0x04000C01 RID: 3073
			NORMAL,
			// Token: 0x04000C02 RID: 3074
			TANGENT,
			// Token: 0x04000C03 RID: 3075
			COLOR,
			// Token: 0x04000C04 RID: 3076
			COUNT
		}

		// Token: 0x020002D3 RID: 723
		public class Channels
		{
			// Token: 0x060010FB RID: 4347 RVA: 0x000473FC File Offset: 0x000455FC
			public Channels(bool allChannels = true)
			{
				this.channels = new bool[7];
				for (int i = 0; i < 7; i++)
				{
					this.channels[i] = allChannels;
				}
			}

			// Token: 0x060010FC RID: 4348 RVA: 0x00047438 File Offset: 0x00045638
			public Channels(EBMeshUtils.CHANNEL[] c)
			{
				this.channels = new bool[7];
				foreach (EBMeshUtils.CHANNEL channel in c)
				{
					this.channels[(int)channel] = true;
				}
			}

			// Token: 0x060010FD RID: 4349 RVA: 0x0004747C File Offset: 0x0004567C
			public bool Has(EBMeshUtils.CHANNEL channel)
			{
				return this.channels[(int)channel];
			}

			// Token: 0x04000C05 RID: 3077
			public bool[] channels;
		}
	}
}
