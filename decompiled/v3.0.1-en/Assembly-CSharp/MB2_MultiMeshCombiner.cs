using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E2 RID: 226
[Serializable]
public class MB2_MultiMeshCombiner
{
	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06000828 RID: 2088 RVA: 0x0004A41C File Offset: 0x0004861C
	// (set) Token: 0x06000829 RID: 2089 RVA: 0x0004A424 File Offset: 0x00048624
	public int maxVertsInMesh
	{
		get
		{
			return this._maxVertsInMesh;
		}
		set
		{
			if (this.obj2MeshCombinerMap.Count > 0)
			{
				Debug.LogError("Can't set the max verts in meshes once there are objects in the mesh.");
				return;
			}
			this._maxVertsInMesh = value;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x0600082A RID: 2090 RVA: 0x0004A44C File Offset: 0x0004864C
	// (set) Token: 0x0600082B RID: 2091 RVA: 0x0004A454 File Offset: 0x00048654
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

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x0600082C RID: 2092 RVA: 0x0004A460 File Offset: 0x00048660
	// (set) Token: 0x0600082D RID: 2093 RVA: 0x0004A468 File Offset: 0x00048668
	public MB2_TextureBakeResults textureBakeResults
	{
		get
		{
			return this.__textureBakeResults;
		}
		set
		{
			this.__textureBakeResults = value;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x0600082E RID: 2094 RVA: 0x0004A474 File Offset: 0x00048674
	// (set) Token: 0x0600082F RID: 2095 RVA: 0x0004A47C File Offset: 0x0004867C
	public GameObject resultSceneObject
	{
		get
		{
			return this.__resultSceneObject;
		}
		set
		{
			this.__resultSceneObject = value;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000830 RID: 2096 RVA: 0x0004A488 File Offset: 0x00048688
	// (set) Token: 0x06000831 RID: 2097 RVA: 0x0004A490 File Offset: 0x00048690
	public MB_RenderType renderType
	{
		get
		{
			return this.__renderType;
		}
		set
		{
			this.__renderType = value;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000832 RID: 2098 RVA: 0x0004A49C File Offset: 0x0004869C
	// (set) Token: 0x06000833 RID: 2099 RVA: 0x0004A4A4 File Offset: 0x000486A4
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

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000834 RID: 2100 RVA: 0x0004A4B0 File Offset: 0x000486B0
	// (set) Token: 0x06000835 RID: 2101 RVA: 0x0004A4B8 File Offset: 0x000486B8
	public MB2_LightmapOptions lightmapOption
	{
		get
		{
			return this.__lightmapOption;
		}
		set
		{
			if (this.obj2MeshCombinerMap.Count > 0 && this.__lightmapOption != value)
			{
				Debug.LogWarning("Can't change lightmap option once objects are in the combined mesh.");
			}
			this.__lightmapOption = value;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000836 RID: 2102 RVA: 0x0004A4F4 File Offset: 0x000486F4
	// (set) Token: 0x06000837 RID: 2103 RVA: 0x0004A4FC File Offset: 0x000486FC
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

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000838 RID: 2104 RVA: 0x0004A508 File Offset: 0x00048708
	// (set) Token: 0x06000839 RID: 2105 RVA: 0x0004A510 File Offset: 0x00048710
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

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x0600083A RID: 2106 RVA: 0x0004A51C File Offset: 0x0004871C
	// (set) Token: 0x0600083B RID: 2107 RVA: 0x0004A524 File Offset: 0x00048724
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

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x0600083C RID: 2108 RVA: 0x0004A530 File Offset: 0x00048730
	// (set) Token: 0x0600083D RID: 2109 RVA: 0x0004A538 File Offset: 0x00048738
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

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x0600083E RID: 2110 RVA: 0x0004A544 File Offset: 0x00048744
	// (set) Token: 0x0600083F RID: 2111 RVA: 0x0004A54C File Offset: 0x0004874C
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

	// Token: 0x06000840 RID: 2112 RVA: 0x0004A558 File Offset: 0x00048758
	public int GetNumObjectsInCombined()
	{
		return this.obj2MeshCombinerMap.Count;
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x0004A568 File Offset: 0x00048768
	public int GetNumVerticesFor(GameObject go)
	{
		MB2_MultiMeshCombiner.CombinedMesh combinedMesh = null;
		if (this.obj2MeshCombinerMap.TryGetValue(go, out combinedMesh))
		{
			return combinedMesh.combinedMesh.GetNumVerticesFor(go);
		}
		return -1;
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0004A598 File Offset: 0x00048798
	public List<GameObject> GetObjectsInCombined()
	{
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			list.AddRange(this.meshCombiners[i].combinedMesh.GetObjectsInCombined());
		}
		return list;
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0004A5E4 File Offset: 0x000487E4
	public int GetLightmapIndex()
	{
		if (this.meshCombiners.Count > 0)
		{
			return this.meshCombiners[0].combinedMesh.GetLightmapIndex();
		}
		return -1;
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0004A610 File Offset: 0x00048810
	public bool CombinedMeshContains(GameObject go)
	{
		return this.obj2MeshCombinerMap.ContainsKey(go);
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0004A620 File Offset: 0x00048820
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

	// Token: 0x06000846 RID: 2118 RVA: 0x0004A6E0 File Offset: 0x000488E0
	public void Apply()
	{
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			if (this.meshCombiners[i].isDirty)
			{
				this.meshCombiners[i].combinedMesh.Apply();
				this.meshCombiners[i].isDirty = false;
			}
		}
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x0004A748 File Offset: 0x00048948
	public void Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool colors, bool uv1, bool uv2, bool bones = false)
	{
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			if (this.meshCombiners[i].isDirty)
			{
				this.meshCombiners[i].combinedMesh.Apply(triangles, vertices, normals, tangents, uvs, colors, uv1, uv2, bones);
				this.meshCombiners[i].isDirty = false;
			}
		}
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0004A7C0 File Offset: 0x000489C0
	public void UpdateGameObjects(GameObject[] gos, bool recalcBounds = true)
	{
		if (gos == null)
		{
			Debug.LogError("list of game objects cannot be null");
			return;
		}
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			this.meshCombiners[i].gosToUpdate.Clear();
		}
		for (int j = 0; j < gos.Length; j++)
		{
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh = null;
			this.obj2MeshCombinerMap.TryGetValue(gos[j], out combinedMesh);
			if (combinedMesh != null)
			{
				combinedMesh.gosToUpdate.Add(gos[j]);
			}
			else
			{
				Debug.LogWarning("Object " + gos[j] + " is not in the combined mesh.");
			}
		}
		for (int k = 0; k < this.meshCombiners.Count; k++)
		{
			if (this.meshCombiners[k].gosToUpdate.Count > 0)
			{
				GameObject[] gos2 = this.meshCombiners[k].gosToUpdate.ToArray();
				this.meshCombiners[k].combinedMesh.UpdateGameObjects(gos2, recalcBounds);
			}
		}
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0004A8D0 File Offset: 0x00048AD0
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs)
	{
		return this.AddDeleteGameObjects(gos, deleteGOs, true, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0004A8E8 File Offset: 0x00048AE8
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource)
	{
		return this.AddDeleteGameObjects(gos, deleteGOs, disableRendererInSource, this.textureBakeResults.fixOutOfBoundsUVs);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x0004A900 File Offset: 0x00048B00
	public Mesh AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs)
	{
		if (!this._validate(gos, deleteGOs))
		{
			return null;
		}
		if (MB2_MultiMeshCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"AddDeleteGameObjects adding:",
				gos.Length,
				" deleting:",
				deleteGOs.Length,
				" disableRendererInSource:",
				disableRendererInSource,
				" fixOutOfBoundUVs:",
				fixOutOfBoundUVs
			}));
		}
		this._distributeAmongBakers(gos, deleteGOs);
		return this._bakeStep1(gos, deleteGOs, disableRendererInSource, fixOutOfBoundUVs);
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x0004A994 File Offset: 0x00048B94
	private bool _validate(GameObject[] gos, GameObject[] deleteGOs)
	{
		this._validateTextureBakeResults();
		if (gos != null)
		{
			for (int i = 0; i < gos.Length; i++)
			{
				if (gos[i] == null)
				{
					Debug.LogError("The " + i + "th object on the list of objects to combine is 'None'. Use Command-Delete on Mac OS X; Delete or Shift-Delete on Windows to remove this one element.");
					return false;
				}
				for (int j = i + 1; j < gos.Length; j++)
				{
					if (gos[i] == gos[j])
					{
						Debug.LogError("GameObject " + gos[i] + "appears twice in list of game objects to add");
						return false;
					}
				}
				if (this.obj2MeshCombinerMap.ContainsKey(gos[i]))
				{
					bool flag = false;
					if (deleteGOs != null)
					{
						for (int k = 0; k < deleteGOs.Length; k++)
						{
							if (deleteGOs[k] == gos[i])
							{
								flag = true;
							}
						}
					}
					if (!flag)
					{
						Debug.LogError("GameObject " + gos[i] + " is already in the combined mesh");
						return false;
					}
				}
			}
		}
		if (deleteGOs != null)
		{
			for (int l = 0; l < deleteGOs.Length; l++)
			{
				for (int m = l + 1; m < deleteGOs.Length; m++)
				{
					if (deleteGOs[l] == deleteGOs[m] && deleteGOs[l] != null)
					{
						Debug.LogError("GameObject " + deleteGOs[l] + "appears twice in list of game objects to delete");
						return false;
					}
				}
				if (!this.obj2MeshCombinerMap.ContainsKey(deleteGOs[l]))
				{
					Debug.LogWarning("GameObject " + deleteGOs[l] + " on the list of objects to delete is not in the combined mesh.");
				}
			}
		}
		return true;
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0004AB2C File Offset: 0x00048D2C
	private void _distributeAmongBakers(GameObject[] gos, GameObject[] deleteGOs)
	{
		if (gos == null)
		{
			gos = MB2_MultiMeshCombiner.empty;
		}
		if (deleteGOs == null)
		{
			deleteGOs = MB2_MultiMeshCombiner.empty;
		}
		if (this.resultSceneObject == null)
		{
			this.resultSceneObject = new GameObject("CombinedMesh-" + this.name);
		}
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			this.meshCombiners[i].extraSpace = this._maxVertsInMesh - this.meshCombiners[i].combinedMesh.GetMesh().vertexCount;
		}
		for (int j = 0; j < deleteGOs.Length; j++)
		{
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh = null;
			if (this.obj2MeshCombinerMap.TryGetValue(deleteGOs[j], out combinedMesh))
			{
				if (MB2_MultiMeshCombiner.VERBOSE)
				{
					Debug.Log(string.Concat(new object[]
					{
						"Removing ",
						deleteGOs[j],
						" from meshCombiner ",
						this.meshCombiners.IndexOf(combinedMesh)
					}));
				}
				combinedMesh.numVertsInListToDelete += combinedMesh.combinedMesh.GetNumVerticesFor(deleteGOs[j]);
				combinedMesh.gosToDelete.Add(deleteGOs[j]);
			}
			else
			{
				Debug.LogWarning("Object " + deleteGOs[j] + " in the list of objects to delete is not in the combined mesh.");
			}
		}
		for (int k = 0; k < gos.Length; k++)
		{
			GameObject gameObject = gos[k];
			int vertexCount = MB_Utility.GetMesh(gameObject, false).vertexCount;
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh2 = null;
			for (int l = 0; l < this.meshCombiners.Count; l++)
			{
				if (this.meshCombiners[l].extraSpace + this.meshCombiners[l].numVertsInListToDelete - this.meshCombiners[l].numVertsInListToAdd > vertexCount)
				{
					combinedMesh2 = this.meshCombiners[l];
					if (MB2_MultiMeshCombiner.VERBOSE)
					{
						Debug.Log(string.Concat(new object[]
						{
							"Added ",
							gos[k],
							" to combinedMesh ",
							l
						}));
					}
					break;
				}
			}
			if (combinedMesh2 == null)
			{
				combinedMesh2 = new MB2_MultiMeshCombiner.CombinedMesh(this.maxVertsInMesh);
				this._setMBValues(combinedMesh2.combinedMesh);
				this.meshCombiners.Add(combinedMesh2);
				if (MB2_MultiMeshCombiner.VERBOSE)
				{
					Debug.Log("Created new combinedMesh");
				}
			}
			combinedMesh2.gosToAdd.Add(gameObject);
			combinedMesh2.numVertsInListToAdd += vertexCount;
		}
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x0004ADBC File Offset: 0x00048FBC
	private Mesh _bakeStep1(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource, bool fixOutOfBoundUVs)
	{
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh = this.meshCombiners[i];
			if (combinedMesh.combinedMesh.targetRenderer == null)
			{
				GameObject gameObject = MB_Utility.buildSceneMeshObject(this.resultSceneObject, combinedMesh.combinedMesh, combinedMesh.combinedMesh.GetMesh(), true);
				combinedMesh.combinedMesh.targetRenderer = gameObject.GetComponent<Renderer>();
			}
			else if (combinedMesh.combinedMesh.targetRenderer.transform.parent != this.resultSceneObject.transform)
			{
				Debug.LogError("targetRender objects must be children of resultSceneObject");
				return null;
			}
			if (combinedMesh.gosToAdd.Count > 0 || combinedMesh.gosToDelete.Count > 0)
			{
				combinedMesh.combinedMesh.AddDeleteGameObjects(combinedMesh.gosToAdd.ToArray(), combinedMesh.gosToDelete.ToArray(), disableRendererInSource, this.textureBakeResults.fixOutOfBoundsUVs);
			}
			Renderer targetRenderer = combinedMesh.combinedMesh.targetRenderer;
			if (targetRenderer is MeshRenderer)
			{
				MeshFilter component = targetRenderer.gameObject.GetComponent<MeshFilter>();
				component.sharedMesh = combinedMesh.combinedMesh.GetMesh();
			}
			else
			{
				SkinnedMeshRenderer skinnedMeshRenderer = (SkinnedMeshRenderer)targetRenderer;
				skinnedMeshRenderer.sharedMesh = combinedMesh.combinedMesh.GetMesh();
			}
		}
		for (int j = 0; j < this.meshCombiners.Count; j++)
		{
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh2 = this.meshCombiners[j];
			for (int k = 0; k < combinedMesh2.gosToDelete.Count; k++)
			{
				this.obj2MeshCombinerMap.Remove(combinedMesh2.gosToDelete[k]);
				if (combinedMesh2.gosToDelete[k] != null)
				{
				}
			}
		}
		for (int l = 0; l < this.meshCombiners.Count; l++)
		{
			MB2_MultiMeshCombiner.CombinedMesh combinedMesh3 = this.meshCombiners[l];
			for (int m = 0; m < combinedMesh3.gosToAdd.Count; m++)
			{
				this.obj2MeshCombinerMap.Add(combinedMesh3.gosToAdd[m], combinedMesh3);
			}
			if (combinedMesh3.gosToAdd.Count > 0 || combinedMesh3.gosToDelete.Count > 0)
			{
				combinedMesh3.gosToDelete.Clear();
				combinedMesh3.gosToAdd.Clear();
				combinedMesh3.numVertsInListToDelete = 0;
				combinedMesh3.numVertsInListToAdd = 0;
				combinedMesh3.isDirty = true;
			}
		}
		if (MB2_MultiMeshCombiner.VERBOSE)
		{
			string text = "Meshes in combined:";
			for (int n = 0; n < this.meshCombiners.Count; n++)
			{
				string text2 = text;
				text = string.Concat(new object[]
				{
					text2,
					" mesh",
					n,
					"(",
					this.meshCombiners[n].combinedMesh.GetObjectsInCombined().Count,
					")\n"
				});
			}
			text = text + "children in result: " + this.resultSceneObject.transform.childCount;
			Debug.Log(text);
		}
		if (this.meshCombiners.Count > 0)
		{
			return this.meshCombiners[0].combinedMesh.GetMesh();
		}
		return null;
	}

	// Token: 0x0600084F RID: 2127 RVA: 0x0004B13C File Offset: 0x0004933C
	public void ClearMesh()
	{
		this.DestroyMesh();
	}

	// Token: 0x06000850 RID: 2128 RVA: 0x0004B144 File Offset: 0x00049344
	public void DestroyMesh()
	{
		for (int i = 0; i < this.meshCombiners.Count; i++)
		{
			if (this.meshCombiners[i].combinedMesh.targetRenderer != null)
			{
				UnityEngine.Object.Destroy(this.meshCombiners[i].combinedMesh.targetRenderer.gameObject);
			}
			this.meshCombiners[i].combinedMesh.ClearMesh();
		}
		this.obj2MeshCombinerMap.Clear();
		this.meshCombiners.Clear();
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0004B1DC File Offset: 0x000493DC
	private void _setMBValues(MB2_MeshCombiner targ)
	{
		targ.renderType = this.renderType;
		targ.outputOption = MB2_OutputOptions.bakeIntoSceneObject;
		targ.lightmapOption = this.lightmapOption;
		targ.textureBakeResults = this.textureBakeResults;
		targ.doNorm = this.doNorm;
		targ.doTan = this.doTan;
		targ.doCol = this.doCol;
		targ.doUV = this.doUV;
		targ.doUV1 = this.doUV1;
	}

	// Token: 0x06000852 RID: 2130 RVA: 0x0004B250 File Offset: 0x00049450
	public void SaveMeshsToAssetDatabase(string folderPath, string newFileNameBase)
	{
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0004B254 File Offset: 0x00049454
	public void RebuildPrefab(GameObject prefabRoot)
	{
	}

	// Token: 0x04000640 RID: 1600
	private static bool VERBOSE = false;

	// Token: 0x04000641 RID: 1601
	private static GameObject[] empty = new GameObject[0];

	// Token: 0x04000642 RID: 1602
	private Dictionary<GameObject, MB2_MultiMeshCombiner.CombinedMesh> obj2MeshCombinerMap = new Dictionary<GameObject, MB2_MultiMeshCombiner.CombinedMesh>();

	// Token: 0x04000643 RID: 1603
	private List<MB2_MultiMeshCombiner.CombinedMesh> meshCombiners = new List<MB2_MultiMeshCombiner.CombinedMesh>();

	// Token: 0x04000644 RID: 1604
	[SerializeField]
	private int _maxVertsInMesh = 65535;

	// Token: 0x04000645 RID: 1605
	[SerializeField]
	private string __name;

	// Token: 0x04000646 RID: 1606
	[SerializeField]
	private MB2_TextureBakeResults __textureBakeResults;

	// Token: 0x04000647 RID: 1607
	[SerializeField]
	private GameObject __resultSceneObject;

	// Token: 0x04000648 RID: 1608
	[SerializeField]
	private MB_RenderType __renderType;

	// Token: 0x04000649 RID: 1609
	[SerializeField]
	private MB2_OutputOptions __outputOption;

	// Token: 0x0400064A RID: 1610
	[SerializeField]
	private MB2_LightmapOptions __lightmapOption;

	// Token: 0x0400064B RID: 1611
	[SerializeField]
	private bool __doNorm;

	// Token: 0x0400064C RID: 1612
	[SerializeField]
	private bool __doTan;

	// Token: 0x0400064D RID: 1613
	[SerializeField]
	private bool __doCol;

	// Token: 0x0400064E RID: 1614
	[SerializeField]
	private bool __doUV;

	// Token: 0x0400064F RID: 1615
	[SerializeField]
	private bool __doUV1;

	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class CombinedMesh
	{
		// Token: 0x06000854 RID: 2132 RVA: 0x0004B258 File Offset: 0x00049458
		public CombinedMesh(int maxNumVertsInMesh)
		{
			this.combinedMesh = new MB2_MeshCombiner();
			this.extraSpace = maxNumVertsInMesh;
			this.numVertsInListToDelete = 0;
			this.numVertsInListToAdd = 0;
			this.gosToAdd = new List<GameObject>();
			this.gosToDelete = new List<GameObject>();
			this.gosToUpdate = new List<GameObject>();
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0004B2B4 File Offset: 0x000494B4
		public bool isEmpty()
		{
			List<GameObject> list = new List<GameObject>();
			list.AddRange(this.combinedMesh.GetObjectsInCombined());
			for (int i = 0; i < this.gosToDelete.Count; i++)
			{
				list.Remove(this.gosToDelete[i]);
			}
			return list.Count == 0;
		}

		// Token: 0x04000650 RID: 1616
		public MB2_MeshCombiner combinedMesh;

		// Token: 0x04000651 RID: 1617
		public int extraSpace = -1;

		// Token: 0x04000652 RID: 1618
		public int numVertsInListToDelete;

		// Token: 0x04000653 RID: 1619
		public int numVertsInListToAdd;

		// Token: 0x04000654 RID: 1620
		public List<GameObject> gosToAdd;

		// Token: 0x04000655 RID: 1621
		public List<GameObject> gosToDelete;

		// Token: 0x04000656 RID: 1622
		public List<GameObject> gosToUpdate;

		// Token: 0x04000657 RID: 1623
		public bool isDirty;
	}
}
