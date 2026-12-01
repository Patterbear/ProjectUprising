using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000460 RID: 1120
public static class MeshUtils
{
	// Token: 0x06002421 RID: 9249 RVA: 0x000DB590 File Offset: 0x000D9790
	public static void AddUnitTriangle(Mesh mesh)
	{
		int num = mesh.vertices.Length;
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		editedMesh.AddVerts(new List<Vector3>
		{
			Vector3.zero,
			new Vector3(-1f, 0f, 0f),
			new Vector3(0f, 0f, 1f)
		});
		editedMesh.AddTriangles(new List<int>
		{
			num,
			num + 1,
			num + 2
		});
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x000DB628 File Offset: 0x000D9828
	public static void RemoveVerts(List<int> vertsToRemove, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < mesh.vertices.Length; i++)
		{
			if (!vertsToRemove.Contains(i))
			{
				dictionary.Add(i, editedMesh.verts.Count);
				editedMesh.verts.Add(mesh.vertices[i]);
			}
		}
		for (int j = 0; j < mesh.triangles.Length; j += 3)
		{
			if (!vertsToRemove.Contains(mesh.triangles[j]) && !vertsToRemove.Contains(mesh.triangles[j + 1]) && !vertsToRemove.Contains(mesh.triangles[j + 2]))
			{
				editedMesh.triangleIndecis.Add(dictionary[mesh.triangles[j]]);
				editedMesh.triangleIndecis.Add(dictionary[mesh.triangles[j + 1]]);
				editedMesh.triangleIndecis.Add(dictionary[mesh.triangles[j + 2]]);
			}
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x000DB740 File Offset: 0x000D9940
	public static void MoveVerts(List<int> vertsToMove, Vector3 delta, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		int count = vertsToMove.Count;
		for (int i = 0; i < count; i++)
		{
			List<Vector3> verts;
			List<Vector3> list = verts = editedMesh.verts;
			int index2;
			int index = index2 = vertsToMove[i];
			Vector3 a = verts[index2];
			list[index] = a + delta;
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x000DB7A0 File Offset: 0x000D99A0
	public static void SnapVertsOnAxis(List<int> vertsToMove, Vector3 snapAxis, float snapLength, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		Vector3 normalized = snapAxis.normalized;
		for (int i = 0; i < vertsToMove.Count; i++)
		{
			float d = snapLength - Vector3.Dot(editedMesh.verts[vertsToMove[i]], normalized);
			editedMesh.verts[vertsToMove[i]] = editedMesh.verts[vertsToMove[i]] + normalized * d;
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002425 RID: 9253 RVA: 0x000DB828 File Offset: 0x000D9A28
	public static int FuseVerts(List<int> vertsToFuse, Mesh mesh)
	{
		if (vertsToFuse.Count > 1)
		{
			MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh();
			List<int> list = new List<int>();
			int num = mesh.vertices.Length;
			for (int i = 0; i < vertsToFuse.Count; i++)
			{
				list.Add(vertsToFuse[i]);
				if (vertsToFuse[i] < num)
				{
					num = vertsToFuse[i];
				}
			}
			list.Remove(num);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			for (int j = 0; j < mesh.vertices.Length; j++)
			{
				if (list.Contains(j))
				{
					dictionary.Add(j, num);
				}
				else
				{
					dictionary.Add(j, editedMesh.verts.Count);
					editedMesh.verts.Add(mesh.vertices[j]);
				}
			}
			editedMesh.RemapTriangleIndecis(mesh, dictionary);
			editedMesh.CopyTo(mesh);
			return num;
		}
		return -1;
	}

	// Token: 0x06002426 RID: 9254 RVA: 0x000DB91C File Offset: 0x000D9B1C
	public static void FuseCloseVerts(List<int> vertsToFuse, Mesh mesh, float distSqr)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < mesh.vertices.Length; i++)
		{
			if (!dictionary.ContainsKey(i))
			{
				dictionary.Add(i, editedMesh.verts.Count);
				editedMesh.verts.Add(mesh.vertices[i]);
				if (vertsToFuse.Contains(i))
				{
					Vector3 a = mesh.vertices[i];
					for (int j = i + 1; j < mesh.vertices.Length; j++)
					{
						if (vertsToFuse.Contains(j))
						{
							if ((a - mesh.vertices[j]).sqrMagnitude < distSqr)
							{
								dictionary.Add(j, dictionary[i]);
							}
						}
					}
				}
			}
		}
		editedMesh.RemapTriangleIndecis(mesh, dictionary);
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x000DBA28 File Offset: 0x000D9C28
	public static void RemoveUnusedVerts(Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < mesh.triangles.Length; i++)
		{
			int num = mesh.triangles[i];
			if (!dictionary.ContainsKey(num))
			{
				dictionary.Add(num, editedMesh.verts.Count);
				editedMesh.verts.Add(mesh.vertices[num]);
			}
			editedMesh.triangleIndecis.Add(dictionary[num]);
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002428 RID: 9256 RVA: 0x000DBAB8 File Offset: 0x000D9CB8
	public static void DuplicateVerts(List<int> vertsToDuplicate, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		for (int i = 0; i < vertsToDuplicate.Count; i++)
		{
			editedMesh.verts.Add(mesh.vertices[vertsToDuplicate[i]]);
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x06002429 RID: 9257 RVA: 0x000DBB0C File Offset: 0x000D9D0C
	public static void AddTriangles(List<int> triangleVertIndecis, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		editedMesh.AddTriangles(triangleVertIndecis);
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x000DBB30 File Offset: 0x000D9D30
	public static void DuplicateTriangles(List<int> trianglesToDuplicate, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < trianglesToDuplicate.Count; i++)
		{
			int num = trianglesToDuplicate[i] * 3;
			for (int j = 0; j < 3; j++)
			{
				int num2 = mesh.triangles[num + j];
				if (!dictionary.ContainsKey(num2))
				{
					dictionary.Add(num2, editedMesh.verts.Count);
					editedMesh.verts.Add(mesh.vertices[num2]);
				}
				editedMesh.triangleIndecis.Add(dictionary[num2]);
			}
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x000DBBE8 File Offset: 0x000D9DE8
	public static void ChangeTrianglesWinding(List<int> trianglesToChange, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		for (int i = 0; i < trianglesToChange.Count; i++)
		{
			int num = trianglesToChange[i] * 3;
			int value = editedMesh.triangleIndecis[num];
			editedMesh.triangleIndecis[num] = editedMesh.triangleIndecis[num + 2];
			editedMesh.triangleIndecis[num + 2] = value;
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x000DBC5C File Offset: 0x000D9E5C
	public static void RemoveTriangles(List<int> trianglesToRemove, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh();
		editedMesh.AddVerts(mesh.vertices);
		for (int i = 0; i < MeshUtils.CalculateNumTriangles(mesh); i++)
		{
			if (!trianglesToRemove.Contains(i))
			{
				int num = i * 3;
				editedMesh.triangleIndecis.Add(mesh.triangles[num]);
				editedMesh.triangleIndecis.Add(mesh.triangles[num + 1]);
				editedMesh.triangleIndecis.Add(mesh.triangles[num + 2]);
			}
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x000DBCE8 File Offset: 0x000D9EE8
	public static void MoveTriangles(List<int> trianglesToMove, Vector3 delta, Mesh mesh)
	{
		MeshUtils.EditedMesh editedMesh = new MeshUtils.EditedMesh(mesh);
		HashSet<int> hashSet = new HashSet<int>();
		int count = trianglesToMove.Count;
		for (int i = 0; i < count; i++)
		{
			int num = trianglesToMove[i];
			int num2 = num * 3;
			for (int j = 0; j < 3; j++)
			{
				int num3 = editedMesh.triangleIndecis[num2 + j];
				if (!hashSet.Contains(num3))
				{
					hashSet.Add(num3);
					List<Vector3> verts;
					List<Vector3> list = verts = editedMesh.verts;
					int index2;
					int index = index2 = num3;
					Vector3 a = verts[index2];
					list[index] = a + delta;
				}
			}
		}
		editedMesh.CopyTo(mesh);
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x000DBD98 File Offset: 0x000D9F98
	public static Vector3 CalculateTriangleCenter(int triangle, Mesh mesh)
	{
		return MeshUtils.CalculateTriangleCenter(mesh.vertices[mesh.triangles[triangle * 3]], mesh.vertices[mesh.triangles[triangle * 3 + 1]], mesh.vertices[mesh.triangles[triangle * 3 + 2]]);
	}

	// Token: 0x0600242F RID: 9263 RVA: 0x000DBDFC File Offset: 0x000D9FFC
	public static Vector3 CalculateTriangleCenter(Vector3 vert0, Vector3 vert1, Vector3 vert2)
	{
		return (vert0 + vert1 + vert2) / 3f;
	}

	// Token: 0x06002430 RID: 9264 RVA: 0x000DBE18 File Offset: 0x000DA018
	public static int CalculateNumTriangles(Mesh mesh)
	{
		return mesh.triangles.Length / 3;
	}

	// Token: 0x06002431 RID: 9265 RVA: 0x000DBE24 File Offset: 0x000DA024
	public static int CalculateNumUnusedVerts(Mesh mesh)
	{
		HashSet<int> hashSet = new HashSet<int>();
		int num = mesh.triangles.Length;
		int[] triangles = mesh.triangles;
		for (int i = 0; i < num; i++)
		{
			hashSet.Add(triangles[i]);
		}
		return mesh.vertices.Length - hashSet.Count;
	}

	// Token: 0x06002432 RID: 9266 RVA: 0x000DBE74 File Offset: 0x000DA074
	public static int CalculateSelectedVert(Ray ray, Mesh mesh)
	{
		int num = -1;
		float num2 = 0f;
		Vector3 normalized = ray.direction.normalized;
		Vector3[] vertices = mesh.vertices;
		int num3 = vertices.Length;
		Vector3 vector = Vector3.zero;
		Vector3 b = Vector3.zero;
		for (int i = 0; i < num3; i++)
		{
			vector = vertices[i] - ray.origin;
			b = normalized * Vector3.Dot(normalized, vector);
			float sqrMagnitude = (vector - b).sqrMagnitude;
			if (num == -1 || sqrMagnitude < num2)
			{
				num = i;
				num2 = sqrMagnitude;
			}
		}
		return num;
	}

	// Token: 0x06002433 RID: 9267 RVA: 0x000DBF28 File Offset: 0x000DA128
	public static int CalculateSelectedTriangle(Ray ray, Mesh mesh)
	{
		int num = -1;
		float num2 = 0f;
		float num3 = 0f;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		Vector3[] vertices = mesh.vertices;
		int[] triangles = mesh.triangles;
		Vector3[] array = new Vector3[]
		{
			zero,
			zero2,
			zero3
		};
		int num4 = triangles.Length;
		for (int i = 0; i < num4; i += 3)
		{
			array[0] = vertices[triangles[i]];
			array[1] = vertices[triangles[i + 1]];
			array[2] = vertices[triangles[i + 2]];
			if (MeshUtils.RayTriangleIntersect(ray, array, out num3) && (num == -1 || num3 < num2))
			{
				num = i / 3;
				num2 = num3;
			}
		}
		return num;
	}

	// Token: 0x06002434 RID: 9268 RVA: 0x000DC038 File Offset: 0x000DA238
	public static void ForEachTriangle(Mesh mesh, Action<Vector3, Vector3, Vector3> Func)
	{
		Vector3[] vertices = mesh.vertices;
		int[] triangles = mesh.triangles;
		int num = mesh.triangles.Length;
		for (int i = 0; i < num; i += 3)
		{
			Func(vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]]);
		}
	}

	// Token: 0x06002435 RID: 9269 RVA: 0x000DC0A4 File Offset: 0x000DA2A4
	public static bool GetTriangle(int triangleIndex, Mesh mesh, ref Vector3 vert0, ref Vector3 vert1, ref Vector3 vert2)
	{
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		if (MeshUtils.GetVertexIndecis(triangleIndex, mesh, ref num, ref num2, ref num3))
		{
			vert0 = mesh.vertices[num];
			vert1 = mesh.vertices[num2];
			vert2 = mesh.vertices[num3];
			return true;
		}
		return false;
	}

	// Token: 0x06002436 RID: 9270 RVA: 0x000DC114 File Offset: 0x000DA314
	public static bool GetTriangleVerts(int triangleIndex, Mesh mesh, int[] vertIndecis, Vector3[] verts)
	{
		if (MeshUtils.GetVertexIndecis(triangleIndex, mesh, ref vertIndecis[0], ref vertIndecis[1], ref vertIndecis[2]))
		{
			verts[0] = mesh.vertices[vertIndecis[0]];
			verts[1] = mesh.vertices[vertIndecis[1]];
			verts[2] = mesh.vertices[vertIndecis[2]];
			return true;
		}
		return false;
	}

	// Token: 0x06002437 RID: 9271 RVA: 0x000DC1A4 File Offset: 0x000DA3A4
	public static bool GetVertexIndecis(int triangleIndex, Mesh mesh, ref int vert0, ref int vert1, ref int vert2)
	{
		if ((triangleIndex + 1) * 3 <= mesh.triangles.Length)
		{
			vert0 = mesh.triangles[triangleIndex * 3];
			vert1 = mesh.triangles[triangleIndex * 3 + 1];
			vert2 = mesh.triangles[triangleIndex * 3 + 2];
			return true;
		}
		return false;
	}

	// Token: 0x06002438 RID: 9272 RVA: 0x000DC1F0 File Offset: 0x000DA3F0
	public static int[] CalculateIslands(Mesh mesh)
	{
		MeshUtils.MeshLinkInfo linkInfo = new MeshUtils.MeshLinkInfo(mesh);
		int num = MeshUtils.CalculateNumTriangles(mesh);
		int[] array = new int[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = -1;
		}
		int num2 = 0;
		for (int j = 0; j < num; j++)
		{
			if (array[j] == -1)
			{
				num2++;
				MeshUtils.FloodFill(linkInfo, j, array, num2 - 1, -1);
			}
		}
		return array;
	}

	// Token: 0x06002439 RID: 9273 RVA: 0x000DC268 File Offset: 0x000DA468
	public static HashSet<int> CalculateXZOverlappingTriangles(Mesh sharedMesh, Transform trans)
	{
		HashSet<int> hashSet = new HashSet<int>();
		Vector3[] vertices = sharedMesh.vertices;
		Vector3[] array = new Vector3[sharedMesh.vertexCount];
		if (null != trans)
		{
			for (int i = 0; i < sharedMesh.vertexCount; i++)
			{
				array[i] = trans.TransformPoint(vertices[i]);
			}
		}
		else
		{
			for (int j = 0; j < sharedMesh.vertexCount; j++)
			{
				array[j] = vertices[j];
			}
		}
		int[] triangles = sharedMesh.triangles;
		int[] array2 = new int[3];
		Vector3[] array3 = new Vector3[3];
		int[] array4 = new int[3];
		Vector3[] array5 = new Vector3[3];
		int num = MeshUtils.CalculateNumTriangles(sharedMesh);
		for (int k = 0; k < num; k++)
		{
			int num2 = k * 3;
			array2[0] = triangles[num2];
			array2[1] = triangles[num2 + 1];
			array2[2] = triangles[num2 + 2];
			array3[0] = vertices[array2[0]];
			array3[1] = vertices[array2[1]];
			array3[2] = vertices[array2[2]];
			for (int l = k + 1; l < num; l++)
			{
				int num3 = l * 3;
				array4[0] = triangles[num3];
				array4[1] = triangles[num3 + 1];
				array4[2] = triangles[num3 + 2];
				array5[0] = vertices[array4[0]];
				array5[1] = vertices[array4[1]];
				array5[2] = vertices[array4[2]];
				if (MeshUtils.TriangleCollisionXZ(array2, array4, array3, array5))
				{
					hashSet.Add(k);
					hashSet.Add(l);
				}
			}
		}
		return hashSet;
	}

	// Token: 0x0600243A RID: 9274 RVA: 0x000DC484 File Offset: 0x000DA684
	private static bool TriangleCollisionXZ(int[] triangleVertIndecisA, int[] triangleVertIndecisB, Vector3[] triangleVertsA, Vector3[] triangleVertsB)
	{
		MeshUtils._sharedVertsUsedInTriangleCollisionXZ.Clear();
		MeshUtils.CalculateSharedTriangleVerts(triangleVertIndecisA, triangleVertIndecisB, ref MeshUtils._sharedVertsUsedInTriangleCollisionXZ);
		if (MeshUtils._sharedVertsUsedInTriangleCollisionXZ.Count == 3)
		{
			return true;
		}
		if (MeshUtils._sharedVertsUsedInTriangleCollisionXZ.Count == 2)
		{
			if (MeshUtils.TriangleCollisionXZSharedEdge(MeshUtils._sharedVertsUsedInTriangleCollisionXZ, triangleVertIndecisA, triangleVertIndecisB, triangleVertsA, triangleVertsB))
			{
				return true;
			}
		}
		else
		{
			int sharedVertIndex = (MeshUtils._sharedVertsUsedInTriangleCollisionXZ.Count != 1) ? -1 : MeshUtils._sharedVertsUsedInTriangleCollisionXZ[0];
			if (MeshUtils.TriangleCollisionXZ(sharedVertIndex, triangleVertIndecisA, triangleVertIndecisB, triangleVertsA, triangleVertsB))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600243B RID: 9275 RVA: 0x000DC518 File Offset: 0x000DA718
	private static bool TriangleCollisionXZSharedEdge(List<int> sharedVerts, int[] triangleVertIndecisA, int[] triangleVertIndecisB, Vector3[] triangleVertsA, Vector3[] triangleVertsB)
	{
		int num = Array.FindIndex<int>(triangleVertIndecisA, (int index) => index == sharedVerts[0]);
		int num2 = Array.FindIndex<int>(triangleVertIndecisA, (int index) => index == sharedVerts[1]);
		Vector3 vector = triangleVertsA[num];
		Vector3 v = triangleVertsA[num2];
		Vector3 vector2 = GameUtils.SubXZ(vector, v);
		Vector3 edgeTangent = new Vector3(-vector2.z, 0f, vector2.x);
		int num3 = Array.FindIndex<int>(triangleVertIndecisA, (int index) => index != sharedVerts[0] && index != sharedVerts[1]);
		int num4 = Array.FindIndex<int>(triangleVertIndecisB, (int index) => index != sharedVerts[0] && index != sharedVerts[1]);
		return num3 >= 0 && num4 >= 0 && MeshUtils.AreVertsOnTheSameSideOfEdge(vector, edgeTangent, triangleVertsA[num3], triangleVertsB[num4]);
	}

	// Token: 0x0600243C RID: 9276 RVA: 0x000DC5FC File Offset: 0x000DA7FC
	private static bool AreVertsOnTheSameSideOfEdge(Vector3 edgeVert, Vector3 edgeTangent, Vector3 vertA, Vector3 vertB)
	{
		float num = GameUtils.DotXZ(edgeTangent, edgeVert);
		float num2 = GameUtils.DotXZ(edgeTangent, vertA);
		float num3 = GameUtils.DotXZ(edgeTangent, vertB);
		float num4 = num2 - num;
		float num5 = num3 - num;
		return num4 * num5 >= 0f;
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x000DC638 File Offset: 0x000DA838
	private static bool TriangleCollisionXZ(int sharedVertIndex, int[] triangleVertIndecisA, int[] triangleVertIndecisB, Vector3[] triangleVertsA, Vector3[] triangleVertsB)
	{
		int num = 6;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = Vector3.zero;
			int skipIndex = -1;
			int skipIndex2 = -1;
			if (i < 3)
			{
				int num2 = (i + 1) % 3;
				if (triangleVertIndecisA[num2] == sharedVertIndex)
				{
					skipIndex = i;
				}
				else if (triangleVertIndecisA[i] == sharedVertIndex)
				{
					skipIndex = num2;
				}
				vector = triangleVertsA[num2] - triangleVertsA[i];
			}
			else
			{
				int num3 = i - 3;
				int num4 = (num3 + 1) % 3;
				if (triangleVertIndecisB[num4] == sharedVertIndex)
				{
					skipIndex2 = num3;
				}
				else if (triangleVertIndecisB[num3] == sharedVertIndex)
				{
					skipIndex2 = num4;
				}
				vector = triangleVertsB[num4] - triangleVertsB[num3];
			}
			Vector3 axis = new Vector3(-vector.z, 0f, vector.x);
			float minA = 0f;
			float maxA = 0f;
			int num5 = 0;
			int num6 = 0;
			MeshUtils.ProjectTriangle(axis, triangleVertsA, skipIndex, ref minA, ref maxA, ref num5, ref num6);
			float minB = 0f;
			float maxB = 0f;
			int num7 = 0;
			int num8 = 0;
			MeshUtils.ProjectTriangle(axis, triangleVertsB, skipIndex2, ref minB, ref maxB, ref num7, ref num8);
			if ((triangleVertIndecisA[num5] == sharedVertIndex && triangleVertIndecisB[num8] == sharedVertIndex) || (triangleVertIndecisA[num6] == sharedVertIndex && triangleVertIndecisB[num7] == sharedVertIndex))
			{
				return false;
			}
			if (MeshUtils.IntervalDistance(minA, maxA, minB, maxB) > 0f)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600243E RID: 9278 RVA: 0x000DC7B0 File Offset: 0x000DA9B0
	private static float IntervalDistance(float minA, float maxA, float minB, float maxB)
	{
		return (minA >= minB) ? (minA - maxB) : (minB - maxA);
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x000DC7C4 File Offset: 0x000DA9C4
	private static void CalculateSharedTriangleVerts(int[] triangleVerts, int[] otherTriangleVerts, ref List<int> outResult)
	{
		for (int i = 0; i < triangleVerts.Length; i++)
		{
			for (int j = 0; j < otherTriangleVerts.Length; j++)
			{
				if (triangleVerts[i] == otherTriangleVerts[j] && !outResult.Contains(triangleVerts[i]))
				{
					outResult.Add(triangleVerts[i]);
				}
			}
		}
	}

	// Token: 0x06002440 RID: 9280 RVA: 0x000DC820 File Offset: 0x000DAA20
	private static void ProjectTriangle(Vector3 axis, Vector3[] triangleVerts, int skipIndex, ref float min, ref float max, ref int minIndex, ref int maxIndex)
	{
		bool flag = false;
		for (int i = 0; i < triangleVerts.Length; i++)
		{
			if (i != skipIndex)
			{
				float num = GameUtils.DotXZ(triangleVerts[i], axis);
				if (!flag)
				{
					flag = true;
					min = (max = num);
					minIndex = (maxIndex = i);
				}
				else if (num < min)
				{
					min = num;
					minIndex = i;
				}
				else if (num > max)
				{
					max = num;
					maxIndex = i;
				}
			}
		}
	}

	// Token: 0x06002441 RID: 9281 RVA: 0x000DC8AC File Offset: 0x000DAAAC
	private static void FloodFill(MeshUtils.MeshLinkInfo linkInfo, int tri, int[] islandTriangleIsIn, int currentIsland, int unassignedTriangle)
	{
		if (unassignedTriangle != islandTriangleIsIn[tri])
		{
			return;
		}
		islandTriangleIsIn[tri] = currentIsland;
		for (int i = 0; i < 3; i++)
		{
			int linkedTriangle = linkInfo.GetLinkedTriangle(tri, i);
			if (linkedTriangle >= 0)
			{
				MeshUtils.FloodFill(linkInfo, linkedTriangle, islandTriangleIsIn, currentIsland, unassignedTriangle);
			}
		}
	}

	// Token: 0x06002442 RID: 9282 RVA: 0x000DC8F8 File Offset: 0x000DAAF8
	private static bool RayTriangleIntersect(Ray ray, Vector3[] verts, out float intersectionDist)
	{
		Plane plane = default(Plane);
		plane.Set3Points(verts[0], verts[1], verts[2]);
		return plane.Raycast(ray, out intersectionDist) && MeshUtils.IsPointInsideTriangle(ray.GetPoint(intersectionDist), verts[0], verts[1], verts[2]);
	}

	// Token: 0x06002443 RID: 9283 RVA: 0x000DC97C File Offset: 0x000DAB7C
	public static bool IsPointInsideTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
	{
		return MeshUtils.SameSide(p, a, b, c) && MeshUtils.SameSide(p, b, a, c) && MeshUtils.SameSide(p, c, a, b);
	}

	// Token: 0x06002444 RID: 9284 RVA: 0x000DC9B4 File Offset: 0x000DABB4
	private static bool SameSide(Vector3 p1, Vector3 p2, Vector3 a, Vector3 b)
	{
		return Vector3.Dot(Vector3.Cross(b - a, p1 - a), Vector3.Cross(b - a, p2 - a)) >= 0f;
	}

	// Token: 0x0400300B RID: 12299
	public const int IndexInvalid = -1;

	// Token: 0x0400300C RID: 12300
	public const int NumVertsPerTriangle = 3;

	// Token: 0x0400300D RID: 12301
	public const int NumEdgesPerTriangle = 3;

	// Token: 0x0400300E RID: 12302
	private static List<int> _sharedVertsUsedInTriangleCollisionXZ = new List<int>();

	// Token: 0x02000461 RID: 1121
	public class EditedMesh
	{
		// Token: 0x06002445 RID: 9285 RVA: 0x000DC9F8 File Offset: 0x000DABF8
		public EditedMesh(Mesh mesh)
		{
			this.AddVerts(mesh.vertices);
			int[] triangles = mesh.triangles;
			int num = triangles.Length;
			for (int i = 0; i < num; i++)
			{
				this.triangleIndecis.Add(triangles[i]);
			}
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x000DCA58 File Offset: 0x000DAC58
		public EditedMesh()
		{
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000DCA78 File Offset: 0x000DAC78
		public void AddVerts(List<Vector3> newVerts)
		{
			for (int i = 0; i < newVerts.Count; i++)
			{
				this.verts.Add(newVerts[i]);
			}
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000DCAB0 File Offset: 0x000DACB0
		public void AddVerts(Vector3[] newVerts)
		{
			int num = newVerts.Length;
			for (int i = 0; i < num; i++)
			{
				this.verts.Add(newVerts[i]);
			}
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000DCAEC File Offset: 0x000DACEC
		public void AddTriangles(List<int> newTriangleIndecis)
		{
			for (int i = 0; i < newTriangleIndecis.Count; i++)
			{
				this.triangleIndecis.Add(newTriangleIndecis[i]);
			}
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x000DCB24 File Offset: 0x000DAD24
		public void RemapTriangleIndecis(Mesh mesh, Dictionary<int, int> vertRemapping)
		{
			for (int i = 0; i < mesh.triangles.Length; i++)
			{
				this.triangleIndecis.Add(vertRemapping[mesh.triangles[i]]);
			}
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x000DCB64 File Offset: 0x000DAD64
		public void CopyTo(Mesh mesh)
		{
			List<Vector3> list = new List<Vector3>();
			List<Vector2> list2 = new List<Vector2>();
			for (int i = 0; i < this.verts.Count; i++)
			{
				list.Add(Vector3.up);
				list2.Add(Vector2.zero);
			}
			if (this.verts.Count < mesh.vertices.Length)
			{
				mesh.triangles = this.triangleIndecis.ToArray();
				mesh.vertices = this.verts.ToArray();
				mesh.normals = list.ToArray();
				mesh.uv = list2.ToArray();
			}
			else
			{
				mesh.vertices = this.verts.ToArray();
				mesh.normals = list.ToArray();
				mesh.uv = list2.ToArray();
				mesh.triangles = this.triangleIndecis.ToArray();
			}
			mesh.RecalculateBounds();
		}

		// Token: 0x0400300F RID: 12303
		public List<Vector3> verts = new List<Vector3>();

		// Token: 0x04003010 RID: 12304
		public List<int> triangleIndecis = new List<int>();
	}

	// Token: 0x02000462 RID: 1122
	public class MeshLinkInfo
	{
		// Token: 0x0600244C RID: 9292 RVA: 0x000DCC48 File Offset: 0x000DAE48
		public MeshLinkInfo(Mesh mesh)
		{
			this.triangles = mesh.triangles;
			this.numTriangles = MeshUtils.CalculateNumTriangles(mesh);
			for (int i = 0; i < this.numTriangles; i++)
			{
				int num = i * 3;
				for (int j = 0; j < 3; j++)
				{
					int num2 = j;
					int num3 = (j + 1) % 3;
					MeshUtils.MeshLinkInfo.MeshEdge key = new MeshUtils.MeshLinkInfo.MeshEdge(this.triangles[num + num2], this.triangles[num + num3]);
					if (!this.meshEdgeToTriangle.ContainsKey(key))
					{
						this.meshEdgeToTriangle.Add(key, i);
					}
				}
			}
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000DCCF0 File Offset: 0x000DAEF0
		public int GetLinkedTriangle(int triangle, int linkIndex)
		{
			int num = triangle * 3;
			int result = -1;
			int num2 = (linkIndex + 1) % 3;
			if (this.meshEdgeToTriangle.TryGetValue(new MeshUtils.MeshLinkInfo.MeshEdge(this.triangles[num + num2], this.triangles[num + linkIndex]), out result))
			{
				return result;
			}
			return -1;
		}

		// Token: 0x04003011 RID: 12305
		private Dictionary<MeshUtils.MeshLinkInfo.MeshEdge, int> meshEdgeToTriangle = new Dictionary<MeshUtils.MeshLinkInfo.MeshEdge, int>();

		// Token: 0x04003012 RID: 12306
		private int[] triangles;

		// Token: 0x04003013 RID: 12307
		private int numTriangles;

		// Token: 0x02000463 RID: 1123
		private struct MeshEdge
		{
			// Token: 0x0600244E RID: 9294 RVA: 0x000DCD3C File Offset: 0x000DAF3C
			public MeshEdge(int from, int to)
			{
				this._from = from;
				this._to = to;
			}

			// Token: 0x0600244F RID: 9295 RVA: 0x000DCD4C File Offset: 0x000DAF4C
			public override bool Equals(object obj)
			{
				return this == (MeshUtils.MeshLinkInfo.MeshEdge)obj;
			}

			// Token: 0x06002450 RID: 9296 RVA: 0x000DCD60 File Offset: 0x000DAF60
			public override int GetHashCode()
			{
				return this._from ^ this._to;
			}

			// Token: 0x06002451 RID: 9297 RVA: 0x000DCD70 File Offset: 0x000DAF70
			public static bool operator ==(MeshUtils.MeshLinkInfo.MeshEdge lhs, MeshUtils.MeshLinkInfo.MeshEdge rhs)
			{
				return lhs._from == rhs._from && lhs._to == rhs._to;
			}

			// Token: 0x06002452 RID: 9298 RVA: 0x000DCDA4 File Offset: 0x000DAFA4
			public static bool operator !=(MeshUtils.MeshLinkInfo.MeshEdge lhs, MeshUtils.MeshLinkInfo.MeshEdge rhs)
			{
				return !(lhs == rhs);
			}

			// Token: 0x04003014 RID: 12308
			private int _from;

			// Token: 0x04003015 RID: 12309
			private int _to;
		}
	}
}
