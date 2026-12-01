using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000EB RID: 235
public class MB_Utility
{
	// Token: 0x06000882 RID: 2178 RVA: 0x0004D8A4 File Offset: 0x0004BAA4
	public static Texture2D createTextureCopy(Texture2D source)
	{
		Texture2D texture2D = new Texture2D(source.width, source.height, TextureFormat.ARGB32, true);
		texture2D.SetPixels(source.GetPixels());
		return texture2D;
	}

	// Token: 0x06000883 RID: 2179 RVA: 0x0004D8D4 File Offset: 0x0004BAD4
	public static Material[] GetGOMaterials(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		Material[] array = null;
		Mesh mesh = null;
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if (component != null)
		{
			array = component.sharedMaterials;
			MeshFilter component2 = go.GetComponent<MeshFilter>();
			if (component2 == null)
			{
				throw new Exception("Object " + go + " has a MeshRenderer but no MeshFilter.");
			}
			mesh = component2.sharedMesh;
		}
		SkinnedMeshRenderer component3 = go.GetComponent<SkinnedMeshRenderer>();
		if (component3 != null)
		{
			array = component3.sharedMaterials;
			mesh = component3.sharedMesh;
		}
		if (array == null)
		{
			Debug.LogError("Object " + go.name + " does not have a MeshRenderer or a SkinnedMeshRenderer component");
			return null;
		}
		if (mesh == null)
		{
			Debug.LogError("Object " + go.name + " has a MeshRenderer or SkinnedMeshRenderer but no mesh.");
			return null;
		}
		if (mesh.subMeshCount < array.Length)
		{
			Material[] array2 = new Material[mesh.subMeshCount];
			Array.Copy(array, array2, array2.Length);
			array = array2;
		}
		return array;
	}

