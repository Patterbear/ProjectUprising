using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

// Token: 0x020000EE RID: 238
public class MB_MeshBaker : MB2_MeshBakerRoot
{
	// Token: 0x06000896 RID: 2198 RVA: 0x0004E854 File Offset: 0x0004CA54
	public override List<GameObject> GetObjectsToCombine()
	{
		return this.objsToMesh;
	}

	// Token: 0x06000897 RID: 2199 RVA: 0x0004E85C File Offset: 0x0004CA5C
	private void _initialize()
	{
		if (this.prefabUVRects.Length != this.materials.Length)
		{
			Debug.LogError("Need to build texture atlases");
			return;
		}
		for (int i = 0; i < this.materials.Length; i++)
		{
			this.mat2rect_map.Add(this.materials[i], this.prefabUVRects[i]);
		}
		if (MB_MeshBaker.VERBOSE)
		{
			Debug.Log("Building mat to rect map mapping:" + this.materials.Length + " materials to rects.");
		}
		this.BuildSceneMeshObject();
	}

	// Token: 0x06000898 RID: 2200 RVA: 0x0004E8F8 File Offset: 0x0004CAF8
	public void EnableDisableSourceObjectRenderers(bool show)
	{
		for (int i = 0; i < this.objsToMesh.Count; i++)
		{
			GameObject gameObject = this.objsToMesh[i];
			if (gameObject != null)
			{
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				if (component != null)
				{
					component.enabled = show;
				}
			}
		}
	}

	// Token: 0x06000899 RID: 2201 RVA: 0x0004E954 File Offset: 0x0004CB54
	public MB_AtlasesAndRects[] CreateAtlases(ProgressUpdateDelegate progressInfo)
	{
		if (this.doMultiMaterial)
		{
			for (int i = 0; i < this.resultMaterials.Length; i++)
			{
				MB_MultiMaterial mb_MultiMaterial = this.resultMaterials[i];
				Shader shader = mb_MultiMaterial.combinedMaterial.shader;
				for (int j = 0; j < mb_MultiMaterial.sourceMaterials.Count; j++)
				{
					if (shader != mb_MultiMaterial.sourceMaterials[j].shader)
					{
						Debug.LogWarning(string.Concat(new object[]
						{
							"Source material ",
							mb_MultiMaterial.sourceMaterials[j],
							" does not use shader ",
							shader,
							" it may not have the required textures. If not empty textures will be generated."
						}));
					}
				}
			}
		}
		else
		{
			Shader shader2 = this.resultMaterial.shader;
			for (int k = 0; k < this.objsToMesh.Count; k++)
			{
				foreach (Material material in MB_Utility.GetGOMaterials(this.objsToMesh[k]))
				{
					if (material == null)
					{
						Debug.LogError("Game object " + this.objsToMesh[k] + " has a null material. Can't build atlases");
						return null;
					}
					if (material.shader != shader2)
					{
						Debug.LogWarning(string.Concat(new object[]
						{
							"Game object ",
							this.objsToMesh[k],
							" does not use shader ",
							shader2,
							" it may not have the required textures. If not empty textures will be generated."
						}));
					}
				}
			}
		}
		int num = 1;
		if (this.doMultiMaterial)
		{
			num = this.resultMaterials.Length;
		}
		MB_AtlasesAndRects[] array = new MB_AtlasesAndRects[num];
		for (int m = 0; m < array.Length; m++)
		{
			array[m] = new MB_AtlasesAndRects();
		}
		MB_TextureCombiner mb_TextureCombiner = new MB_TextureCombiner();
		List<Material> sourceMaterials = null;
		for (int n = 0; n < array.Length; n++)
		{
			Material combinedMaterial;
			if (this.doMultiMaterial)
			{
				sourceMaterials = this.resultMaterials[n].sourceMaterials;
				combinedMaterial = this.resultMaterials[n].combinedMaterial;
			}
			else
			{
				combinedMaterial = this.resultMaterial;
			}
			Debug.Log("Creating atlases for result material " + combinedMaterial);
			if (!mb_TextureCombiner.combineTexturesIntoAtlases(progressInfo, array[n], combinedMaterial, this.objsToMesh, sourceMaterials, this.atlasPadding, this.customShaderPropNames, this.resizePowerOfTwoTextures, this.fixOutOfBoundsUVs, 1024, false, null))
			{
				return null;
			}
		}
		this.updateMaterialToRectMapping(array);
		return array;
	}

