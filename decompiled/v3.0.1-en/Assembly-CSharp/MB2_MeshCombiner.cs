using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

// Token: 0x020000DF RID: 223
[Serializable]
public class MB2_MeshCombiner
{
	// Token: 0x170000BF RID: 191
	// (get) Token: 0x060007D7 RID: 2007 RVA: 0x000470F0 File Offset: 0x000452F0
	// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000470F8 File Offset: 0x000452F8
	public string name
	{
		get
		{
			return this.__name;
		}
		set
		{
			this.__name = value;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00047104 File Offset: 0x00045304
	// (set) Token: 0x060007DA RID: 2010 RVA: 0x0004710C File Offset: 0x0004530C
	public MB2_TextureBakeResults textureBakeResults
	{
		get
		{
			return this.__textureBakeResults;
		}
		set
		{
			if (this.objectsInCombinedMesh.Count > 0 && this.__textureBakeResults != value && this.__textureBakeResults != null)
			{
				Debug.LogWarning("If material bake result is changed then objects currently in combined mesh may be invalid.");
			}
			this.__textureBakeResults = value;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060007DB RID: 2011 RVA: 0x00047160 File Offset: 0x00045360
	// (set) Token: 0x060007DC RID: 2012 RVA: 0x00047168 File Offset: 0x00045368
	public Renderer targetRenderer
	{
		get
		{
			return this.__targetRenderer;
		}
		set
		{
			this.__targetRenderer = value;
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060007DD RID: 2013 RVA: 0x00047174 File Offset: 0x00045374
	// (set) Token: 0x060007DE RID: 2014 RVA: 0x0004717C File Offset: 0x0004537C
	public MB_RenderType renderType
	{
		get
		{
			return this.__renderType;
		}
		set
		{
			if (value == MB_RenderType.skinnedMeshRenderer && this.__renderType == MB_RenderType.meshRenderer && this.boneWeights.Length != this.verts.Length)
			{
				Debug.LogError("Can't set the render type to SkinnedMeshRenderer without clearing the mesh first. Try deleteing the CombinedMesh scene object.");
			}
			this.__renderType = value;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060007DF RID: 2015 RVA: 0x000471C4 File Offset: 0x000453C4
	// (set) Token: 0x060007E0 RID: 2016 RVA: 0x000471CC File Offset: 0x000453CC
	public MB2_OutputOptions outputOption
	{
		get
		{
			return this.__outputOption;
		}
		set
		{
			this.__outputOption = value;
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060007E1 RID: 2017 RVA: 0x000471D8 File Offset: 0x000453D8
	// (set) Token: 0x060007E2 RID: 2018 RVA: 0x000471E0 File Offset: 0x000453E0
	public MB2_LightmapOptions lightmapOption
	{
		get
		{
			return this.__lightmapOption;
		}
		set
		{
			if (this.objectsInCombinedMesh.Count > 0 && this.__lightmapOption != value)
			{
				Debug.LogWarning("Can't change lightmap option once objects are in the combined mesh.");
			}
			this.__lightmapOption = value;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0004721C File Offset: 0x0004541C
	// (set) Token: 0x060007E4 RID: 2020 RVA: 0x00047224 File Offset: 0x00045424
	public bool doNorm
	{
		get
		{
			return this.__doNorm;
		}
		set
		{
			this.__doNorm = value;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00047230 File Offset: 0x00045430
	// (set) Token: 0x060007E6 RID: 2022 RVA: 0x00047238 File Offset: 0x00045438
	public bool doTan
	{
		get
		{
			return this.__doTan;
		}
		set
		{
			this.__doTan = value;
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060007E7 RID: 2023 RVA: 0x00047244 File Offset: 0x00045444
	// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0004724C File Offset: 0x0004544C
	public bool doCol
	{
		get
		{
			return this.__doCol;
		}
		set
		{
			this.__doCol = value;
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060007E9 RID: 2025 RVA: 0x00047258 File Offset: 0x00045458
	// (set) Token: 0x060007EA RID: 2026 RVA: 0x00047260 File Offset: 0x00045460
	public bool doUV
	{
		get
		{
			return this.__doUV;
		}
		set
		{
			this.__doUV = value;
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060007EB RID: 2027 RVA: 0x0004726C File Offset: 0x0004546C
	// (set) Token: 0x060007EC RID: 2028 RVA: 0x00047274 File Offset: 0x00045474
	public bool doUV1
	{
		get
		{
			return this.__doUV1;
		}
		set
		{
			this.__doUV1 = value;
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x00047280 File Offset: 0x00045480
	public bool doUV2()
	{
		return this.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged || this.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping;
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0004729C File Offset: 0x0004549C
	public int GetNumObjectsInCombined()
	{
		return this.objectsInCombinedMesh.Count;
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x000472AC File Offset: 0x000454AC
	public List<GameObject> GetObjectsInCombined()
	{
		List<GameObject> list = new List<GameObject>();
		list.AddRange(this.objectsInCombinedMesh);
		return list;
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x000472CC File Offset: 0x000454CC
	public Mesh GetMesh()
	{
		if (this._mesh == null)
		{
			this._mesh = new Mesh();
		}
		return this._mesh;
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x000472FC File Offset: 0x000454FC
	public void DetatchMesh()
	{
		this._mesh = null;
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x00047308 File Offset: 0x00045508
	public Transform[] GetBones()
	{
		return this.bones;
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x00047310 File Offset: 0x00045510
	public int GetLightmapIndex()
	{
		if (this.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout || this.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
		{
			return this.lightmapIndex;
		}
		return -1;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x00047334 File Offset: 0x00045534
	public int GetNumVerticesFor(GameObject go)
	{
		MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject = null;
		if (this.instance2combined_map.TryGetValue(go, out mb_DynamicGameObject))
		{
			return mb_DynamicGameObject.numVerts;
		}
		return -1;
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x00047360 File Offset: 0x00045560
	private void _initialize()
	{
		if (this.objectsInCombinedMesh.Count == 0)
		{
			this.lightmapIndex = -1;
		}
		if (this._mesh == null)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("_initialize Creating new Mesh");
			}
			this._mesh = new Mesh();
		}
		if (this.instance2combined_map.Keys.Count != this.objectsInCombinedMesh.Count)
		{
			this.instance2combined_map.Clear();
			for (int i = 0; i < this.objectsInCombinedMesh.Count; i++)
			{
				this.instance2combined_map.Add(this.objectsInCombinedMesh[i], this.mbDynamicObjectsInCombinedMesh[i]);
			}
			this.boneWeights = this._mesh.boneWeights;
			this.submeshTris = new int[this._mesh.subMeshCount][];
			for (int j = 0; j < this.submeshTris.Length; j++)
			{
				this.submeshTris[j] = this._mesh.GetTriangles(j);
			}
		}
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00047474 File Offset: 0x00045674
	private bool _collectMaterialTriangles(Mesh m, MB2_MeshCombiner.MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map)
	{
		int num = m.subMeshCount;
		if (sharedMaterials.Length < num)
		{
			num = sharedMaterials.Length;
		}
		dgo._submeshTris = new List<int>[num];
		dgo.targetSubmeshIdxs = new int[num];
		for (int i = 0; i < num; i++)
		{
			dgo._submeshTris[i] = new List<int>();
			if (this.textureBakeResults.doMultiMaterial)
			{
				if (!sourceMats2submeshIdx_map.Contains(sharedMaterials[i]))
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Object ",
						dgo.go,
						" has a material that was not found in the result materials maping. ",
						sharedMaterials[i]
					}));
					return false;
				}
				dgo.targetSubmeshIdxs[i] = (int)sourceMats2submeshIdx_map[sharedMaterials[i]];
			}
			else
			{
				dgo.targetSubmeshIdxs[i] = 0;
			}
			List<int> list = dgo._submeshTris[i];
			int[] triangles = m.GetTriangles(i);
			for (int j = 0; j < triangles.Length; j++)
			{
				list.Add(triangles[j]);
			}
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Collecting triangles for: ",
					dgo.go.name,
					" submesh:",
					i,
					" maps to submesh:",
					dgo.targetSubmeshIdxs[i],
					" added:",
					triangles.Length
				}));
			}
		}
		return true;
	}

	// Token: 0x060007F7 RID: 2039 RVA: 0x000475E4 File Offset: 0x000457E4
	private bool _collectOutOfBoundsUVRects2(Mesh m, MB2_MeshCombiner.MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map)
	{
		if (this.textureBakeResults == null)
		{
			Debug.LogError("Need to bake textures into combined material");
			return false;
		}
		int num = m.subMeshCount;
		if (sharedMaterials.Length < num)
		{
			num = sharedMaterials.Length;
		}
		dgo.obUVRects = new Rect[num];
		for (int i = 0; i < dgo.obUVRects.Length; i++)
		{
			dgo.obUVRects[i] = new Rect(0f, 0f, 1f, 1f);
		}
		for (int j = 0; j < num; j++)
		{
			Rect rect = default(Rect);
			MB_Utility.hasOutOfBoundsUVs(m, ref rect, j);
			dgo.obUVRects[j] = rect;
		}
		return true;
	}

	// Token: 0x060007F8 RID: 2040 RVA: 0x000476A8 File Offset: 0x000458A8
	private bool _validateTextureBakeResults()
	{
		if (this.textureBakeResults == null)
		{
			Debug.LogError("Material Bake Results is null. Can't combine meshes.");
			return false;
		}
		if (this.textureBakeResults.materials == null || this.textureBakeResults.materials.Length == 0)
		{
			Debug.LogError("Material Bake Results has no materials in material to uvRect map. Try baking materials. Can't combine meshes.");
			return false;
		}
		if (this.textureBakeResults.doMultiMaterial)
		{
			if (this.textureBakeResults.resultMaterials == null || this.textureBakeResults.resultMaterials.Length == 0)
			{
				Debug.LogError("Material Bake Results has no result materials. Try baking materials. Can't combine meshes.");
				return false;
			}
		}
		else if (this.textureBakeResults.resultMaterial == null)
		{
			Debug.LogError("Material Bake Results has no result material. Try baking materials. Can't combine meshes.");
			return false;
		}
		return true;
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00047768 File Offset: 0x00045968
	private bool _validateMeshFlags()
	{
		if (this.objectsInCombinedMesh.Count > 0 && ((!this._doNorm && this.doNorm) || (!this._doTan && this.doTan) || (!this._doCol && this.doCol) || (!this._doUV && this.doUV) || (!this._doUV1 && this.doUV1)))
		{
			Debug.LogError("The channels have changed. There are already objects in the combined mesh that were added with a different set of channels.");
			return false;
		}
		this._doNorm = this.doNorm;
		this._doTan = this.doTan;
		this._doCol = this.doCol;
		this._doUV = this.doUV;
		this._doUV1 = this.doUV1;
		return true;
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x00047840 File Offset: 0x00045A40
	private bool getIsGameObjectActive(GameObject g)
	{
		return g.activeInHierarchy;
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00047848 File Offset: 0x00045A48
	private bool _addToCombined(GameObject[] goToAdd, GameObject[] goToDelete, bool disableRendererInSource)
	{
		MB2_MeshCombiner.<_addToCombined>c__AnonStorey18E <_addToCombined>c__AnonStorey18E = new MB2_MeshCombiner.<_addToCombined>c__AnonStorey18E();
		if (!this._validateTextureBakeResults())
		{
			return false;
		}
		if (!this._validateMeshFlags())
		{
			return false;
		}
		if (this.outputOption != MB2_OutputOptions.bakeMeshAssetsInPlace && this.renderType == MB_RenderType.skinnedMeshRenderer && (this.targetRenderer == null || !(this.__targetRenderer is SkinnedMeshRenderer)))
		{
			Debug.LogError("Target renderer must be set and must be a SkinnedMeshRenderer");
			return false;
		}
		if (goToAdd == null)
		{
			<_addToCombined>c__AnonStorey18E._goToAdd = this.empty;
		}
		else
		{
			<_addToCombined>c__AnonStorey18E._goToAdd = (GameObject[])goToAdd.Clone();
		}
		GameObject[] array;
		if (goToDelete == null)
		{
			array = this.empty;
		}
		else
		{
			array = (GameObject[])goToDelete.Clone();
		}
		if (this._mesh == null)
		{
			this.DestroyMesh();
		}
		Dictionary<Material, Rect> mat2RectMap = this.textureBakeResults.GetMat2RectMap();
		this._initialize();
		int num = 1;
		Dictionary<Shader, int> dictionary = new Dictionary<Shader, int>();
		if (this.textureBakeResults.doMultiMaterial)
		{
			num = 0;
			foreach (GameObject gameObject in goToAdd)
			{
				foreach (Material material in gameObject.GetComponent<Renderer>().sharedMaterials)
				{
					if (!dictionary.ContainsKey(material.shader))
					{
						dictionary[material.shader] = num;
						num++;
					}
				}
			}
		}
		if (MB2_MeshCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"_addToCombined objs adding:",
				<_addToCombined>c__AnonStorey18E._goToAdd.Length,
				" objs deleting:",
				array.Length,
				" fixOutOfBounds:",
				this.textureBakeResults.fixOutOfBoundsUVs,
				" doMultiMaterial:",
				this.textureBakeResults.doMultiMaterial,
				" disableRenderersInSource:",
				disableRendererInSource
			}));
		}
		OrderedDictionary orderedDictionary = null;
		if (this.textureBakeResults.doMultiMaterial)
		{
			orderedDictionary = new OrderedDictionary();
			for (int k = 0; k < this.textureBakeResults.resultMaterials.Length; k++)
			{
				MB_MultiMaterial mb_MultiMaterial = this.textureBakeResults.resultMaterials[k];
				for (int l = 0; l < mb_MultiMaterial.sourceMaterials.Count; l++)
				{
					if (!orderedDictionary.Contains(mb_MultiMaterial.sourceMaterials[l]) && dictionary.ContainsKey(mb_MultiMaterial.sourceMaterials[l].shader))
					{
						orderedDictionary.Add(mb_MultiMaterial.sourceMaterials[l], dictionary[mb_MultiMaterial.sourceMaterials[l].shader]);
					}
				}
			}
		}
		if (this.submeshTris.Length != num)
		{
			this.submeshTris = new int[num][];
			for (int m = 0; m < this.submeshTris.Length; m++)
			{
				this.submeshTris[m] = new int[0];
			}
		}
		int num2 = 0;
		int num3 = 0;
		int[] array2 = new int[num];
		for (int n = 0; n < array.Length; n++)
		{
			MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject;
			if (this.instance2combined_map.TryGetValue(array[n], out mb_DynamicGameObject))
			{
				num2 += mb_DynamicGameObject.numVerts;
				if (this.renderType == MB_RenderType.skinnedMeshRenderer)
				{
					num3 += mb_DynamicGameObject.numBones;
				}
				for (int num4 = 0; num4 < mb_DynamicGameObject.submeshNumTris.Length; num4++)
				{
					array2[num4] += mb_DynamicGameObject.submeshNumTris[num4];
				}
			}
			else
			{
				Debug.LogWarning("Trying to delete an object that is not in combined mesh");
			}
		}
		List<MB2_MeshCombiner.MB_DynamicGameObject> list = new List<MB2_MeshCombiner.MB_DynamicGameObject>();
		int num5 = 0;
		int num6 = 0;
		int[] array3 = new int[num];
		int i;
		for (i = 0; i < <_addToCombined>c__AnonStorey18E._goToAdd.Length; i++)
		{
			if (!this.instance2combined_map.ContainsKey(<_addToCombined>c__AnonStorey18E._goToAdd[i]) || Array.Find<GameObject>(array, (GameObject o) => o == <_addToCombined>c__AnonStorey18E._goToAdd[i]))
			{
				MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject2 = new MB2_MeshCombiner.MB_DynamicGameObject();
				GameObject gameObject2 = <_addToCombined>c__AnonStorey18E._goToAdd[i];
				Material[] gomaterials = MB_Utility.GetGOMaterials(gameObject2);
				if (gomaterials == null)
				{
					Debug.LogError("Object " + gameObject2.name + " does not have a Renderer");
					<_addToCombined>c__AnonStorey18E._goToAdd[i] = null;
					return false;
				}
				Mesh mesh = MB_Utility.GetMesh(gameObject2, false);
				if (mesh == null)
				{
					Debug.LogError("Object " + gameObject2.name + " MeshFilter or SkinedMeshRenderer had no mesh");
					<_addToCombined>c__AnonStorey18E._goToAdd[i] = null;
					return false;
				}
				Rect[] array4 = new Rect[gomaterials.Length];
				for (int num7 = 0; num7 < gomaterials.Length; num7++)
				{
					if (!mat2RectMap.TryGetValue(gomaterials[num7], out array4[num7]))
					{
						<_addToCombined>c__AnonStorey18E._goToAdd[i] = null;
					}
				}
				if (<_addToCombined>c__AnonStorey18E._goToAdd[i] != null)
				{
					mb_DynamicGameObject2.go = <_addToCombined>c__AnonStorey18E._goToAdd[i];
					mb_DynamicGameObject2.uvRects = array4;
					mb_DynamicGameObject2.sharedMesh = mesh;
					mb_DynamicGameObject2.numVerts = mesh.vertexCount;
					Renderer renderer = MB_Utility.GetRenderer(mb_DynamicGameObject2.go);
					mb_DynamicGameObject2.numBones = this._getNumBones(renderer);
					if (this.lightmapIndex == -1)
					{
						this.lightmapIndex = renderer.lightmapIndex;
					}
					if (this.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
					{
						if (this.lightmapIndex != renderer.lightmapIndex)
						{
						}
						if (!this.getIsGameObjectActive(mb_DynamicGameObject2.go))
						{
							Debug.LogWarning("Object " + gameObject2.name + " is inactive. Can only get lightmap index of active objects.");
						}
						if (renderer.lightmapIndex == -1)
						{
						}
					}
					mb_DynamicGameObject2.lightmapIndex = renderer.lightmapIndex;
					mb_DynamicGameObject2.lightmapTilingOffset = renderer.lightmapScaleOffset;
					if (!this._collectMaterialTriangles(mesh, mb_DynamicGameObject2, gomaterials, orderedDictionary))
					{
						return false;
					}
					mb_DynamicGameObject2.submeshNumTris = new int[num];
					mb_DynamicGameObject2.submeshTriIdxs = new int[num];
					if (this.textureBakeResults.fixOutOfBoundsUVs && !this._collectOutOfBoundsUVRects2(mesh, mb_DynamicGameObject2, gomaterials, orderedDictionary))
					{
						return false;
					}
					list.Add(mb_DynamicGameObject2);
					num5 += mb_DynamicGameObject2.numVerts;
					if (this.renderType == MB_RenderType.skinnedMeshRenderer)
					{
						num6 += mb_DynamicGameObject2.numBones;
					}
					for (int num8 = 0; num8 < mb_DynamicGameObject2._submeshTris.Length; num8++)
					{
						array3[mb_DynamicGameObject2.targetSubmeshIdxs[num8]] += mb_DynamicGameObject2._submeshTris[num8].Count;
					}
				}
			}
			else
			{
				Debug.LogWarning("Object " + <_addToCombined>c__AnonStorey18E._goToAdd[i].name + " has already been added");
				<_addToCombined>c__AnonStorey18E._goToAdd[i] = null;
			}
		}
		for (int num9 = 0; num9 < <_addToCombined>c__AnonStorey18E._goToAdd.Length; num9++)
		{
			if (<_addToCombined>c__AnonStorey18E._goToAdd[num9] != null && disableRendererInSource)
			{
				MB_Utility.DisableRendererInSource(<_addToCombined>c__AnonStorey18E._goToAdd[num9]);
			}
		}
		int num10 = this.verts.Length + num5 - num2;
		int num11 = this.bindPoses.Length + num6 - num3;
		int[] array5 = new int[num];
		if (MB2_MeshCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"Verts adding:",
				num5,
				" deleting:",
				num2
			}));
		}
		if (MB2_MeshCombiner.VERBOSE)
		{
			Debug.Log("Submeshes:" + array5.Length);
		}
		for (int num12 = 0; num12 < array5.Length; num12++)
		{
			array5[num12] = this.submeshTris[num12].Length + array3[num12] - array2[num12];
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"    submesh :",
					num12,
					" already contains:",
					this.submeshTris[num12].Length,
					" trisAdded:",
					array3[num12],
					" trisDeleted:",
					array2[num12]
				}));
			}
		}
		if (num10 > 65534)
		{
			Debug.LogError("Cannot add objects. Resulting mesh will have more than 64k vertices .");
			return false;
		}
		Vector3[] destinationArray = null;
		Vector4[] destinationArray2 = null;
		Vector2[] array6 = null;
		Vector2[] array7 = null;
		Vector2[] array8 = null;
		Color[] array9 = null;
		Vector3[] array10 = new Vector3[num10];
		if (this._doNorm)
		{
			destinationArray = new Vector3[num10];
		}
		if (this._doTan)
		{
			destinationArray2 = new Vector4[num10];
		}
		if (this._doUV)
		{
			array6 = new Vector2[num10];
		}
		if (this._doUV1)
		{
			array7 = new Vector2[num10];
		}
		if (this.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged || this.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
		{
			array8 = new Vector2[num10];
		}
		if (this._doCol)
		{
			array9 = new Color[num10];
		}
		BoneWeight[] array11 = new BoneWeight[num10];
		Matrix4x4[] array12 = new Matrix4x4[num11];
		Transform[] array13 = new Transform[num11];
		int[][] array14 = new int[num][];
		for (int num13 = 0; num13 < array14.Length; num13++)
		{
			array14[num13] = new int[array5[num13]];
		}
		for (int num14 = 0; num14 < array.Length; num14++)
		{
			MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject3;
			if (this.instance2combined_map.TryGetValue(array[num14], out mb_DynamicGameObject3))
			{
				mb_DynamicGameObject3._beingDeleted = true;
			}
		}
		this.mbDynamicObjectsInCombinedMesh.Sort();
		int num15 = 0;
		int num16 = 0;
		int[] array15 = new int[num];
		int num17 = 0;
		int num18 = 0;
		for (int num19 = 0; num19 < this.mbDynamicObjectsInCombinedMesh.Count; num19++)
		{
			MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject4 = this.mbDynamicObjectsInCombinedMesh[num19];
			if (!mb_DynamicGameObject4._beingDeleted)
			{
				if (MB2_MeshCombiner.VERBOSE)
				{
					Debug.Log("Copying obj in combined arrays idx:" + num19);
				}
				Array.Copy(this.verts, mb_DynamicGameObject4.vertIdx, array10, num15, mb_DynamicGameObject4.numVerts);
				if (this._doNorm)
				{
					Array.Copy(this.normals, mb_DynamicGameObject4.vertIdx, destinationArray, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this._doTan)
				{
					Array.Copy(this.tangents, mb_DynamicGameObject4.vertIdx, destinationArray2, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this._doUV)
				{
					Array.Copy(this.uvs, mb_DynamicGameObject4.vertIdx, array6, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this._doUV1)
				{
					Array.Copy(this.uv1s, mb_DynamicGameObject4.vertIdx, array7, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this.doUV2())
				{
					Array.Copy(this.uv2s, mb_DynamicGameObject4.vertIdx, array8, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this._doCol)
				{
					Array.Copy(this.colors, mb_DynamicGameObject4.vertIdx, array9, num15, mb_DynamicGameObject4.numVerts);
				}
				if (this.renderType == MB_RenderType.skinnedMeshRenderer)
				{
					for (int num20 = mb_DynamicGameObject4.vertIdx; num20 < mb_DynamicGameObject4.vertIdx + mb_DynamicGameObject4.numVerts; num20++)
					{
						this.boneWeights[num20].boneIndex0 = this.boneWeights[num20].boneIndex0 - num18;
						this.boneWeights[num20].boneIndex1 = this.boneWeights[num20].boneIndex1 - num18;
						this.boneWeights[num20].boneIndex2 = this.boneWeights[num20].boneIndex2 - num18;
						this.boneWeights[num20].boneIndex3 = this.boneWeights[num20].boneIndex3 - num18;
					}
					Array.Copy(this.boneWeights, mb_DynamicGameObject4.vertIdx, array11, num15, mb_DynamicGameObject4.numVerts);
				}
				Array.Copy(this.bindPoses, mb_DynamicGameObject4.bonesIdx, array12, num16, mb_DynamicGameObject4.numBones);
				Array.Copy(this.bones, mb_DynamicGameObject4.bonesIdx, array13, num16, mb_DynamicGameObject4.numBones);
				for (int num21 = 0; num21 < num; num21++)
				{
					int[] array16 = this.submeshTris[num21];
					int num22 = mb_DynamicGameObject4.submeshTriIdxs[num21];
					int num23 = mb_DynamicGameObject4.submeshNumTris[num21];
					if (MB2_MeshCombiner.VERBOSE)
					{
						Debug.Log(string.Concat(new object[]
						{
							"    Adjusting submesh triangles submesh:",
							num21,
							" startIdx:",
							num22,
							" num:",
							num23
						}));
					}
					for (int num24 = num22; num24 < num22 + num23; num24++)
					{
						array16[num24] -= num17;
					}
					Array.Copy(array16, num22, array14[num21], array15[num21], num23);
				}
				mb_DynamicGameObject4.bonesIdx = num16;
				mb_DynamicGameObject4.vertIdx = num15;
				for (int num25 = 0; num25 < array15.Length; num25++)
				{
					mb_DynamicGameObject4.submeshTriIdxs[num25] = array15[num25];
					array15[num25] += mb_DynamicGameObject4.submeshNumTris[num25];
				}
				num16 += mb_DynamicGameObject4.numBones;
				num15 += mb_DynamicGameObject4.numVerts;
			}
			else
			{
				if (MB2_MeshCombiner.VERBOSE)
				{
					Debug.Log("Not copying obj: " + num19);
				}
				num17 += mb_DynamicGameObject4.numVerts;
				num18 += mb_DynamicGameObject4.numBones;
			}
		}
		for (int num26 = this.mbDynamicObjectsInCombinedMesh.Count - 1; num26 >= 0; num26--)
		{
			if (this.mbDynamicObjectsInCombinedMesh[num26]._beingDeleted)
			{
				this.instance2combined_map.Remove(this.mbDynamicObjectsInCombinedMesh[num26].go);
				this.objectsInCombinedMesh.RemoveAt(num26);
				this.mbDynamicObjectsInCombinedMesh.RemoveAt(num26);
			}
		}
		this.verts = array10;
		if (this._doNorm)
		{
			this.normals = destinationArray;
		}
		if (this._doTan)
		{
			this.tangents = destinationArray2;
		}
		if (this._doUV)
		{
			this.uvs = array6;
		}
		if (this._doUV1)
		{
			this.uv1s = array7;
		}
		if (this.doUV2())
		{
			this.uv2s = array8;
		}
		if (this._doCol)
		{
			this.colors = array9;
		}
		if (this.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			this.boneWeights = array11;
		}
		this.bindPoses = array12;
		this.bones = array13;
		this.submeshTris = array14;
		for (int num27 = 0; num27 < list.Count; num27++)
		{
			MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject5 = list[num27];
			GameObject go = mb_DynamicGameObject5.go;
			int num28 = num15;
			int num29 = num16;
			Mesh sharedMesh = mb_DynamicGameObject5.sharedMesh;
			Matrix4x4 localToWorldMatrix = go.transform.localToWorldMatrix;
			Quaternion rotation = go.transform.rotation;
			array10 = sharedMesh.vertices;
			Vector3[] array17 = null;
			Vector4[] array18 = null;
			if (this._doNorm)
			{
				array17 = this._getMeshNormals(sharedMesh);
			}
			if (this._doTan)
			{
				array18 = this._getMeshTangents(sharedMesh);
			}
			if (this.renderType != MB_RenderType.skinnedMeshRenderer)
			{
				for (int num30 = 0; num30 < array10.Length; num30++)
				{
					array10[num30] = localToWorldMatrix.MultiplyPoint(array10[num30]);
					if (this._doNorm)
					{
						array17[num30] = rotation * array17[num30];
					}
					if (this._doTan)
					{
						float w = array18[num30].w;
						array18[num30] = rotation * array18[num30];
						array18[num30].w = w;
					}
				}
			}
			if (this._doNorm)
			{
				array17.CopyTo(this.normals, num28);
			}
			if (this._doTan)
			{
				array18.CopyTo(this.tangents, num28);
			}
			array10.CopyTo(this.verts, num28);
			int num31 = sharedMesh.subMeshCount;
			if (mb_DynamicGameObject5.uvRects.Length < num31)
			{
				Debug.LogWarning("Mesh " + mb_DynamicGameObject5.go.name + " has more submeshes than materials");
				num31 = mb_DynamicGameObject5.uvRects.Length;
			}
			else if (mb_DynamicGameObject5.uvRects.Length > num31)
			{
				Debug.LogWarning("Mesh " + mb_DynamicGameObject5.go.name + " has fewer submeshes than materials");
			}
			if (this._doUV)
			{
				array6 = this._getMeshUVs(sharedMesh);
				int[] array19 = new int[array6.Length];
				for (int num32 = 0; num32 < array19.Length; num32++)
				{
					array19[num32] = -1;
				}
				bool flag = false;
				Rect rect = default(Rect);
				for (int num33 = 0; num33 < mb_DynamicGameObject5._submeshTris.Length; num33++)
				{
					List<int> list2 = mb_DynamicGameObject5._submeshTris[num33];
					if (list2.Count != 0)
					{
						Rect rect2 = mb_DynamicGameObject5.uvRects[num33];
						if (this.textureBakeResults.fixOutOfBoundsUVs)
						{
							rect = mb_DynamicGameObject5.obUVRects[num33];
						}
						for (int num34 = 0; num34 < list2.Count; num34++)
						{
							int num35 = list2[num34];
							if (array19[num35] == -1)
							{
								array19[num35] = num33;
								if (this.textureBakeResults.fixOutOfBoundsUVs)
								{
									array6[num35].x = array6[num35].x / rect.width - rect.x / rect.width;
									array6[num35].y = array6[num35].y / rect.height - rect.y / rect.height;
								}
								array6[num35].x = rect2.x + array6[num35].x * rect2.width;
								array6[num35].y = rect2.y + array6[num35].y * rect2.height;
							}
							if (array19[num35] != num33)
							{
								flag = true;
							}
						}
					}
				}
				if (flag)
				{
					Debug.LogWarning(mb_DynamicGameObject5.go.name + "has submeshes which share verticies. Adjusted uvs may not map correctly in combined atlas.");
				}
				array6.CopyTo(this.uvs, num28);
			}
			if (this.doUV2())
			{
				array8 = this._getMeshUV2s(sharedMesh);
				if (this.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
				{
					Vector4 lightmapTilingOffset = mb_DynamicGameObject5.lightmapTilingOffset;
					Vector2 vector = new Vector2(lightmapTilingOffset.x, lightmapTilingOffset.y);
					Vector2 a = new Vector2(lightmapTilingOffset.z, lightmapTilingOffset.w);
					for (int num36 = 0; num36 < array8.Length; num36++)
					{
						Vector2 b;
						b.x = vector.x * array8[num36].x;
						b.y = vector.y * array8[num36].y;
						array8[num36] = a + b;
					}
				}
				array8.CopyTo(this.uv2s, num28);
			}
			if (this._doUV1)
			{
				array7 = this._getMeshUV1s(sharedMesh);
				array7.CopyTo(this.uv1s, num28);
			}
			if (this._doCol)
			{
				array9 = this._getMeshColors(sharedMesh);
				array9.CopyTo(this.colors, num28);
			}
			if (this.renderType == MB_RenderType.skinnedMeshRenderer)
			{
				Renderer renderer2 = MB_Utility.GetRenderer(mb_DynamicGameObject5.go);
				array13 = this._getBones(renderer2);
				array13.CopyTo(this.bones, num29);
				array12 = this._getBindPoses(renderer2);
				array12.CopyTo(this.bindPoses, num29);
				array11 = this._getBoneWeights(renderer2, mb_DynamicGameObject5.numVerts);
				for (int num37 = 0; num37 < array11.Length; num37++)
				{
					array11[num37].boneIndex0 = array11[num37].boneIndex0 + num29;
					array11[num37].boneIndex1 = array11[num37].boneIndex1 + num29;
					array11[num37].boneIndex2 = array11[num37].boneIndex2 + num29;
					array11[num37].boneIndex3 = array11[num37].boneIndex3 + num29;
				}
				array11.CopyTo(this.boneWeights, num28);
			}
			for (int num38 = 0; num38 < array15.Length; num38++)
			{
				mb_DynamicGameObject5.submeshTriIdxs[num38] = array15[num38];
			}
			for (int num39 = 0; num39 < mb_DynamicGameObject5._submeshTris.Length; num39++)
			{
				List<int> list3 = mb_DynamicGameObject5._submeshTris[num39];
				for (int num40 = 0; num40 < list3.Count; num40++)
				{
					list3[num40] += num28;
				}
				int num41 = mb_DynamicGameObject5.targetSubmeshIdxs[num39];
				list3.CopyTo(this.submeshTris[num41], array15[num41]);
				mb_DynamicGameObject5.submeshNumTris[num41] += list3.Count;
				array15[num41] += list3.Count;
			}
			mb_DynamicGameObject5.vertIdx = num15;
			mb_DynamicGameObject5.bonesIdx = num16;
			this.instance2combined_map.Add(go, mb_DynamicGameObject5);
			this.objectsInCombinedMesh.Add(go);
			this.mbDynamicObjectsInCombinedMesh.Add(mb_DynamicGameObject5);
			num15 += array10.Length;
			num16 += array12.Length;
			for (int num42 = 0; num42 < mb_DynamicGameObject5._submeshTris.Length; num42++)
			{
				mb_DynamicGameObject5._submeshTris[num42].Clear();
			}
			mb_DynamicGameObject5._submeshTris = null;
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Added to combined:",
					mb_DynamicGameObject5.go.name,
					" verts:",
					array10.Length
				}));
			}
		}
		return true;
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x00048F38 File Offset: 0x00047138
	private Color[] _getMeshColors(Mesh m)
	{
		Color[] array = m.colors;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no colors. Generating");
			}
			array = new Color[m.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Color.white;
			}
		}
		return array;
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00048FA8 File Offset: 0x000471A8
	private Vector3[] _getMeshNormals(Mesh m)
	{
		Vector3[] array = m.normals;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no normals. Generating");
			}
			Debug.LogWarning("Mesh " + m + " didn't have normals. Generating normals.");
			Mesh mesh = UnityEngine.Object.Instantiate<Mesh>(m);
			mesh.RecalculateNormals();
			array = mesh.normals;
			MB_Utility.Destroy(mesh);
		}
		return array;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00049014 File Offset: 0x00047214
	private Vector4[] _getMeshTangents(Mesh m)
	{
		Vector4[] array = m.tangents;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no tangents. Generating");
			}
			Debug.LogWarning("Mesh " + m + " didn't have tangents. Generating tangents.");
			Vector3[] vertices = m.vertices;
			Vector2[] array2 = this._getMeshUVs(m);
			Vector3[] array3 = this._getMeshNormals(m);
			array = new Vector4[m.vertexCount];
			for (int i = 0; i < m.subMeshCount; i++)
			{
				int[] triangles = m.GetTriangles(i);
				this._generateTangents(triangles, vertices, array2, array3, array);
			}
		}
		return array;
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x000490BC File Offset: 0x000472BC
	private Vector2[] _getMeshUVs(Mesh m)
	{
		Vector2[] array = m.uv;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no uvs. Generating");
			}
			Debug.LogWarning("Mesh " + m + " didn't have uvs. Generating uvs.");
			array = new Vector2[m.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._HALF_UV;
			}
		}
		return array;
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00049140 File Offset: 0x00047340
	private Vector2[] _getMeshUV1s(Mesh m)
	{
		Vector2[] array = m.uv2;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no uv1s. Generating");
			}
			Debug.LogWarning("Mesh " + m + " didn't have uv1s. Generating uv1s.");
			array = new Vector2[m.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._HALF_UV;
			}
		}
		return array;
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x000491C4 File Offset: 0x000473C4
	private Vector2[] _getMeshUV2s(Mesh m)
	{
		Vector2[] array = m.uv2;
		if (array.Length == 0)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Mesh " + m + " has no uv2s. Generating");
			}
			Debug.LogWarning(string.Concat(new object[]
			{
				"Mesh ",
				m,
				" didn't have uv2s. Lightmapping option was set to ",
				this.lightmapOption,
				" Generating uv2s."
			}));
			array = new Vector2[m.vertexCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this._HALF_UV;
			}
		}
		return array;
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x0004926C File Offset: 0x0004746C
	public void UpdateSkinnedMeshApproximateBounds()
	{
		if (this.outputOption == MB2_OutputOptions.bakeMeshAssetsInPlace)
		{
			Debug.LogWarning("Can't UpdateSkinnedMeshApproximateBounds when output type is bakeMeshAssetsInPlace");
			return;
		}
		if (this.bones.Length == 0)
		{
			Debug.LogWarning("No bones in SkinnedMeshRenderer. Could not UpdateSkinnedMeshApproximateBounds.");
			return;
		}
		if (this.targetRenderer == null)
		{
			Debug.LogWarning("Target Renderer is not set. No point in calling UpdateSkinnedMeshApproximateBounds.");
			return;
		}
		if (!this.__targetRenderer.GetType().Equals(typeof(SkinnedMeshRenderer)))
		{
			Debug.LogWarning("Target Renderer is not a SkinnedMeshRenderer. No point in calling UpdateSkinnedMeshApproximateBounds.");
			return;
		}
		SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)this.targetRenderer;
		Vector3 position = this.bones[0].position;
		Vector3 position2 = this.bones[0].position;
		for (int i = 1; i < this.bones.Length; i++)
		{
			Vector3 position3 = this.bones[i].position;
			if (position3.x < position2.x)
			{
				position2.x = position3.x;
			}
			if (position3.y < position2.y)
			{
				position2.y = position3.y;
			}
			if (position3.z < position2.z)
			{
				position2.z = position3.z;
			}
			if (position3.x > position.x)
			{
				position.x = position3.x;
			}
			if (position3.y > position.y)
			{
				position.y = position3.y;
			}
			if (position3.z > position.z)
			{
				position.z = position3.z;
			}
		}
		Vector3 v = (position + position2) / 2f;
		Vector3 v2 = position - position2;
		Matrix4x4 worldToLocalMatrix = skinnedMeshRenderer.worldToLocalMatrix;
		Bounds localBounds = new Bounds(worldToLocalMatrix * v, worldToLocalMatrix * v2);
		skinnedMeshRenderer.localBounds = localBounds;
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x00049460 File Offset: 0x00047660
	private int _getNumBones(Renderer r)
	{
		if (this.renderType != MB_RenderType.skinnedMeshRenderer)
		{
			return 0;
		}
		if (r is SkinnedMeshRenderer)
		{
			return ((SkinnedMeshRenderer)r).bones.Length;
		}
		if (r is MeshRenderer)
		{
			return 1;
		}
		Debug.LogError("Could not _getNumBones. Object does not have a renderer");
		return 0;
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x000494AC File Offset: 0x000476AC
	private Transform[] _getBones(Renderer r)
	{
		if (r is SkinnedMeshRenderer)
		{
			return ((SkinnedMeshRenderer)r).bones;
		}
		if (r is MeshRenderer)
		{
			return new Transform[]
			{
				r.transform
			};
		}
		Debug.LogError("Could not getBones. Object does not have a renderer");
		return null;
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x000494F8 File Offset: 0x000476F8
	private Matrix4x4[] _getBindPoses(Renderer r)
	{
		if (r is SkinnedMeshRenderer)
		{
			return ((SkinnedMeshRenderer)r).sharedMesh.bindposes;
		}
		if (r is MeshRenderer)
		{
			Matrix4x4 identity = Matrix4x4.identity;
			return new Matrix4x4[]
			{
				identity
			};
		}
		Debug.LogError("Could not _getBindPoses. Object does not have a renderer");
		return null;
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00049554 File Offset: 0x00047754
	private BoneWeight[] _getBoneWeights(Renderer r, int numVerts)
	{
		if (r is SkinnedMeshRenderer)
		{
			return ((SkinnedMeshRenderer)r).sharedMesh.boneWeights;
		}
		if (r is MeshRenderer)
		{
			BoneWeight boneWeight = default(BoneWeight);
			int num = 0;
			boneWeight.boneIndex3 = num;
			num = num;
			boneWeight.boneIndex2 = num;
			num = num;
			boneWeight.boneIndex1 = num;
			boneWeight.boneIndex0 = num;
			boneWeight.weight0 = 1f;
			float num2 = 0f;
			boneWeight.weight3 = num2;
			num2 = num2;
			boneWeight.weight2 = num2;
			boneWeight.weight1 = num2;
			BoneWeight[] array = new BoneWeight[numVerts];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = boneWeight;
			}
			return array;
		}
		Debug.LogError("Could not _getBoneWeights. Object does not have a renderer");
		return null;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00049620 File Offset: 0x00047820
	public void Apply()
	{
		bool flag = false;
		if (this.renderType == MB_RenderType.skinnedMeshRenderer)
		{
			flag = true;
		}
		this.Apply(true, true, this._doNorm, this._doTan, this._doUV, this._doCol, this._doUV1, this.doUV2(), flag);
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x0004966C File Offset: 0x0004786C
	[Obsolete("ApplyAll is deprecated, please use Apply instead.")]
	public void ApplyAll()
	{
		this.Apply(true, true, this._doNorm, this._doTan, this._doUV, this._doCol, this._doUV1, this.doUV2(), true);
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x000496A8 File Offset: 0x000478A8
	public void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2, bool bones = false)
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
			if (triangles && this.submeshTris.Length > 0)
			{
				this._mesh.triangles = this.submeshTris[0];
				if (this.textureBakeResults.doMultiMaterial)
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
				if (this._doNorm)
				{
					this._mesh.normals = this.normals;
				}
				else
				{
					Debug.LogError("normal flag was set in Apply but MeshBaker didn't generate normals");
				}
			}
			if (tangents)
			{
				if (this._doTan)
				{
					this._mesh.tangents = this.tangents;
				}
				else
				{
					Debug.LogError("tangent flag was set in Apply but MeshBaker didn't generate tangents");
				}
			}
			if (uvs)
			{
				if (this._doUV)
				{
					this._mesh.uv = this.uvs;
				}
				else
				{
					Debug.LogError("uv flag was set in Apply but MeshBaker didn't generate uvs");
				}
			}
			if (colors)
			{
				if (this._doCol)
				{
					this._mesh.colors = this.colors;
				}
				else
				{
					Debug.LogError("color flag was set in Apply but MeshBaker didn't generate colors");
				}
			}
			if (uv1)
			{
				if (this._doUV1)
				{
					this._mesh.uv2 = this.uv1s;
				}
				else
				{
					Debug.LogError("uv1 flag was set in Apply but MeshBaker didn't generate uv1s");
				}
			}
			if (uv2)
			{
				if (this.doUV2())
				{
					this._mesh.uv2 = this.uv2s;
				}
				else
				{
					Debug.LogError("uv2 flag was set in Apply but lightmapping option was set to " + this.lightmapOption);
				}
			}
			bool flag = false;
			if (this.renderType != MB_RenderType.skinnedMeshRenderer && this.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout && !flag)
			{
				Debug.LogError("Failed to generate new UV2 layout. Only works in editor.");
			}
			if (bones)
			{
				this._mesh.bindposes = this.bindPoses;
				this._mesh.boneWeights = this.boneWeights;
			}
			if (triangles || vertices)
			{
				this._mesh.RecalculateBounds();
			}
		}
		else
		{
			Debug.LogError("Need to add objects to this meshbaker before calling Apply or ApplyAll");
		}
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00049944 File Offset: 0x00047B44
	public void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true)
	{
		this._updateGameObjects(gos, recalcBounds);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00049950 File Offset: 0x00047B50
	private void _updateGameObjects(GameObject[] gos, bool recalcBounds)
	{
		this._initialize();
		for (int i = 0; i < gos.Length; i++)
		{
			this._updateGameObject(gos[i], false);
		}
		if (recalcBounds)
		{
			this._mesh.RecalculateBounds();
		}
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00049994 File Offset: 0x00047B94
	private void _updateGameObject(GameObject go, bool recalcBounds)
	{
		MB2_MeshCombiner.MB_DynamicGameObject mb_DynamicGameObject;
		if (!this.instance2combined_map.TryGetValue(go, out mb_DynamicGameObject))
		{
			Debug.LogError("Object " + go.name + " has not been added");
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
			if (this._doNorm)
			{
				this.normals[num] = rotation * array[i];
			}
			if (this._doTan)
			{
				float w = array2[i].w;
				this.tangents[num] = rotation * array2[i];
				this.tangents[num].w = w;
			}
		}
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00049B10 File Offset: 0x00047D10
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs)
	{
		return this.AddDeleteGameObjects(gos, deleteGOs, true, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00049B28 File Offset: 0x00047D28
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource)
	{
		return this.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00049B40 File Offset: 0x00047D40
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs)
	{
		if (gos != null)
		{
			for (int i = 0; i < gos.Length; i++)
			{
				if (gos[i] == null)
				{
					Debug.LogError("The " + i + "th object on the list of objects to combine is 'None'. Use Command-Delete on Mac OS X; Delete or Shift-Delete on Windows to remove this one element.");
					return null;
				}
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
					if (deleteGOs[k] == deleteGOs[l] && deleteGOs[k] != null)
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
			return null;
		}
		if (this.targetRenderer != null && this.outputOption != MB2_OutputOptions.bakeMeshAssetsInPlace)
		{
			if (this.renderType == MB_RenderType.skinnedMeshRenderer)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)this.targetRenderer;
				skinnedMeshRenderer.bones = this.bones;
				this.UpdateSkinnedMeshApproximateBounds();
			}
			this.targetRenderer.lightmapIndex = this.GetLightmapIndex();
		}
		return this._mesh;
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00049CB4 File Offset: 0x00047EB4
	public bool CombinedMeshContains(GameObject go)
	{
		return this.objectsInCombinedMesh.Contains(go);
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00049CC4 File Offset: 0x00047EC4
	private void _clearArrays()
	{
		this.verts = new Vector3[0];
		this.normals = new Vector3[0];
		this.tangents = new Vector4[0];
		this.uvs = new Vector2[0];
		this.uv1s = new Vector2[0];
		this.uv2s = new Vector2[0];
		this.colors = new Color[0];
		this.bones = new Transform[0];
		this.bindPoses = new Matrix4x4[0];
		this.boneWeights = new BoneWeight[0];
		this.submeshTris = new int[0][];
		this.mbDynamicObjectsInCombinedMesh.Clear();
		this.objectsInCombinedMesh.Clear();
		this.instance2combined_map.Clear();
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00049D78 File Offset: 0x00047F78
	public void ClearMesh()
	{
		if (this._mesh != null)
		{
			this._mesh.Clear(false);
		}
		else
		{
			this._mesh = new Mesh();
		}
		this._clearArrays();
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00049DB0 File Offset: 0x00047FB0
	public void DestroyMesh()
	{
		if (this._mesh != null)
		{
			if (MB2_MeshCombiner.VERBOSE)
			{
				Debug.Log("Destroying Mesh");
			}
			MB_Utility.Destroy(this._mesh);
		}
		this._mesh = new Mesh();
		this._clearArrays();
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x00049E00 File Offset: 0x00048000
	private void _generateTangents(int[] triangles, Vector3[] verts, Vector2[] uvs, Vector3[] normals, Vector4[] outTangents)
	{
		int num = triangles.Length;
		int num2 = verts.Length;
		Vector3[] array = new Vector3[num2];
		Vector3[] array2 = new Vector3[num2];
		for (int i = 0; i < num; i += 3)
		{
			int num3 = triangles[i];
			int num4 = triangles[i + 1];
			int num5 = triangles[i + 2];
			Vector3 vector = verts[num3];
			Vector3 vector2 = verts[num4];
			Vector3 vector3 = verts[num5];
			Vector2 vector4 = uvs[num3];
			Vector2 vector5 = uvs[num4];
			Vector2 vector6 = uvs[num5];
			float num6 = vector2.x - vector.x;
			float num7 = vector3.x - vector.x;
			float num8 = vector2.y - vector.y;
			float num9 = vector3.y - vector.y;
			float num10 = vector2.z - vector.z;
			float num11 = vector3.z - vector.z;
			float num12 = vector5.x - vector4.x;
			float num13 = vector6.x - vector4.x;
			float num14 = vector5.y - vector4.y;
			float num15 = vector6.y - vector4.y;
			float num16 = num12 * num15 - num13 * num14;
			if (num16 == 0f)
			{
				Debug.LogError("[MB2_MeshCombiner] Mesh contains degenerate UVs. This error usually means that an environment was atlassed without every mesh being marked to import tangents. This error means that normal mapping is going to be weird for the affected meshes");
				num16 = 1f;
			}
			float num17 = 1f / num16;
			Vector3 b = new Vector3((num15 * num6 - num14 * num7) * num17, (num15 * num8 - num14 * num9) * num17, (num15 * num10 - num14 * num11) * num17);
			Vector3 b2 = new Vector3((num12 * num7 - num13 * num6) * num17, (num12 * num9 - num13 * num8) * num17, (num12 * num11 - num13 * num10) * num17);
			array[num3] += b;
			array[num4] += b;
			array[num5] += b;
			array2[num3] += b2;
			array2[num4] += b2;
			array2[num5] += b2;
		}
		for (int j = 0; j < num2; j++)
		{
			Vector3 vector7 = normals[j];
			Vector3 vector8 = array[j];
			Vector3 normalized = (vector8 - vector7 * Vector3.Dot(vector7, vector8)).normalized;
			outTangents[j] = new Vector4(normalized.x, normalized.y, normalized.z);
			outTangents[j].w = ((Vector3.Dot(Vector3.Cross(vector7, vector8), array2[j]) >= 0f) ? 1f : -1f);
		}
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x0004A148 File Offset: 0x00048348
	public void SaveMeshsToAssetDatabase(string folderPath, string newFileNameBase)
	{
		Debug.LogError("Can only save meshes in the editor");
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x0004A154 File Offset: 0x00048354
	public void RebuildPrefab(GameObject prefabRoot)
	{
		Debug.LogError("Can only rebuild prefabs in the editor");
	}

	// Token: 0x0400060C RID: 1548
	private static bool VERBOSE;

	// Token: 0x0400060D RID: 1549
	[SerializeField]
	private bool _doNorm = true;

	// Token: 0x0400060E RID: 1550
	[SerializeField]
	private bool _doTan = true;

	// Token: 0x0400060F RID: 1551
	[SerializeField]
	private bool _doCol = true;

	// Token: 0x04000610 RID: 1552
	[SerializeField]
	private bool _doUV = true;

	// Token: 0x04000611 RID: 1553
	[SerializeField]
	private bool _doUV1 = true;

	// Token: 0x04000612 RID: 1554
	[SerializeField]
	private int lightmapIndex = -1;

	// Token: 0x04000613 RID: 1555
	[SerializeField]
	private List<GameObject> objectsInCombinedMesh = new List<GameObject>();

	// Token: 0x04000614 RID: 1556
	[SerializeField]
	private List<MB2_MeshCombiner.MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh = new List<MB2_MeshCombiner.MB_DynamicGameObject>();

	// Token: 0x04000615 RID: 1557
	private Dictionary<GameObject, MB2_MeshCombiner.MB_DynamicGameObject> instance2combined_map = new Dictionary<GameObject, MB2_MeshCombiner.MB_DynamicGameObject>();

	// Token: 0x04000616 RID: 1558
	[SerializeField]
	private Vector3[] verts = new Vector3[0];

	// Token: 0x04000617 RID: 1559
	[SerializeField]
	private Vector3[] normals = new Vector3[0];

	// Token: 0x04000618 RID: 1560
	[SerializeField]
	private Vector4[] tangents = new Vector4[0];

	// Token: 0x04000619 RID: 1561
	[SerializeField]
	private Vector2[] uvs = new Vector2[0];

	// Token: 0x0400061A RID: 1562
	[SerializeField]
	private Vector2[] uv1s = new Vector2[0];

	// Token: 0x0400061B RID: 1563
	[SerializeField]
	private Vector2[] uv2s = new Vector2[0];

	// Token: 0x0400061C RID: 1564
	[SerializeField]
	private Color[] colors = new Color[0];

	// Token: 0x0400061D RID: 1565
	[SerializeField]
	private Matrix4x4[] bindPoses = new Matrix4x4[0];

	// Token: 0x0400061E RID: 1566
	[SerializeField]
	private Transform[] bones = new Transform[0];

	// Token: 0x0400061F RID: 1567
	[SerializeField]
	private Mesh _mesh;

	// Token: 0x04000620 RID: 1568
	private int[][] submeshTris = new int[0][];

	// Token: 0x04000621 RID: 1569
	private BoneWeight[] boneWeights = new BoneWeight[0];

	// Token: 0x04000622 RID: 1570
	private GameObject[] empty = new GameObject[0];

	// Token: 0x04000623 RID: 1571
	[SerializeField]
	private string __name;

	// Token: 0x04000624 RID: 1572
	[SerializeField]
	private MB2_TextureBakeResults __textureBakeResults;

	// Token: 0x04000625 RID: 1573
	[SerializeField]
	private Renderer __targetRenderer;

	// Token: 0x04000626 RID: 1574
	[SerializeField]
	private MB_RenderType __renderType;

	// Token: 0x04000627 RID: 1575
	[SerializeField]
	private MB2_OutputOptions __outputOption;

	// Token: 0x04000628 RID: 1576
	[SerializeField]
	private MB2_LightmapOptions __lightmapOption;

	// Token: 0x04000629 RID: 1577
	[SerializeField]
	private bool __doNorm;

	// Token: 0x0400062A RID: 1578
	[SerializeField]
	private bool __doTan;

	// Token: 0x0400062B RID: 1579
	[SerializeField]
	private bool __doCol;

	// Token: 0x0400062C RID: 1580
	[SerializeField]
	private bool __doUV;

	// Token: 0x0400062D RID: 1581
	[SerializeField]
	private bool __doUV1;

	// Token: 0x0400062E RID: 1582
	private Vector2 _HALF_UV = new Vector2(0.5f, 0.5f);

	// Token: 0x020000E0 RID: 224
	[Serializable]
	private class MB_DynamicGameObject : IComparable<MB2_MeshCombiner.MB_DynamicGameObject>
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x0004A19C File Offset: 0x0004839C
		public int CompareTo(MB2_MeshCombiner.MB_DynamicGameObject b)
		{
			return this.vertIdx - b.vertIdx;
		}

		// Token: 0x0400062F RID: 1583
		public GameObject go;

		// Token: 0x04000630 RID: 1584
		public int vertIdx;

		// Token: 0x04000631 RID: 1585
		public int numVerts;

		// Token: 0x04000632 RID: 1586
		public int bonesIdx;

		// Token: 0x04000633 RID: 1587
		public int numBones;

		// Token: 0x04000634 RID: 1588
		public int lightmapIndex = -1;

		// Token: 0x04000635 RID: 1589
		public Vector4 lightmapTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		// Token: 0x04000636 RID: 1590
		public int[] submeshTriIdxs;

		// Token: 0x04000637 RID: 1591
		public int[] submeshNumTris;

		// Token: 0x04000638 RID: 1592
		public int[] targetSubmeshIdxs;

		// Token: 0x04000639 RID: 1593
		public Rect[] uvRects;

		// Token: 0x0400063A RID: 1594
		public Rect[] obUVRects;

		// Token: 0x0400063B RID: 1595
		public List<int>[] _submeshTris;

		// Token: 0x0400063C RID: 1596
		public Mesh sharedMesh;

		// Token: 0x0400063D RID: 1597
		public bool _beingDeleted;

		// Token: 0x0400063E RID: 1598
		public int _triangleIdxAdjustment;
	}
}