	// Token: 0x06000884 RID: 2180 RVA: 0x0004D9D8 File Offset: 0x0004BBD8
	public static Mesh GetMesh(GameObject go, bool forceSharedMesh = false)
	{
		if (go == null)
		{
			return null;
		}
		MeshFilter component = go.GetComponent<MeshFilter>();
		if (component != null)
		{
			if (Application.isPlaying && !forceSharedMesh)
			{
				return component.mesh;
			}
			return component.sharedMesh;
		}
		else
		{
			SkinnedMeshRenderer component2 = go.GetComponent<SkinnedMeshRenderer>();
			if (component2 != null)
			{
				return component2.sharedMesh;
			}
			Debug.LogError("Object " + go.name + " does not have a MeshFilter or a SkinnedMeshRenderer component");
			return null;
		}
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x0004DA5C File Offset: 0x0004BC5C
	public static Renderer GetRenderer(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if (component != null)
		{
			return component;
		}
		SkinnedMeshRenderer component2 = go.GetComponent<SkinnedMeshRenderer>();
		if (component2 != null)
		{
			return component2;
		}
		return null;
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0004DAA4 File Offset: 0x0004BCA4
	public static void DisableRendererInSource(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		MeshRenderer component = go.GetComponent<MeshRenderer>();
		if (component != null)
		{
			component.enabled = false;
			return;
		}
		SkinnedMeshRenderer component2 = go.GetComponent<SkinnedMeshRenderer>();
		if (component2 != null)
		{
			component2.enabled = false;
			return;
		}
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x0004DAF4 File Offset: 0x0004BCF4
	public static bool hasOutOfBoundsUVs(Mesh m, ref Rect uvBounds, int submeshIndex = -1)
	{
		Vector2[] uv = m.uv;
		if (uv.Length == 0)
		{
			return false;
		}
		if (submeshIndex >= m.subMeshCount)
		{
			return false;
		}
		float x;
		float num;
		float y;
		float num2;
		if (submeshIndex >= 0)
		{
			int[] triangles = m.GetTriangles(submeshIndex);
			if (triangles.Length == 0)
			{
				return false;
			}
			num = (x = uv[triangles[0]].x);
			num2 = (y = uv[triangles[0]].y);
			foreach (int num3 in triangles)
			{
				if (uv[num3].x < x)
				{
					x = uv[num3].x;
				}
				if (uv[num3].x > num)
				{
					num = uv[num3].x;
				}
				if (uv[num3].y < y)
				{
					y = uv[num3].y;
				}
				if (uv[num3].y > num2)
				{
					num2 = uv[num3].y;
				}
			}
		}
		else
		{
			num = (x = uv[0].x);
			num2 = (y = uv[0].y);
			for (int j = 0; j < uv.Length; j++)
			{
				if (uv[j].x < x)
				{
					x = uv[j].x;
				}
				if (uv[j].x > num)
				{
					num = uv[j].x;
				}
				if (uv[j].y < y)
				{
					y = uv[j].y;
				}
				if (uv[j].y > num2)
				{
					num2 = uv[j].y;
				}
			}
		}
		uvBounds.x = x;
		uvBounds.y = y;
		uvBounds.width = num - x;
		uvBounds.height = num2 - y;
		if (num > 1f || x < 0f || num2 > 1f || y < 0f)
		{
			return true;
		}
		float num4 = 0f;
		uvBounds.y = num4;
		uvBounds.x = num4;
		num4 = 1f;
		uvBounds.height = num4;
		uvBounds.width = num4;
		return false;
	}

	// Token: 0x06000888 RID: 2184 RVA: 0x0004DD48 File Offset: 0x0004BF48
	public static void setSolidColor(Texture2D t, Color c)
	{
		Color[] pixels = t.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i] = c;
		}
		t.SetPixels(pixels);
		t.Apply();
	}

	// Token: 0x06000889 RID: 2185 RVA: 0x0004DD8C File Offset: 0x0004BF8C
	public static Texture2D resampleTexture(Texture2D source, int newWidth, int newHeight)
	{
		TextureFormat format = source.format;
		if (format == TextureFormat.ARGB32 || format == TextureFormat.RGBA32 || format == TextureFormat.BGRA32 || format == TextureFormat.RGB24 || format == TextureFormat.Alpha8 || format == TextureFormat.DXT1)
		{
			Texture2D texture2D = new Texture2D(newWidth, newHeight, TextureFormat.ARGB32, true);
			float num = (float)newWidth;
			float num2 = (float)newHeight;
			for (int i = 0; i < newWidth; i++)
			{
				for (int j = 0; j < newHeight; j++)
				{
					float u = (float)i / num;
					float v = (float)j / num2;
					texture2D.SetPixel(i, j, source.GetPixelBilinear(u, v));
				}
			}
			texture2D.Apply();
			return texture2D;
		}
		Debug.LogError("Cannot resize " + source.name + " because it's not of format ARGB32, RGBA32, BGRA32, RGB24, Alpha8 or DXT ");
		return null;
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x0004DE50 File Offset: 0x0004C050
	public static bool validateOBuvsMultiMaterial(Material[] sharedMaterials)
	{
		for (int i = 0; i < sharedMaterials.Length; i++)
		{
			for (int j = i + 1; j < sharedMaterials.Length; j++)
			{
				if (sharedMaterials[i] == sharedMaterials[j])
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x0004DE9C File Offset: 0x0004C09C
	public static int doSubmeshesShareVertsOrTris(Mesh m)
	{
		List<MB_Utility.MB_Triangle> list = new List<MB_Utility.MB_Triangle>();
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < m.subMeshCount; i++)
		{
			int[] triangles = m.GetTriangles(i);
			for (int j = 0; j < triangles.Length; j += 3)
			{
				MB_Utility.MB_Triangle mb_Triangle = new MB_Utility.MB_Triangle(triangles, j, i);
				for (int k = 0; k < list.Count; k++)
				{
					if (mb_Triangle.isSame(list[k]))
					{
						flag2 = true;
					}
					if (mb_Triangle.sharesVerts(list[k]))
					{
						flag = true;
					}
				}
				list.Add(mb_Triangle);
			}
		}
		if (flag2)
		{
			return 2;
		}
		if (flag)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0600088C RID: 2188 RVA: 0x0004DF58 File Offset: 0x0004C158
	public static GameObject buildSceneMeshObject(GameObject root, MB2_MeshCombiner mom, Mesh m, bool createNewChild = false)
	{
		MeshFilter meshFilter = null;
		MeshRenderer meshRenderer = null;
		SkinnedMeshRenderer skinnedMeshRenderer = null;
		Transform transform = null;
		if (!createNewChild)
		{
			foreach (object obj in root.transform)
			{
				Transform transform2 = (Transform)obj;
				if (transform2.name.EndsWith("-mesh"))
				{
					transform = transform2;
				}
			}
		}
		GameObject gameObject;
		if (transform == null)
		{
			gameObject = new GameObject(mom.name + "-mesh");
		}
		else
		{
			gameObject = transform.gameObject;
		}
		if (mom.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			skinnedMeshRenderer = gameObject.GetComponent<SkinnedMeshRenderer>();
			if (skinnedMeshRenderer == null)
			{
				skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			}
		}
		else
		{
			meshFilter = gameObject.GetComponent<MeshFilter>();
			if (meshFilter == null)
			{
				meshFilter = gameObject.AddComponent<MeshFilter>();
			}
			meshRenderer = gameObject.GetComponent<MeshRenderer>();
			if (meshRenderer == null)
			{
				meshRenderer = gameObject.AddComponent<MeshRenderer>();
			}
		}
		if (mom.textureBakeResults.doMultiMaterial)
		{
			Material[] array = new Material[mom.textureBakeResults.resultMaterials.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = mom.textureBakeResults.resultMaterials[i].combinedMaterial;
			}
			if (mom.renderType == MB_RenderType.skinnedMeshRenderer)
			{
				skinnedMeshRenderer.materials = array;
				skinnedMeshRenderer.bones = mom.GetBones();
				skinnedMeshRenderer.updateWhenOffscreen = true;
			}
			else
			{
				meshRenderer.sharedMaterials = array;
			}
		}
		else if (mom.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			skinnedMeshRenderer.material = mom.textureBakeResults.resultMaterial;
			skinnedMeshRenderer.bones = mom.GetBones();
		}
		else
		{
			meshRenderer.material = mom.textureBakeResults.resultMaterial;
		}
		if (mom.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			skinnedMeshRenderer.sharedMesh = m;
			skinnedMeshRenderer.lightmapIndex = mom.GetLightmapIndex();
		}
		else
		{
			meshFilter.mesh = m;
			meshRenderer.lightmapIndex = mom.GetLightmapIndex();
		}
		if (mom.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping || mom.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout)
		{
			gameObject.isStatic = true;
		}
		List<GameObject> objectsInCombined = mom.GetObjectsInCombined();
		if (objectsInCombined.Count > 0 && objectsInCombined[0] != null)
		{
			bool flag = true;
			bool flag2 = true;
			string tag = objectsInCombined[0].tag;
			int layer = objectsInCombined[0].layer;
			for (int j = 0; j < objectsInCombined.Count; j++)
			{
				if (objectsInCombined[j] != null)
				{
					if (!objectsInCombined[j].tag.Equals(tag))
					{
						flag = false;
					}
					if (objectsInCombined[j].layer != layer)
					{
						flag2 = false;
					}
				}
			}
			if (flag)
			{
				root.tag = tag;
				gameObject.tag = tag;
			}
			if (flag2)
			{
				root.layer = layer;
				gameObject.layer = layer;
			}
		}
		gameObject.transform.parent = root.transform;
		return gameObject;
	}

	// Token: 0x0600088D RID: 2189 RVA: 0x0004E294 File Offset: 0x0004C494
	public static void Destroy(UnityEngine.Object o)
	{
		UnityEngine.Object.Destroy(o);
	}

	// Token: 0x0600088E RID: 2190 RVA: 0x0004E29C File Offset: 0x0004C49C
	public static bool doCombinedValidate(MB2_MeshBakerRoot mom, MB_ObjsToCombineTypes objToCombineType)
	{
		if (mom.textureBakeResults == null)
		{
			Debug.LogError("Need to set textureBakeResults");
			return false;
		}
		if (!(mom is MB2_TextureBaker))
		{
			MB2_TextureBaker component = mom.GetComponent<MB2_TextureBaker>();
			if (component != null && component.textureBakeResults != mom.textureBakeResults)
			{
				Debug.LogWarning("textureBakeResults on this component is not the same as the textureBakeResults on the MB2_TextureBaker.");
			}
		}
		List<GameObject> objectsToCombine = mom.GetObjectsToCombine();
		for (int i = 0; i < objectsToCombine.Count; i++)
		{
			GameObject gameObject = objectsToCombine[i];
			if (gameObject == null)
			{
				Debug.LogError("The list of objects to combine contains a null at position." + i + " Select and use [shift] delete to remove");
				return false;
			}
			for (int j = i + 1; j < objectsToCombine.Count; j++)
			{
				if (objectsToCombine[i] == objectsToCombine[j])
				{
					Debug.LogError("The list of objects to combine contains duplicates.");
					return false;
				}
			}
			if (MB_Utility.GetGOMaterials(gameObject) == null)
			{
				Debug.LogError("Object " + gameObject + " in the list of objects to be combined does not have a material");
				return false;
			}
			if (MB_Utility.GetMesh(gameObject, false) == null)
			{
				Debug.LogError("Object " + gameObject + " in the list of objects to be combined does not have a mesh");
				return false;
			}
		}
		if (mom.textureBakeResults.doMultiMaterial && !MB_Utility.validateSubmeshOverlap(mom))
		{
			return false;
		}
		List<GameObject> list = objectsToCombine;
		if (mom is MB2_MeshBaker)
		{
			MB2_TextureBaker component2 = mom.GetComponent<MB2_TextureBaker>();
			if (((MB2_MeshBaker)mom).useObjsToMeshFromTexBaker && component2 != null)
			{
				list = component2.objsToMesh;
			}
			if (list == null || list.Count == 0)
			{
				Debug.LogError("No meshes to combine. Please assign some meshes to combine.");
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600088F RID: 2191 RVA: 0x0004E458 File Offset: 0x0004C658
	private static bool validateMultipleMaterials(MB2_MeshBakerRoot mom)
	{
		MB_MultiMaterial[] resultMaterials = mom.textureBakeResults.resultMaterials;
		List<Material> list = new List<Material>();
		List<Material> list2 = new List<Material>();
		for (int i = 0; i < resultMaterials.Length; i++)
		{
			if (list2.Contains(resultMaterials[i].combinedMaterial))
			{
				Debug.LogError("There are duplicate combined materials in the combined materials list");
				return false;
			}
			for (int j = 0; j < resultMaterials[i].sourceMaterials.Count; j++)
			{
				if (resultMaterials[i].sourceMaterials[j] == null)
				{
					Debug.LogError("There are nulls in the list of source materials");
					return false;
				}
				if (list.Contains(resultMaterials[i].sourceMaterials[j]))
				{
					Debug.LogError("There are duplicate source materials in the combined materials list");
					return false;
				}
				list.Add(resultMaterials[i].sourceMaterials[j]);
			}
			list2.Add(resultMaterials[i].combinedMaterial);
		}
		return true;
	}

	// Token: 0x06000890 RID: 2192 RVA: 0x0004E544 File Offset: 0x0004C744
	private static bool validateSubmeshOverlap(MB2_MeshBakerRoot mom)
	{
		List<GameObject> objectsToCombine = mom.GetObjectsToCombine();
		for (int i = 0; i < objectsToCombine.Count; i++)
		{
			Mesh mesh = MB_Utility.GetMesh(objectsToCombine[i], false);
			if (MB_Utility.doSubmeshesShareVertsOrTris(mesh) != 0)
			{
				Debug.LogError("Object " + objectsToCombine[i] + " in the list of objects to combine has overlapping submeshes (submeshes share vertices). If you are using multiple materials then this object can only be combined with objects that use the exact same set of textures (each atlas contains one texture). There may be other undesirable side affects as well. Mesh Master, available in the asset store can fix overlapping submeshes.");
				return true;
			}
		}
		return true;
	}

	// Token: 0x020000EC RID: 236
	private class MB_Triangle
	{
		// Token: 0x06000891 RID: 2193 RVA: 0x0004E5A8 File Offset: 0x0004C7A8
		public MB_Triangle(int[] ts, int idx, int sIdx)
		{
			this.vs[0] = ts[idx];
			this.vs[1] = ts[idx + 1];
			this.vs[2] = ts[idx + 2];
			this.submeshIdx = sIdx;
			Array.Sort<int>(this.vs);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0004E600 File Offset: 0x0004C800
		public bool isSame(object obj)
		{
			MB_Utility.MB_Triangle mb_Triangle = (MB_Utility.MB_Triangle)obj;
			return this.vs[0] == mb_Triangle.vs[0] && this.vs[1] == mb_Triangle.vs[1] && this.vs[2] == mb_Triangle.vs[2] && this.submeshIdx != mb_Triangle.submeshIdx;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0004E668 File Offset: 0x0004C868
		public bool sharesVerts(MB_Utility.MB_Triangle obj)
		{
			return ((this.vs[0] == obj.vs[0] || this.vs[0] == obj.vs[1] || this.vs[0] == obj.vs[2]) && this.submeshIdx != obj.submeshIdx) || ((this.vs[1] == obj.vs[0] || this.vs[1] == obj.vs[1] || this.vs[1] == obj.vs[2]) && this.submeshIdx != obj.submeshIdx) || ((this.vs[2] == obj.vs[0] || this.vs[2] == obj.vs[1] || this.vs[2] == obj.vs[2]) && this.submeshIdx != obj.submeshIdx);
		}

		// Token: 0x0400067D RID: 1661
		private int submeshIdx;

		// Token: 0x0400067E RID: 1662
		private int[] vs = new int[3];
	}
}