	// Token: 0x0600089A RID: 2202 RVA: 0x0004EBF0 File Offset: 0x0004CDF0
	public MB_AtlasesAndRects[] CreateAtlases()
	{
		return this.CreateAtlases(null);
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0004EBFC File Offset: 0x0004CDFC
	public void BuildSceneMeshObject()
	{
		if (this._mesh == null)
		{
			this._mesh = new Mesh();
		}
		GameObject gameObject = this.gameObject;
		MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (meshRenderer == null)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		if (this.doMultiMaterial)
		{
			Material[] array = new Material[this.resultMaterials.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.resultMaterials[i].combinedMaterial;
			}
			meshRenderer.sharedMaterials = array;
		}
		else
		{
			meshRenderer.material = this.resultMaterial;
		}
		meshFilter.mesh = this._mesh;
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0004ECD0 File Offset: 0x0004CED0
	private bool _collectMaterialTriangles(Mesh m, MB_MeshBaker.MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map)
	{
		int num = m.subMeshCount;
		if (sharedMaterials.Length < num)
		{
			num = sharedMaterials.Length;
		}
		dgo._submeshTris = new List<int>[num];
		dgo.targetSubmeshIdxs = new int[num];
		for (int i = 0; i < dgo._submeshTris.Length; i++)
		{
			dgo._submeshTris[i] = new List<int>();
		}
		for (int j = 0; j < num; j++)
		{
			if (this.doMultiMaterial)
			{
				if (!sourceMats2submeshIdx_map.Contains(sharedMaterials[j]))
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Object ",
						dgo.go,
						" has a material that was not found in the result materials maping. ",
						sharedMaterials[j]
					}));
					return false;
				}
				dgo.targetSubmeshIdxs[j] = (int)sourceMats2submeshIdx_map[sharedMaterials[j]];
			}
			else
			{
				dgo.targetSubmeshIdxs[j] = 0;
			}
			List<int> list = dgo._submeshTris[j];
			int[] triangles = m.GetTriangles(j);
			for (int k = 0; k < triangles.Length; k++)
			{
				list.Add(triangles[k]);
			}
			if (MB_MeshBaker.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Collecting triangles for: ",
					dgo.go.name,
					" submesh:",
					j,
					" maps to submesh:",
					dgo.targetSubmeshIdxs[j],
					" added:",
					triangles.Length
				}));
			}
		}
		return true;
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0004EE58 File Offset: 0x0004D058
	private bool _collectOutOfBoundsUVRects(Mesh m, MB_MeshBaker.MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map)
	{
		int num = 1;
		if (this.doMultiMaterial)
		{
			num = this.resultMaterials.Length;
		}
		dgo.obUVRects = new Rect[num];
		for (int i = 0; i < dgo.obUVRects.Length; i++)
		{
			dgo.obUVRects[i] = new Rect(0f, 0f, 1f, 1f);
		}
		int num2 = m.subMeshCount;
		if (sharedMaterials.Length < num2)
		{
			num2 = sharedMaterials.Length;
		}
		for (int j = 0; j < num2; j++)
		{
			int submeshIndex = 0;
			if (this.doMultiMaterial)
			{
				if (!sourceMats2submeshIdx_map.Contains(sharedMaterials[j]))
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Object ",
						dgo.go,
						" has a material in sharedMaterials that was not found in the material to rect map. ",
						sharedMaterials[j],
						" numKeys ",
						sourceMats2submeshIdx_map.Keys.Count
					}));
					return false;
				}
				submeshIndex = (int)sourceMats2submeshIdx_map[sharedMaterials[j]];
			}
			Rect rect = default(Rect);
			MB_Utility.hasOutOfBoundsUVs(m, ref rect, submeshIndex);
			dgo.obUVRects[dgo.targetSubmeshIdxs[j]] = rect;
		}
		return true;
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0004EF9C File Offset: 0x0004D19C
	private bool _addToCombined(GameObject[] goToAdd, GameObject[] goToDelete, bool disableRendererInSource)
	{
		if (goToAdd == null)
		{
			goToAdd = this.empty;
		}
		if (goToDelete == null)
		{
			goToDelete = this.empty;
		}
		if (this._mesh == null)
		{
			this._mesh = new Mesh();
		}
		if (this.mat2rect_map.Keys.Count == 0)
		{
			this._initialize();
		}
		int num = 1;
		if (this.doMultiMaterial)
		{
			num = this.resultMaterials.Length;
		}
		if (MB_MeshBaker.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"_addToCombined objs adding:",
				goToAdd.Length,
				" objs deleting:",
				goToDelete.Length,
				" fixOutOfBounds:",
				this.fixOutOfBoundsUVs,
				" doMultiMaterial:",
				this.doMultiMaterial
			}));
		}
		OrderedDictionary orderedDictionary = null;
		if (this.doMultiMaterial)
		{
			orderedDictionary = new OrderedDictionary();
			for (int i = 0; i < num; i++)
			{
				MB_MultiMaterial mb_MultiMaterial = this.resultMaterials[i];
				for (int j = 0; j < mb_MultiMaterial.sourceMaterials.Count; j++)
				{
					if (mb_MultiMaterial.sourceMaterials[j] == null)
					{
						Debug.LogError("Found null material in source materials for combined mesh materials " + i);
						return false;
					}
					if (!orderedDictionary.Contains(mb_MultiMaterial.sourceMaterials[j]))
					{
						orderedDictionary.Add(mb_MultiMaterial.sourceMaterials[j], i);
					}
				}
			}
		}
		if (this.submeshTris.Length == 0)
		{
			this.submeshTris = new int[num][];
			for (int k = 0; k < this.submeshTris.Length; k++)
			{
				this.submeshTris[k] = new int[0];
			}
		}
		int num2 = 0;
		int[] array = new int[num];
		for (int l = 0; l < goToDelete.Length; l++)
		{
			MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject;
			if (this.instance2combined_map.TryGetValue(goToDelete[l], out mb_DynamicGameObject))
			{
				num2 += mb_DynamicGameObject.numVerts;
				for (int m = 0; m < mb_DynamicGameObject.submeshNumTris.Length; m++)
				{
					array[m] += mb_DynamicGameObject.submeshNumTris[m];
				}
			}
			else
			{
				Debug.LogWarning("Trying to delete an object that is not in combined mesh");
			}
		}
		List<MB_MeshBaker.MB_DynamicGameObject> list = new List<MB_MeshBaker.MB_DynamicGameObject>();
		int num3 = 0;
		int[] array2 = new int[num];
		for (int n = 0; n < goToAdd.Length; n++)
		{
			if (!this.instance2combined_map.ContainsKey(goToAdd[n]))
			{
				MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject2 = new MB_MeshBaker.MB_DynamicGameObject();
				GameObject gameObject = goToAdd[n];
				Material[] gomaterials = MB_Utility.GetGOMaterials(gameObject);
				if (gomaterials == null)
				{
					Debug.LogError("Object " + gameObject.name + " does not have a Renderer");
					goToAdd[n] = null;
				}
				else
				{
					Mesh mesh = MB_Utility.GetMesh(gameObject, false);
					if (mesh == null)
					{
						Debug.LogError("Object " + gameObject.name + " MeshFilter or SkinedMeshRenderer had no mesh");
						goToAdd[n] = null;
					}
					Rect[] array3 = new Rect[gomaterials.Length];
					for (int num4 = 0; num4 < gomaterials.Length; num4++)
					{
						if (!this.mat2rect_map.TryGetValue(gomaterials[num4], out array3[num4]))
						{
							Debug.LogError(string.Concat(new object[]
							{
								"Object ",
								gameObject.name,
								" has an unknown material ",
								gomaterials[num4],
								". Try baking textures"
							}));
							goToAdd[n] = null;
						}
					}
					if (goToAdd[n] != null)
					{
						mb_DynamicGameObject2.go = goToAdd[n];
						mb_DynamicGameObject2.uvRects = array3;
						mb_DynamicGameObject2.sharedMesh = mesh;
						mb_DynamicGameObject2.numVerts = mesh.vertexCount;
						if (!this._collectMaterialTriangles(mesh, mb_DynamicGameObject2, gomaterials, orderedDictionary))
						{
							return false;
						}
						mb_DynamicGameObject2.submeshNumTris = new int[num];
						mb_DynamicGameObject2.submeshTriIdxs = new int[num];
						if (this.fixOutOfBoundsUVs && !this._collectOutOfBoundsUVRects(mesh, mb_DynamicGameObject2, gomaterials, orderedDictionary))
						{
							return false;
						}
						list.Add(mb_DynamicGameObject2);
						num3 += mb_DynamicGameObject2.numVerts;
						for (int num5 = 0; num5 < mb_DynamicGameObject2._submeshTris.Length; num5++)
						{
							array2[mb_DynamicGameObject2.targetSubmeshIdxs[num5]] += mb_DynamicGameObject2._submeshTris[num5].Count;
						}
					}
				}
			}
			else
			{
				Debug.LogWarning("Object " + goToAdd[n].name + " has already been added to " + base.name);
				goToAdd[n] = null;
			}
		}
		for (int num6 = 0; num6 < goToAdd.Length; num6++)
		{
			if (goToAdd[num6] != null && disableRendererInSource)
			{
				MB_Utility.DisableRendererInSource(goToAdd[num6]);
			}
		}
		int num7 = this.verts.Length + num3 - num2;
		int[] array4 = new int[num];
		if (MB_MeshBaker.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Verts adding:",
				num3,
				" deleting:",
				num2
			}));
		}
		if (MB_MeshBaker.VERBOSE)
		{
			Debug.Log("Submeshes:" + array4.Length);
		}
		for (int num8 = 0; num8 < array4.Length; num8++)
		{
			array4[num8] = this.submeshTris[num8].Length + array2[num8] - array[num8];
			if (MB_MeshBaker.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"    submesh :",
					num8,
					" already contains:",
					this.submeshTris[num8].Length,
					" trisAdded:",
					array2[num8],
					" trisDeleted:",
					array[num8]
				}));
			}
		}
		if (num7 > 65534)
		{
			Debug.LogError("Cannot add objects. Resulting mesh will have more than 64k vertices .");
			return false;
		}
		Vector3[] array5 = new Vector3[num7];
		Vector3[] destinationArray = new Vector3[num7];
		Vector4[] destinationArray2 = new Vector4[num7];
		Vector2[] array6 = new Vector2[num7];
		Vector2[] destinationArray3 = new Vector2[num7];
		Vector2[] destinationArray4 = new Vector2[num7];
		Color[] destinationArray5 = new Color[num7];
		int[][] array7 = new int[num][];
		for (int num9 = 0; num9 < array7.Length; num9++)
		{
			array7[num9] = new int[array4[num9]];
		}
		for (int num10 = 0; num10 < goToDelete.Length; num10++)
		{
			MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject3;
			if (this.instance2combined_map.TryGetValue(goToDelete[num10], out mb_DynamicGameObject3))
			{
				mb_DynamicGameObject3._beingDeleted = true;
			}
		}
		this.objectsInCombinedMesh.Sort();
		int num11 = 0;
		int[] array8 = new int[num];
		int num12 = 0;
		for (int num13 = 0; num13 < this.objectsInCombinedMesh.Count; num13++)
		{
			MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject4 = this.objectsInCombinedMesh[num13];
			if (!mb_DynamicGameObject4._beingDeleted)
			{
				if (MB_MeshBaker.VERBOSE)
				{
					Debug.Log("Copying obj in combined arrays idx:" + num13);
				}
				Array.Copy(this.verts, mb_DynamicGameObject4.vertIdx, array5, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.normals, mb_DynamicGameObject4.vertIdx, destinationArray, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.tangents, mb_DynamicGameObject4.vertIdx, destinationArray2, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.uvs, mb_DynamicGameObject4.vertIdx, array6, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.uv1s, mb_DynamicGameObject4.vertIdx, destinationArray3, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.uv2s, mb_DynamicGameObject4.vertIdx, destinationArray4, num11, mb_DynamicGameObject4.numVerts);
				Array.Copy(this.colors, mb_DynamicGameObject4.vertIdx, destinationArray5, num11, mb_DynamicGameObject4.numVerts);
				for (int num14 = 0; num14 < num; num14++)
				{
					int[] array9 = this.submeshTris[num14];
					int num15 = mb_DynamicGameObject4.submeshTriIdxs[num14];
					int num16 = mb_DynamicGameObject4.submeshNumTris[num14];
					if (MB_MeshBaker.VERBOSE)
					{
						Debug.Log(string.Concat(new object[]
						{
							"    Adjusting submesh triangles submesh:",
							num14,
							" startIdx:",
							num15,
							" num:",
							num16
						}));
					}
					for (int num17 = num15; num17 < num15 + num16; num17++)
					{
						array9[num17] -= num12;
					}
					Array.Copy(array9, num15, array7[num14], array8[num14], num16);
				}
				mb_DynamicGameObject4.vertIdx = num11;
				for (int num18 = 0; num18 < array8.Length; num18++)
				{
					mb_DynamicGameObject4.submeshTriIdxs[num18] = array8[num18];
					array8[num18] += mb_DynamicGameObject4.submeshNumTris[num18];
				}
				num11 += mb_DynamicGameObject4.numVerts;
			}
			else
			{
				if (MB_MeshBaker.VERBOSE)
				{
					Debug.Log("Not copying obj: " + num13);
				}
				num12 += mb_DynamicGameObject4.numVerts;
			}
		}
		for (int num19 = this.objectsInCombinedMesh.Count - 1; num19 >= 0; num19--)
		{
			if (this.objectsInCombinedMesh[num19]._beingDeleted)
			{
				this.instance2combined_map.Remove(this.objectsInCombinedMesh[num19].go);
				this.objectsInCombinedMesh.RemoveAt(num19);
			}
		}
		this.verts = array5;
		this.normals = destinationArray;
		this.tangents = destinationArray2;
		this.uvs = array6;
		this.uv1s = destinationArray3;
		this.uv2s = destinationArray4;
		this.colors = destinationArray5;
		this.submeshTris = array7;
		for (int num20 = 0; num20 < list.Count; num20++)
		{
			MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject5 = list[num20];
			GameObject go = mb_DynamicGameObject5.go;
			int num21 = num11;
			Mesh sharedMesh = mb_DynamicGameObject5.sharedMesh;
			Matrix4x4 localToWorldMatrix = go.transform.localToWorldMatrix;
			Quaternion rotation = go.transform.rotation;
			array5 = sharedMesh.vertices;
			Vector3[] array10 = sharedMesh.normals;
			Vector4[] array11 = sharedMesh.tangents;
			for (int num22 = 0; num22 < array5.Length; num22++)
			{
				array5[num22] = localToWorldMatrix.MultiplyPoint(array5[num22]);
				array10[num22] = rotation * array10[num22];
				float w = array11[num22].w;
				array11[num22] = rotation * array11[num22];
				array11[num22].w = w;
			}
			int num23 = sharedMesh.subMeshCount;
			if (mb_DynamicGameObject5.uvRects.Length < num23)
			{
				Debug.LogWarning("Mesh " + mb_DynamicGameObject5.go.name + " has more submeshes than materials");
				num23 = mb_DynamicGameObject5.uvRects.Length;
			}
			else if (mb_DynamicGameObject5.uvRects.Length > num23)
			{
				Debug.LogWarning("Mesh " + mb_DynamicGameObject5.go.name + " has fewer submeshes than materials");
			}
			array6 = sharedMesh.uv;
			int[] array12 = new int[array6.Length];
			for (int num24 = 0; num24 < array12.Length; num24++)
			{
				array12[num24] = -1;
			}
			bool flag = false;
			Rect rect = default(Rect);
			for (int num25 = 0; num25 < mb_DynamicGameObject5._submeshTris.Length; num25++)
			{
				List<int> list2 = mb_DynamicGameObject5._submeshTris[num25];
				Rect rect2 = mb_DynamicGameObject5.uvRects[num25];
				if (this.fixOutOfBoundsUVs)
				{
					rect = mb_DynamicGameObject5.obUVRects[mb_DynamicGameObject5.targetSubmeshIdxs[num25]];
				}
				for (int num26 = 0; num26 < list2.Count; num26++)
				{
					int num27 = list2[num26];
					if (array12[num27] == -1)
					{
						array12[num27] = num25;
						if (this.fixOutOfBoundsUVs)
						{
							array6[num27].x = array6[num27].x / rect.width - rect.x / rect.width;
							array6[num27].y = array6[num27].y / rect.height - rect.y / rect.height;
						}
						array6[num27].x = rect2.x + array6[num27].x * rect2.width;
						array6[num27].y = rect2.y + array6[num27].y * rect2.height;
					}
					if (array12[num27] != num25)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				Debug.LogWarning(mb_DynamicGameObject5.go.name + "has submeshes which share verticies. Adjusted uvs may not map correctly in combined atlas.");
			}
			array5.CopyTo(this.verts, num21);
			array10.CopyTo(this.normals, num21);
			array11.CopyTo(this.tangents, num21);
			array6.CopyTo(this.uvs, num21);
			sharedMesh.uv2.CopyTo(this.uv1s, num21);
			sharedMesh.uv2.CopyTo(this.uv2s, num21);
			sharedMesh.colors.CopyTo(this.colors, num21);
			for (int num28 = 0; num28 < array8.Length; num28++)
			{
				mb_DynamicGameObject5.submeshTriIdxs[num28] = array8[num28];
			}
			for (int num29 = 0; num29 < mb_DynamicGameObject5._submeshTris.Length; num29++)
			{
				List<int> list3 = mb_DynamicGameObject5._submeshTris[num29];
				for (int num30 = 0; num30 < list3.Count; num30++)
				{
					list3[num30] += num21;
				}
				int num31 = mb_DynamicGameObject5.targetSubmeshIdxs[num29];
				list3.CopyTo(this.submeshTris[num31], array8[num31]);
				mb_DynamicGameObject5.submeshNumTris[num31] += list3.Count;
				array8[num31] += list3.Count;
			}
			mb_DynamicGameObject5.vertIdx = num11;
			this.instance2combined_map.Add(go, mb_DynamicGameObject5);
			this.objectsInCombinedMesh.Add(mb_DynamicGameObject5);
			num11 += array5.Length;
			for (int num32 = 0; num32 < mb_DynamicGameObject5._submeshTris.Length; num32++)
			{
				mb_DynamicGameObject5._submeshTris[num32].Clear();
			}
			mb_DynamicGameObject5._submeshTris = null;
			if (MB_MeshBaker.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Added to combined:",
					mb_DynamicGameObject5.go.name,
					" verts:",
					array5.Length
				}));
			}
		}
		return true;
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0004FEE4 File Offset: 0x0004E0E4
	public void ApplyAll()
	{
		this.Apply(true, true, true, true, true, true, true, true);
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0004FF00 File Offset: 0x0004E100
	public void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2)
	{
		if (this._mesh != null)
		{
			if (this._mesh.vertexCount != this.verts.Length)
			{
				this._mesh.Clear(false);
			}
			else if (triangles)
			{
				this._mesh.Clear();
			}
			if (vertices)
			{
				this._mesh.vertices = this.verts;
			}
			if (triangles)
			{
				this._mesh.triangles = this.submeshTris[0];
				if (this.doMultiMaterial)
				{
					this._mesh.subMeshCount = this.submeshTris.Length;
					for (int i = 0; i < this.submeshTris.Length; i++)
					{
						this._mesh.SetTriangles(this.submeshTris[i], i);
					}
				}
			}
			if (normals)
			{
				this._mesh.normals = this.normals;
			}
			if (tangents)
			{
				this._mesh.tangents = this.tangents;
			}
			if (uvs)
			{
				this._mesh.uv = this.uvs;
			}
			if (colors)
			{
				this._mesh.colors = this.colors;
			}
			if (uv1)
			{
				this._mesh.uv2 = this.uv1s;
			}
			if (uv2)
			{
				this._mesh.uv2 = this.uv2s;
			}
			if (triangles || vertices)
			{
				this._mesh.RecalculateBounds();
			}
		}
		else
		{
			Debug.LogError("Need to add objects to this meshbaker before calling Apply");
		}
	}

	// Token: 0x060008A1 RID: 2209 RVA: 0x00050088 File Offset: 0x0004E288
	public void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true)
	{
		this._updateGameObjects(gos, recalcBounds);
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x00050094 File Offset: 0x0004E294
	private void _updateGameObjects(GameObject[] gos, bool recalcBounds)
	{
		for (int i = 0; i < gos.Length; i++)
		{
			this._updateGameObject(gos[i], false);
		}
		if (recalcBounds)
		{
			this._mesh.RecalculateBounds();
		}
	}

	// Token: 0x060008A3 RID: 2211 RVA: 0x000500D0 File Offset: 0x0004E2D0
	private void _updateGameObject(GameObject go, bool recalcBounds)
	{
		MB_MeshBaker.MB_DynamicGameObject mb_DynamicGameObject;
		if (!this.instance2combined_map.TryGetValue(go, out mb_DynamicGameObject))
		{
			Debug.LogError("Object " + go.name + " has not been added to " + base.name);
			return;
		}
		Mesh sharedMesh = mb_DynamicGameObject.sharedMesh;
		if (mb_DynamicGameObject.numVerts != sharedMesh.vertexCount)
		{
			Debug.LogError("Object " + go.name + " source mesh has been modified since being added");
			return;
		}
		Matrix4x4 localToWorldMatrix = go.transform.localToWorldMatrix;
		Quaternion rotation = go.transform.rotation;
		Vector3[] vertices = sharedMesh.vertices;
		Vector3[] array = sharedMesh.normals;
		Vector4[] array2 = sharedMesh.tangents;
		for (int i = 0; i < vertices.Length; i++)
		{
			int num = mb_DynamicGameObject.vertIdx + i;
			this.verts[num] = localToWorldMatrix.MultiplyPoint3x4(vertices[i]);
			this.normals[num] = rotation * array[i];
			float w = array2[i].w;
			this.tangents[num] = rotation * array2[i];
			this.tangents[num].w = w;
		}
	}

	// Token: 0x060008A4 RID: 2212 RVA: 0x0005023C File Offset: 0x0004E43C
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource = true, bool fixOutOfBoundUVs = false)
	{
		if (gos != null)
		{
			for (int i = 0; i < gos.Length; i++)
			{
				for (int j = i + 1; j < gos.Length; j++)
				{
					if (gos[i] == gos[j])
					{
						Debug.LogError("GameObject " + gos[i] + "appears twice in list of game objects to add");
						return null;
					}
				}
			}
		}
		if (deleteGOs != null)
		{
			for (int k = 0; k < deleteGOs.Length; k++)
			{
				for (int l = k + 1; l < deleteGOs.Length; l++)
				{
					if (deleteGOs[k] == deleteGOs[l])
					{
						Debug.LogError("GameObject " + deleteGOs[k] + "appears twice in list of game objects to delete");
						return null;
					}
				}
			}
		}
		if (!this._addToCombined(gos, deleteGOs, disableRendererInSource))
		{
			Debug.LogError("Failed to add/delete objects to combined mesh");
		}
		return this._mesh;
	}

	// Token: 0x060008A5 RID: 2213 RVA: 0x0005031C File Offset: 0x0004E51C
	private void updateMaterialToRectMapping(MB_AtlasesAndRects[] newMeshs)
	{
		this.mat2rect_map.Clear();
		List<Material> list = new List<Material>();
		List<Rect> list2 = new List<Rect>();
		foreach (MB_AtlasesAndRects mb_AtlasesAndRects in newMeshs)
		{
			Dictionary<Material, Rect> dictionary = mb_AtlasesAndRects.mat2rect_map;
			foreach (Material material in dictionary.Keys)
			{
				list.Add(material);
				list2.Add(dictionary[material]);
				this.mat2rect_map.Add(material, dictionary[material]);
			}
		}
		this.materials = list.ToArray();
		this.prefabUVRects = list2.ToArray();
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x000503FC File Offset: 0x0004E5FC
	public void DestroyMesh()
	{
		if (this._mesh != null)
		{
			MB_Utility.Destroy(this._mesh);
			this._mesh = null;
		}
		this.verts = new Vector3[0];
		this.normals = new Vector3[0];
		this.tangents = new Vector4[0];
		this.uvs = new Vector2[0];
		this.uv1s = new Vector2[0];
		this.uv2s = new Vector2[0];
		this.colors = new Color[0];
		this.submeshTris = new int[0][];
		this.objectsInCombinedMesh.Clear();
		this.instance2combined_map.Clear();
	}

	// Token: 0x04000684 RID: 1668
	private static bool VERBOSE;

	// Token: 0x04000685 RID: 1669
	[HideInInspector]
	public GameObject resultPrefab;

	// Token: 0x04000686 RID: 1670
	[HideInInspector]
	public bool doMultiMaterial;

	// Token: 0x04000687 RID: 1671
	[HideInInspector]
	public bool fixOutOfBoundsUVs;

	// Token: 0x04000688 RID: 1672
	[HideInInspector]
	public Material resultMaterial;

	// Token: 0x04000689 RID: 1673
	public MB_MultiMaterial[] resultMaterials = new MB_MultiMaterial[0];

	// Token: 0x0400068A RID: 1674
	[HideInInspector]
	public int atlasPadding = 1;

	// Token: 0x0400068B RID: 1675
	[HideInInspector]
	public bool resizePowerOfTwoTextures = true;

	// Token: 0x0400068C RID: 1676
	[HideInInspector]
	public bool disableSourceRenderers = true;

	// Token: 0x0400068D RID: 1677
	[HideInInspector]
	public MB_OutputOptions outputOption;

	// Token: 0x0400068E RID: 1678
	public List<string> customShaderPropNames = new List<string>();

	// Token: 0x0400068F RID: 1679
	public List<GameObject> objsToMesh;

	// Token: 0x04000690 RID: 1680
	[SerializeField]
	private Rect[] prefabUVRects = new Rect[0];

	// Token: 0x04000691 RID: 1681
	[SerializeField]
	private Material[] materials = new Material[0];

	// Token: 0x04000692 RID: 1682
	private Dictionary<Material, Rect> mat2rect_map = new Dictionary<Material, Rect>();

	// Token: 0x04000693 RID: 1683
	private List<MB_MeshBaker.MB_DynamicGameObject> objectsInCombinedMesh = new List<MB_MeshBaker.MB_DynamicGameObject>();

	// Token: 0x04000694 RID: 1684
	private Dictionary<GameObject, MB_MeshBaker.MB_DynamicGameObject> instance2combined_map = new Dictionary<GameObject, MB_MeshBaker.MB_DynamicGameObject>();

	// Token: 0x04000695 RID: 1685
	private Vector3[] verts = new Vector3[0];

	// Token: 0x04000696 RID: 1686
	private Vector3[] normals = new Vector3[0];

	// Token: 0x04000697 RID: 1687
	private Vector4[] tangents = new Vector4[0];

	// Token: 0x04000698 RID: 1688
	private Vector2[] uvs = new Vector2[0];

	// Token: 0x04000699 RID: 1689
	private Vector2[] uv1s = new Vector2[0];

	// Token: 0x0400069A RID: 1690
	private Vector2[] uv2s = new Vector2[0];

	// Token: 0x0400069B RID: 1691
	private Color[] colors = new Color[0];

	// Token: 0x0400069C RID: 1692
	private int[][] submeshTris = new int[0][];

	// Token: 0x0400069D RID: 1693
	private Mesh _mesh;

	// Token: 0x0400069E RID: 1694
	private GameObject[] empty = new GameObject[0];

	// Token: 0x020000EF RID: 239
	public class MB_DynamicGameObject : IComparable<MB_MeshBaker.MB_DynamicGameObject>
	{
		// Token: 0x060008A8 RID: 2216 RVA: 0x000504CC File Offset: 0x0004E6CC
		public int CompareTo(MB_MeshBaker.MB_DynamicGameObject b)
		{
			return this.vertIdx - b.vertIdx;
		}

		// Token: 0x0400069F RID: 1695
		public GameObject go;

		// Token: 0x040006A0 RID: 1696
		public int vertIdx;

		// Token: 0x040006A1 RID: 1697
		public int numVerts;

		// Token: 0x040006A2 RID: 1698
		public int[] submeshTriIdxs;

		// Token: 0x040006A3 RID: 1699
		public int[] submeshNumTris;

		// Token: 0x040006A4 RID: 1700
		public Rect[] obUVRects;

		// Token: 0x040006A5 RID: 1701
		public int[] targetSubmeshIdxs;

		// Token: 0x040006A6 RID: 1702
		public Rect[] uvRects;

		// Token: 0x040006A7 RID: 1703
		public List<int>[] _submeshTris;

		// Token: 0x040006A8 RID: 1704
		public Mesh sharedMesh;

		// Token: 0x040006A9 RID: 1705
		public bool _beingDeleted;

		// Token: 0x040006AA RID: 1706
		public int _triangleIdxAdjustment;

		// Token: 0x040006AB RID: 1707
		public Rect obUVRect = new Rect(0f, 0f, 1f, 1f);
	}
}
