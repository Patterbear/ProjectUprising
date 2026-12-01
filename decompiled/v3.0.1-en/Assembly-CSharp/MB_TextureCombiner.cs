using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020000E7 RID: 231
public class MB_TextureCombiner
{
	// Token: 0x06000863 RID: 2147 RVA: 0x0004BC68 File Offset: 0x00049E68
	public bool combineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects results, Material resultMaterial, List<GameObject> objsToMesh, List<Material> sourceMaterials, int atlasPadding, List<string> customShaderPropNames, bool resizePowerOfTwoTextures, bool fixOutOfBoundsUVs, int maxTilingBakeSize, bool saveAtlasesAsAssets = false, MB_TextureCombiner.FileSaveFunction fileSaveFunction = null)
	{
		return this._combineTexturesIntoAtlases(progressInfo, results, resultMaterial, objsToMesh, sourceMaterials, atlasPadding, customShaderPropNames, resizePowerOfTwoTextures, fixOutOfBoundsUVs, maxTilingBakeSize, saveAtlasesAsAssets, fileSaveFunction);
	}

	// Token: 0x06000864 RID: 2148 RVA: 0x0004BC90 File Offset: 0x00049E90
	private bool _collectPropertyNames(Material resultMaterial, List<string> customShaderPropNames, List<string> texPropertyNames)
	{
		MB_TextureCombiner.<_collectPropertyNames>c__AnonStorey190 <_collectPropertyNames>c__AnonStorey = new MB_TextureCombiner.<_collectPropertyNames>c__AnonStorey190();
		<_collectPropertyNames>c__AnonStorey.texPropertyNames = texPropertyNames;
		int i;
		for (i = 0; i < <_collectPropertyNames>c__AnonStorey.texPropertyNames.Count; i++)
		{
			string text = customShaderPropNames.Find((string x) => x.Equals(<_collectPropertyNames>c__AnonStorey.texPropertyNames[i]));
			if (text != null)
			{
				customShaderPropNames.Remove(text);
			}
		}
		if (resultMaterial == null)
		{
			Debug.LogError("Please assign a result material. The combined mesh will use this material.");
		}
		string str = string.Empty;
		for (int k = 0; k < MB_TextureCombiner.shaderTexPropertyNames.Length; k++)
		{
			if (resultMaterial.HasProperty(MB_TextureCombiner.shaderTexPropertyNames[k]))
			{
				str = str + ", " + MB_TextureCombiner.shaderTexPropertyNames[k];
				if (!<_collectPropertyNames>c__AnonStorey.texPropertyNames.Contains(MB_TextureCombiner.shaderTexPropertyNames[k]))
				{
					<_collectPropertyNames>c__AnonStorey.texPropertyNames.Add(MB_TextureCombiner.shaderTexPropertyNames[k]);
				}
				if (resultMaterial.GetTextureOffset(MB_TextureCombiner.shaderTexPropertyNames[k]) != new Vector2(0f, 0f))
				{
					Debug.LogWarning("Result material has non-zero offset. This is probably incorrect.");
				}
				if (resultMaterial.GetTextureScale(MB_TextureCombiner.shaderTexPropertyNames[k]) != new Vector2(1f, 1f))
				{
					Debug.LogWarning("Result material should probably have tiling of 1,1");
				}
			}
		}
		for (int j = 0; j < customShaderPropNames.Count; j++)
		{
			if (resultMaterial.HasProperty(customShaderPropNames[j]))
			{
				str = str + ", " + customShaderPropNames[j];
				<_collectPropertyNames>c__AnonStorey.texPropertyNames.Add(customShaderPropNames[j]);
				if (resultMaterial.GetTextureOffset(customShaderPropNames[j]) != new Vector2(0f, 0f))
				{
					Debug.LogWarning("Result material has non-zero offset. This is probably incorrect.");
				}
				if (resultMaterial.GetTextureScale(customShaderPropNames[j]) != new Vector2(1f, 1f))
				{
					Debug.LogWarning("Result material should probably have tiling of 1,1.");
				}
			}
			else
			{
				Debug.LogWarning("Result material shader does not use property " + customShaderPropNames[j] + " in the list of custom shader property names");
			}
		}
		return true;
	}

	// Token: 0x06000865 RID: 2149 RVA: 0x0004BED4 File Offset: 0x0004A0D4
	private bool _combineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects results, Material resultMaterial, List<GameObject> objsToMesh, List<Material> sourceMaterials, int atlasPadding, List<string> customShaderPropNames, bool resizePowerOfTwoTextures, bool fixOutOfBoundsUVs, int maxTilingBakeSize, bool saveAtlasesAsAssets, MB_TextureCombiner.FileSaveFunction fileSaveFunction)
	{
		MB_TextureCombiner._temporaryTextures.Clear();
		this._texturesWithReadWriteFlagSet.Clear();
		if (objsToMesh == null || objsToMesh.Count == 0)
		{
			Debug.LogError("No meshes to combine. Please assign some meshes to combine.");
			return false;
		}
		if (atlasPadding < 0)
		{
			Debug.LogError("Atlas padding must be zero or greater.");
			return false;
		}
		if (maxTilingBakeSize < 2 || maxTilingBakeSize > 4096)
		{
			Debug.LogError("Invalid value for max tiling bake size.");
			return false;
		}
		if (progressInfo != null)
		{
			progressInfo("Collecting textures for " + objsToMesh.Count + " meshes.", 0.01f);
		}
		List<string> texPropertyNames = new List<string>();
		return this._collectPropertyNames(resultMaterial, customShaderPropNames, texPropertyNames) && this.__combineTexturesIntoAtlases(progressInfo, results, resultMaterial, texPropertyNames, objsToMesh, sourceMaterials, atlasPadding, resizePowerOfTwoTextures, fixOutOfBoundsUVs, maxTilingBakeSize, saveAtlasesAsAssets, fileSaveFunction);
	}

	// Token: 0x06000866 RID: 2150 RVA: 0x0004BFAC File Offset: 0x0004A1AC
	private bool __combineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects results, Material resultMaterial, List<string> texPropertyNames, List<GameObject> objsToMesh, List<Material> sourceMaterials, int atlasPadding, bool resizePowerOfTwoTextures, bool fixOutOfBoundsUVs, int maxTilingBakeSize, bool saveAtlasesAsAssets, MB_TextureCombiner.FileSaveFunction fileSaveFunction)
	{
		int count = texPropertyNames.Count;
		bool flag = false;
		List<MB_TextureCombiner.MB_TexSet> list = new List<MB_TextureCombiner.MB_TexSet>();
		if (MB_TextureCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"__combineTexturesIntoAtlases atlases:",
				texPropertyNames.Count,
				" objsToMesh:",
				objsToMesh.Count,
				" fixOutOfBoundsUVs:",
				fixOutOfBoundsUVs
			}));
		}
		for (int i = 0; i < objsToMesh.Count; i++)
		{
			GameObject gameObject = objsToMesh[i];
			if (MB_TextureCombiner.VERBOSE)
			{
				Debug.Log("Collecting textures for object " + gameObject);
			}
			if (gameObject == null)
			{
				Debug.LogError("The list of objects to mesh contained nulls.");
				return false;
			}
			Mesh mesh = MB_Utility.GetMesh(gameObject, false);
			if (mesh == null)
			{
				Debug.LogError("Object " + gameObject.name + " in the list of objects to mesh has no mesh.");
				return false;
			}
			Material[] gomaterials = MB_Utility.GetGOMaterials(gameObject);
			if (gomaterials == null)
			{
				Debug.LogError("Object " + gameObject.name + " in the list of objects has no materials.");
				return false;
			}
			for (int j = 0; j < gomaterials.Length; j++)
			{
				Material material = gomaterials[j];
				if (sourceMaterials == null || sourceMaterials.Contains(material))
				{
					Rect rect = default(Rect);
					bool flag2 = MB_Utility.hasOutOfBoundsUVs(mesh, ref rect, j);
					flag = (flag || flag2);
					if (material.name.Contains("(Instance)"))
					{
						Debug.LogError("The sharedMaterial on object " + gameObject.name + " has been 'Instanced'. This was probably caused by a script accessing the meshRender.material property in the editor.  The material to UV Rectangle mapping will be incorrect. To fix this recreate the object from its prefab or re-assign its material from the correct asset.");
						return false;
					}
					if (fixOutOfBoundsUVs && !MB_Utility.validateOBuvsMultiMaterial(gomaterials))
					{
						Debug.LogWarning("Object " + gameObject.name + " uses the same material on multiple submeshes. This may generate strange results especially when used with fix out of bounds uvs. Try duplicating the material.");
					}
					if (progressInfo != null)
					{
						progressInfo("Collecting textures for " + material, 0.95f);
					}
					MB_TextureCombiner.MeshBakerMaterialTexture[] array = new MB_TextureCombiner.MeshBakerMaterialTexture[texPropertyNames.Count];
					for (int k = 0; k < texPropertyNames.Count; k++)
					{
						Texture2D tx = null;
						Vector2 s = Vector2.one;
						Vector2 o = Vector2.zero;
						Vector2 one = Vector2.one;
						Vector2 zero = Vector2.zero;
						if (material.HasProperty(texPropertyNames[k]))
						{
							Texture texture = material.GetTexture(texPropertyNames[k]);
							if (texture != null)
							{
								if (!(texture is Texture2D))
								{
									Debug.LogError("Object " + gameObject.name + " in the list of objects to mesh uses a Texture that is not a Texture2D. Cannot build atlases.");
									return false;
								}
								tx = (Texture2D)texture;
							}
							o = material.GetTextureOffset(texPropertyNames[k]);
							s = material.GetTextureScale(texPropertyNames[k]);
						}
						if (fixOutOfBoundsUVs && flag2)
						{
							one = new Vector2(rect.width, rect.height);
							zero = new Vector2(rect.x, rect.y);
						}
						array[k] = new MB_TextureCombiner.MeshBakerMaterialTexture(tx, o, s, zero, one);
					}
					MB_TextureCombiner.MB_TexSet setOfTexs = new MB_TextureCombiner.MB_TexSet(array);
					MB_TextureCombiner.MB_TexSet mb_TexSet = list.Find((MB_TextureCombiner.MB_TexSet x) => x.Equals(setOfTexs));
					if (mb_TexSet != null)
					{
						setOfTexs = mb_TexSet;
					}
					else
					{
						if (setOfTexs.ts != null && setOfTexs.ts.Length > 0 && !this._verifyUVs(setOfTexs.ts[0]))
						{
							Debug.LogWarning(string.Concat(new object[]
							{
								"Found weird UVs (",
								setOfTexs.ts[0].obUVscale.x,
								",",
								setOfTexs.ts[0].obUVscale.y,
								") in ",
								gameObject.name,
								". tiling will be baked into a texture with maxSize:",
								maxTilingBakeSize
							}));
						}
						list.Add(setOfTexs);
					}
					if (!setOfTexs.mats.Contains(material))
					{
						setOfTexs.mats.Add(material);
					}
				}
			}
		}
		int padding = atlasPadding;
		if (list.Count == 1)
		{
			padding = 0;
		}
		for (int l = 0; l < list.Count; l++)
		{
			MB_TextureCombiner.MB_TexSet mb_TexSet2 = list[l];
			mb_TexSet2.idealWidth = 16;
			mb_TexSet2.idealHeight = 16;
			int num = 16;
			int num2 = 16;
			for (int m = 0; m < mb_TexSet2.ts.Length; m++)
			{
				MB_TextureCombiner.MeshBakerMaterialTexture meshBakerMaterialTexture = mb_TexSet2.ts[m];
				if (meshBakerMaterialTexture.t == null)
				{
					meshBakerMaterialTexture.t = this._createTemporaryTexture(num, num2, TextureFormat.ARGB32, true, texPropertyNames[m].Equals("_BumpMap"));
				}
				if (!meshBakerMaterialTexture.scale.Equals(Vector2.one))
				{
					Debug.LogWarning(string.Concat(new object[]
					{
						"Texture ",
						meshBakerMaterialTexture.t,
						"is tiled by ",
						meshBakerMaterialTexture.scale,
						" tiling will be baked into a texture with maxSize:",
						maxTilingBakeSize
					}));
				}
				this._verifyUVs(meshBakerMaterialTexture);
				Vector2 adjustedForScaleAndOffset2Dimensions = this.getAdjustedForScaleAndOffset2Dimensions(meshBakerMaterialTexture, fixOutOfBoundsUVs, maxTilingBakeSize);
				num = (int)adjustedForScaleAndOffset2Dimensions.x;
				num2 = (int)adjustedForScaleAndOffset2Dimensions.y;
				if (meshBakerMaterialTexture.t.width * meshBakerMaterialTexture.t.height > num * num2)
				{
					num = meshBakerMaterialTexture.t.width;
					num2 = meshBakerMaterialTexture.t.height;
				}
			}
			mb_TexSet2.idealWidth = num;
			mb_TexSet2.idealHeight = num2;
		}
		Rect[] array2 = null;
		Texture2D[] array3 = new Texture2D[count];
		Rect[] rs = null;
		long num3 = 0L;
		StringBuilder stringBuilder = new StringBuilder();
		if (count > 0)
		{
			stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Report");
			for (int n = 0; n < list.Count; n++)
			{
				MB_TextureCombiner.MB_TexSet mb_TexSet3 = list[n];
				stringBuilder.AppendLine("----------");
				stringBuilder.Append(string.Concat(new object[]
				{
					"Will be resized to:",
					mb_TexSet3.idealWidth,
					"x",
					mb_TexSet3.idealHeight
				}));
				for (int num4 = 0; num4 < mb_TexSet3.ts.Length; num4++)
				{
					if (mb_TexSet3.ts[num4].t != null)
					{
						stringBuilder.Append(string.Concat(new object[]
						{
							" [",
							texPropertyNames[num4],
							" ",
							mb_TexSet3.ts[num4].t.name,
							" ",
							mb_TexSet3.ts[num4].t.width,
							"x",
							mb_TexSet3.ts[num4].t.height,
							"]"
						}));
					}
					else
					{
						stringBuilder.Append(" [" + texPropertyNames[num4] + " null]");
					}
				}
				stringBuilder.AppendLine(string.Empty);
				stringBuilder.Append("Materials using:");
				for (int num5 = 0; num5 < mb_TexSet3.mats.Count; num5++)
				{
					stringBuilder.Append(mb_TexSet3.mats[num5].name + ", ");
				}
				stringBuilder.AppendLine(string.Empty);
			}
		}
		if (progressInfo != null)
		{
			progressInfo("Creating texture atlases.", 0.95f);
		}
		int w = 1;
		int h = 1;
		for (int num6 = 0; num6 < count; num6++)
		{
			if (MB_TextureCombiner.VERBOSE)
			{
				Debug.Log(string.Concat(new object[]
				{
					"Beginning loop ",
					num6,
					" num temporary textures ",
					MB_TextureCombiner._temporaryTextures.Count
				}));
			}
			for (int num7 = 0; num7 < list.Count; num7++)
			{
				MB_TextureCombiner.MB_TexSet mb_TexSet4 = list[num7];
				int idealWidth = mb_TexSet4.idealWidth;
				int idealHeight = mb_TexSet4.idealHeight;
				Texture2D texture2D = mb_TexSet4.ts[num6].t;
				if (texture2D == null)
				{
					texture2D = (mb_TexSet4.ts[num6].t = this._createTemporaryTexture(idealWidth, idealHeight, TextureFormat.ARGB32, true, texPropertyNames[num6].Equals("_BumpMap")));
				}
				if (progressInfo != null)
				{
					progressInfo("Adjusting for scale and offset " + texture2D, 0.95f);
				}
				this.setReadWriteFlag(texture2D, true, true);
				texture2D = this.getAdjustedForScaleAndOffset2(mb_TexSet4.ts[num6], fixOutOfBoundsUVs, maxTilingBakeSize);
				if (texture2D.width != idealWidth || texture2D.height != idealHeight)
				{
					if (progressInfo != null)
					{
						progressInfo("Resizing texture '" + texture2D + "'", 0.95f);
					}
					if (MB_TextureCombiner.VERBOSE)
					{
						Debug.Log(string.Concat(new object[]
						{
							"Copying and resizing texture ",
							texPropertyNames[num6],
							" from ",
							texture2D.width,
							"x",
							texture2D.height,
							" to ",
							idealWidth,
							"x",
							idealHeight
						}));
					}
					this.setReadWriteFlag(texture2D, true, true);
					texture2D = this._resizeTexture(texture2D, idealWidth, idealHeight);
				}
				mb_TexSet4.ts[num6].t = texture2D;
			}
			Texture2D[] array4 = new Texture2D[list.Count];
			for (int num8 = 0; num8 < list.Count; num8++)
			{
				Texture2D t = list[num8].ts[num6].t;
				num3 += (long)(t.width * t.height);
				array4[num8] = t;
			}
			if (Math.Sqrt((double)num3) > 3500.0)
			{
				Debug.LogWarning("The maximum possible atlas size is 4096. Textures may be shrunk");
			}
			array3[num6] = new Texture2D(1, 1, TextureFormat.ARGB32, true);
			if (progressInfo != null)
			{
				progressInfo("Packing texture atlas " + texPropertyNames[num6], 0.95f);
			}
			if (num6 == 0)
			{
				if (progressInfo != null)
				{
					progressInfo("Estimated min size of atlases: " + Math.Sqrt((double)num3), 0.95f);
				}
				if (list.Count == 1)
				{
					rs = (array2 = new Rect[]
					{
						new Rect(0f, 0f, 1f, 1f)
					});
					bool flag3 = false;
					string relativeAtlasPath = this.GetRelativeAtlasPath(texPropertyNames[num6], num6, resultMaterial);
					array3[num6].PackTexturesFusion(array4, 0, array4[0].width, progressInfo, out flag3, texPropertyNames[num6], relativeAtlasPath);
					if (!flag3)
					{
						Debug.LogError(string.Format("MB_TextureCombiner: There was an error packing textures for {0}. Cancelling.", relativeAtlasPath));
						return false;
					}
				}
				else
				{
					bool flag4 = false;
					string relativeAtlasPath2 = this.GetRelativeAtlasPath(texPropertyNames[num6], num6, resultMaterial);
					rs = (array2 = array3[num6].PackTexturesFusion(array4, padding, maxTilingBakeSize, progressInfo, out flag4, texPropertyNames[num6], relativeAtlasPath2));
					if (!flag4)
					{
						Debug.LogError(string.Format("MB_TextureCombiner: There was an error packing textures for {0}. Cancelling.", relativeAtlasPath2));
						return false;
					}
				}
				w = array3[num6].width;
				h = array3[num6].height;
				array3[num6].Apply();
			}
			else
			{
				array3[num6] = this._copyTexturesIntoAtlas(array4, padding, rs, w, h);
				bool flag5 = false;
				string relativeAtlasPath3 = this.GetRelativeAtlasPath(texPropertyNames[num6], num6, resultMaterial);
				rs = (array2 = array3[num6].PackTexturesFusion(array4, padding, maxTilingBakeSize, progressInfo, out flag5, texPropertyNames[num6], relativeAtlasPath3));
				if (!flag5)
				{
					Debug.LogError(string.Format("MB_TextureCombiner: There was an error packing textures for {0}. Cancelling.", relativeAtlasPath3));
					return false;
				}
			}
			progressInfo("Saving Atlas to Asset Database", 0.95f);
			if (saveAtlasesAsAssets)
			{
				this._saveAtlasToAssetDatabase(array3[num6], texPropertyNames[num6], num6, resultMaterial, fileSaveFunction);
			}
			this._destroyTemporaryTextures();
		}
		Dictionary<Material, Rect> dictionary = new Dictionary<Material, Rect>();
		for (int num9 = 0; num9 < list.Count; num9++)
		{
			List<Material> mats = list[num9].mats;
			for (int num10 = 0; num10 < mats.Count; num10++)
			{
				if (!dictionary.ContainsKey(mats[num10]) && array2 != null && array2.Length > 0)
				{
					dictionary.Add(mats[num10], array2[num9]);
				}
			}
		}
		results.atlases = array3;
		results.texPropertyNames = texPropertyNames.ToArray();
		results.mat2rect_map = dictionary;
		this._destroyTemporaryTextures();
		this._SetReadFlags();
		if (stringBuilder != null)
		{
			Debug.Log(stringBuilder.ToString());
		}
		return true;
	}

	// Token: 0x06000867 RID: 2151 RVA: 0x0004CD38 File Offset: 0x0004AF38
	private string GetAbsoluteAtlasPath(string texPropertyName, int atlasNum, Material resMat)
	{
		return string.Empty;
	}

	// Token: 0x06000868 RID: 2152 RVA: 0x0004CD4C File Offset: 0x0004AF4C
	private string GetRelativeAtlasPath(string texPropertyName, int atlasNum, Material resMat)
	{
		return string.Empty;
	}

	// Token: 0x06000869 RID: 2153 RVA: 0x0004CD60 File Offset: 0x0004AF60
	private bool _verifyUVs(MB_TextureCombiner.MeshBakerMaterialTexture matTex)
	{
		return matTex.obUVscale.x <= 1f && matTex.obUVscale.y <= 1f;
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x0004CD90 File Offset: 0x0004AF90
	private void BleedPadding(ref Texture2D inAtlas, int inPadding, Rect[] inRS, ProgressUpdateDelegate progressUpdate)
	{
		if (inAtlas == null || inRS == null || inRS.Length <= 1 || inPadding < 2)
		{
			return;
		}
		int num = Mathf.FloorToInt((float)inPadding * 0.5f);
		if (num * 2 != inPadding)
		{
			return;
		}
		for (int i = 0; i < inRS.Length; i++)
		{
			progressUpdate("Adding Bleed Padding", (float)i / (float)inRS.Length);
			Rect rect = inRS[i];
			int num2 = Mathf.RoundToInt(rect.x * (float)inAtlas.width);
			int num3 = Mathf.RoundToInt(rect.y * (float)inAtlas.height);
			int num4 = Mathf.RoundToInt(rect.width * (float)inAtlas.width);
			int num5 = Mathf.RoundToInt(rect.height * (float)inAtlas.height);
			Color[] pixels = inAtlas.GetPixels(num2, num3 + num5 - 1, num4, 1);
			for (int j = 0; j < num; j++)
			{
				inAtlas.SetPixels(num2, num3 + num5 + j, num4, 1, pixels);
			}
			if (num3 != 0)
			{
				Color[] pixels2 = inAtlas.GetPixels(num2, num3, num4, 1);
				for (int k = 0; k < num; k++)
				{
					inAtlas.SetPixels(num2, num3 - 1 - k, num4, 1, pixels2);
				}
			}
			for (int l = Mathf.Max(0, num3 - num); l < num3 + num5 + num; l++)
			{
				Color pixel = inAtlas.GetPixel(num2 + num4 - 1, l);
				for (int m = 0; m < num; m++)
				{
					inAtlas.SetPixel(num2 + num4 + m, l, pixel);
				}
				if (num2 != 0)
				{
					Color pixel2 = inAtlas.GetPixel(num2, l);
					for (int n = 0; n < num; n++)
					{
						inAtlas.SetPixel(num2 - 1 - n, l, pixel2);
					}
				}
			}
		}
		inAtlas.Apply();
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0004CF88 File Offset: 0x0004B188
	private Texture2D _copyTexturesIntoAtlas(Texture2D[] texToPack, int padding, Rect[] rs, int w, int h)
	{
		Texture2D texture2D = new Texture2D(w, h, TextureFormat.ARGB32, true);
		MB_Utility.setSolidColor(texture2D, Color.clear);
		for (int i = 0; i < rs.Length; i++)
		{
			Rect rect = rs[i];
			Texture2D texture2D2 = texToPack[i];
			int x = Mathf.RoundToInt(rect.x * (float)w);
			int y = Mathf.RoundToInt(rect.y * (float)h);
			int num = Mathf.RoundToInt(rect.width * (float)w);
			int num2 = Mathf.RoundToInt(rect.height * (float)h);
			if (texture2D2.width != num && texture2D2.height != num2)
			{
				texture2D2 = MB_Utility.resampleTexture(texture2D2, num, num2);
				MB_TextureCombiner._temporaryTextures.Add(texture2D2);
			}
			texture2D.SetPixels(x, y, num, num2, texture2D2.GetPixels());
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x0600086C RID: 2156 RVA: 0x0004D064 File Offset: 0x0004B264
	private bool IsPowerOfTwo(int x)
	{
		return (x & x - 1) == 0;
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x0004D070 File Offset: 0x0004B270
	private void setReadWriteFlag(Texture2D tx, bool isReadable, bool addToList)
	{
	}

	// Token: 0x0600086E RID: 2158 RVA: 0x0004D074 File Offset: 0x0004B274
	private void setTextureSize(Texture2D tx)
	{
	}

	// Token: 0x0600086F RID: 2159 RVA: 0x0004D078 File Offset: 0x0004B278
	private bool _isCompressed(Texture2D tx)
	{
		return false;
	}

	// Token: 0x06000870 RID: 2160 RVA: 0x0004D07C File Offset: 0x0004B27C
	private Vector2 getAdjustedForScaleAndOffset2Dimensions(MB_TextureCombiner.MeshBakerMaterialTexture source, bool fixOutOfBoundsUVs, int maxSize)
	{
		if (source.offset.x == 0f && source.offset.y == 0f && source.scale.x == 1f && source.scale.y == 1f)
		{
			if (!fixOutOfBoundsUVs)
			{
				return new Vector2((float)source.t.width, (float)source.t.height);
			}
			if (source.obUVoffset.x == 0f && source.obUVoffset.y == 0f && source.obUVscale.x == 1f && source.obUVscale.y == 1f)
			{
				return new Vector2((float)source.t.width, (float)source.t.height);
			}
		}
		if (MB_TextureCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"getAdjustedForScaleAndOffset2Dimensions: ",
				source.t,
				" ",
				source.obUVoffset,
				" ",
				source.obUVscale
			}));
		}
		float num = (float)source.t.width * source.scale.x;
		float num2 = (float)source.t.height * source.scale.y;
		if (fixOutOfBoundsUVs)
		{
			num *= source.obUVscale.x;
			num2 *= source.obUVscale.y;
		}
		if (num > (float)maxSize)
		{
			num = (float)maxSize;
		}
		if (num2 > (float)maxSize)
		{
			num2 = (float)maxSize;
		}
		if (num < 1f)
		{
			num = 1f;
		}
		if (num2 < 1f)
		{
			num2 = 1f;
		}
		return new Vector2(num, num2);
	}

	// Token: 0x06000871 RID: 2161 RVA: 0x0004D264 File Offset: 0x0004B464
	private Texture2D getAdjustedForScaleAndOffset2(MB_TextureCombiner.MeshBakerMaterialTexture source, bool fixOutOfBoundsUVs, int maxSize)
	{
		if (source.offset.x == 0f && source.offset.y == 0f && source.scale.x == 1f && source.scale.y == 1f)
		{
			if (!fixOutOfBoundsUVs)
			{
				return source.t;
			}
			if (source.obUVoffset.x == 0f && source.obUVoffset.y == 0f && source.obUVscale.x == 1f && source.obUVscale.y == 1f)
			{
				return source.t;
			}
		}
		Vector2 adjustedForScaleAndOffset2Dimensions = this.getAdjustedForScaleAndOffset2Dimensions(source, fixOutOfBoundsUVs, maxSize);
		if (MB_TextureCombiner.VERBOSE)
		{
			Debug.Log(string.Concat(new object[]
			{
				"getAdjustedForScaleAndOffset2: ",
				source.t,
				" ",
				source.obUVoffset,
				" ",
				source.obUVscale
			}));
		}
		float x = adjustedForScaleAndOffset2Dimensions.x;
		float y = adjustedForScaleAndOffset2Dimensions.y;
		float num = source.scale.x;
		float num2 = source.scale.y;
		float num3 = source.offset.x;
		float num4 = source.offset.y;
		if (fixOutOfBoundsUVs)
		{
			num *= source.obUVscale.x;
			num2 *= source.obUVscale.y;
			num3 += source.obUVoffset.x;
			num4 += source.obUVoffset.y;
		}
		Texture2D texture2D = this._createTemporaryTexture((int)x, (int)y, TextureFormat.ARGB32, true, false);
		for (int i = 0; i < texture2D.width; i++)
		{
			for (int j = 0; j < texture2D.height; j++)
			{
				float u = (float)i / x * num + num3;
				float v = (float)j / y * num2 + num4;
				texture2D.SetPixel(i, j, source.t.GetPixelBilinear(u, v));
			}
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000872 RID: 2162 RVA: 0x0004D4A0 File Offset: 0x0004B6A0
	private Texture2D _createTemporaryTexture(int w, int h, TextureFormat texFormat, bool mipMaps, bool tempNormalMap = false)
	{
		Texture2D texture2D = new Texture2D(w, h, texFormat, mipMaps);
		if (tempNormalMap)
		{
			MB_Utility.setSolidColor(texture2D, new Color(0.5f, 0.5f, 1f));
		}
		else
		{
			MB_Utility.setSolidColor(texture2D, Color.black);
		}
		MB_TextureCombiner._temporaryTextures.Add(texture2D);
		return texture2D;
	}

	// Token: 0x06000873 RID: 2163 RVA: 0x0004D4F8 File Offset: 0x0004B6F8
	private Texture2D _createTextureCopy(Texture2D t)
	{
		Texture2D texture2D = MB_Utility.createTextureCopy(t);
		MB_TextureCombiner._temporaryTextures.Add(texture2D);
		return texture2D;
	}

	// Token: 0x06000874 RID: 2164 RVA: 0x0004D518 File Offset: 0x0004B718
	private Texture2D _resizeTexture(Texture2D t, int w, int h)
	{
		Texture2D texture2D = MB_Utility.resampleTexture(t, w, h);
		MB_TextureCombiner._temporaryTextures.Add(texture2D);
		return texture2D;
	}

	// Token: 0x06000875 RID: 2165 RVA: 0x0004D53C File Offset: 0x0004B73C
	private void _destroyTemporaryTextures()
	{
		if (MB_TextureCombiner.VERBOSE)
		{
			Debug.Log("Destroying " + MB_TextureCombiner._temporaryTextures.Count + " temporary textures");
		}
		for (int i = 0; i < MB_TextureCombiner._temporaryTextures.Count; i++)
		{
			this._destroy(MB_TextureCombiner._temporaryTextures[i]);
		}
		MB_TextureCombiner._temporaryTextures.Clear();
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x0004D5AC File Offset: 0x0004B7AC
	private void _SetReadFlags()
	{
		for (int i = 0; i < this._texturesWithReadWriteFlagSet.Count; i++)
		{
			this.setReadWriteFlag(this._texturesWithReadWriteFlagSet[i], false, false);
		}
		this._texturesWithReadWriteFlagSet.Clear();
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0004D5F4 File Offset: 0x0004B7F4
	private void _destroy(UnityEngine.Object o)
	{
		UnityEngine.Object.Destroy(o);
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0004D5FC File Offset: 0x0004B7FC
	private void _saveAtlasToAssetDatabase(Texture2D atlas, string texPropertyName, int atlasNum, Material resMat, MB_TextureCombiner.FileSaveFunction fileSaveFunction)
	{
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0004D600 File Offset: 0x0004B800
	private void _setMaterialTextureProperty(Material target, string texPropName, string texturePath)
	{
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0004D604 File Offset: 0x0004B804
	private void setNormalMap(Texture2D tx)
	{
	}

	// Token: 0x0400066C RID: 1644
	private static bool VERBOSE = false;

	// Token: 0x0400066D RID: 1645
	private static string[] shaderTexPropertyNames = new string[]
	{
		"_MainTex",
		"_SpecMap",
		"_BumpMap",
		"_Normal",
		"_BumpSpecMap",
		"_DecalTex",
		"_Detail",
		"_GlossMap",
		"_Illum",
		"_LightTextureB0",
		"_ParallaxMap",
		"_ShadowOffset",
		"_TranslucencyMap",
		"_TranspMap",
		"_DyeMaskMap"
	};

	// Token: 0x0400066E RID: 1646
	private static List<Texture2D> _temporaryTextures = new List<Texture2D>();

	// Token: 0x0400066F RID: 1647
	private List<Texture2D> _texturesWithReadWriteFlagSet = new List<Texture2D>();

	// Token: 0x020000E8 RID: 232
	private class MeshBakerMaterialTexture
	{
		// Token: 0x0600087B RID: 2171 RVA: 0x0004D608 File Offset: 0x0004B808
		public MeshBakerMaterialTexture()
		{
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0004D670 File Offset: 0x0004B870
		public MeshBakerMaterialTexture(Texture2D tx)
		{
			this.t = tx;
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0004D6E0 File Offset: 0x0004B8E0
		public MeshBakerMaterialTexture(Texture2D tx, Vector2 o, Vector2 s, Vector2 oUV, Vector2 sUV)
		{
			this.t = tx;
			this.offset = o;
			this.scale = s;
			this.obUVoffset = oUV;
			this.obUVscale = sUV;
		}

		// Token: 0x04000670 RID: 1648
		public Vector2 offset = new Vector2(0f, 0f);

		// Token: 0x04000671 RID: 1649
		public Vector2 scale = new Vector2(1f, 1f);

		// Token: 0x04000672 RID: 1650
		public Vector2 obUVoffset = new Vector2(0f, 0f);

		// Token: 0x04000673 RID: 1651
		public Vector2 obUVscale = new Vector2(1f, 1f);

		// Token: 0x04000674 RID: 1652
		public Texture2D t;
	}

	// Token: 0x020000E9 RID: 233
	private class MB_TexSet
	{
		// Token: 0x0600087E RID: 2174 RVA: 0x0004D76C File Offset: 0x0004B96C
		public MB_TexSet(MB_TextureCombiner.MeshBakerMaterialTexture[] tss)
		{
			this.ts = tss;
			this.mats = new List<Material>();
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0004D788 File Offset: 0x0004B988
		public override bool Equals(object obj)
		{
			if (!(obj is MB_TextureCombiner.MB_TexSet))
			{
				return false;
			}
			MB_TextureCombiner.MB_TexSet mb_TexSet = (MB_TextureCombiner.MB_TexSet)obj;
			if (mb_TexSet.ts.Length != this.ts.Length)
			{
				return false;
			}
			for (int i = 0; i < this.ts.Length; i++)
			{
				if (this.ts[i].offset != mb_TexSet.ts[i].offset)
				{
					return false;
				}
				if (this.ts[i].scale != mb_TexSet.ts[i].scale)
				{
					return false;
				}
				if (this.ts[i].t != mb_TexSet.ts[i].t)
				{
					return false;
				}
				if (this.ts[i].obUVoffset != mb_TexSet.ts[i].obUVoffset)
				{
					return false;
				}
				if (this.ts[i].obUVscale != mb_TexSet.ts[i].obUVscale)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0004D898 File Offset: 0x0004BA98
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000675 RID: 1653
		public MB_TextureCombiner.MeshBakerMaterialTexture[] ts;

		// Token: 0x04000676 RID: 1654
		public List<Material> mats;

		// Token: 0x04000677 RID: 1655
		public int idealWidth;

		// Token: 0x04000678 RID: 1656
		public int idealHeight;
	}

	// Token: 0x02000B32 RID: 2866
	// (Invoke) Token: 0x06005804 RID: 22532
	public delegate void FileSaveFunction(string pth, byte[] bytes);
}
