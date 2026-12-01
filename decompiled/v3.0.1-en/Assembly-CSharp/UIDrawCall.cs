using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200014C RID: 332
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	// Token: 0x1700013E RID: 318
	// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0006926C File Offset: 0x0006746C
	[Obsolete("Use UIDrawCall.activeList")]
	public static BetterList<UIDrawCall> list
	{
		get
		{
			return UIDrawCall.mActiveList;
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00069274 File Offset: 0x00067474
	public static BetterList<UIDrawCall> activeList
	{
		get
		{
			return UIDrawCall.mActiveList;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x0006927C File Offset: 0x0006747C
	public static BetterList<UIDrawCall> inactiveList
	{
		get
		{
			return UIDrawCall.mInactiveList;
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00069284 File Offset: 0x00067484
	// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0006928C File Offset: 0x0006748C
	public int renderQueue
	{
		get
		{
			return this.mRenderQueue;
		}
		set
		{
			if (this.mRenderQueue != value)
			{
				this.mRenderQueue = value;
				if (this.mDynamicMat != null)
				{
					this.mDynamicMat.renderQueue = value;
				}
			}
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000692CC File Offset: 0x000674CC
	// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x000692FC File Offset: 0x000674FC
	public int sortingOrder
	{
		get
		{
			return (!(this.mRenderer != null)) ? 0 : this.mRenderer.sortingOrder;
		}
		set
		{
			if (this.mRenderer != null && this.mRenderer.sortingOrder != value)
			{
				this.mRenderer.sortingOrder = value;
			}
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00069338 File Offset: 0x00067538
	public int finalRenderQueue
	{
		get
		{
			return (!(this.mDynamicMat != null)) ? this.mRenderQueue : this.mDynamicMat.renderQueue;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00069364 File Offset: 0x00067564
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x0006938C File Offset: 0x0006758C
	// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00069394 File Offset: 0x00067594
	public Material baseMaterial
	{
		get
		{
			return this.mMaterial;
		}
		set
		{
			if (this.mMaterial != value)
			{
				this.mMaterial = value;
				this.mRebuildMat = true;
			}
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x000693B8 File Offset: 0x000675B8
	public Material dynamicMaterial
	{
		get
		{
			return this.mDynamicMat;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000BCA RID: 3018 RVA: 0x000693C0 File Offset: 0x000675C0
	// (set) Token: 0x06000BCB RID: 3019 RVA: 0x000693C8 File Offset: 0x000675C8
	public Texture mainTexture
	{
		get
		{
			return this.mTexture;
		}
		set
		{
			this.mTexture = value;
			if (this.mDynamicMat != null)
			{
				this.mDynamicMat.mainTexture = value;
			}
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000BCC RID: 3020 RVA: 0x000693FC File Offset: 0x000675FC
	// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00069404 File Offset: 0x00067604
	public Shader shader
	{
		get
		{
			return this.mShader;
		}
		set
		{
			if (this.mShader != value)
			{
				this.mShader = value;
				this.mRebuildMat = true;
			}
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00069428 File Offset: 0x00067628
	public int triangles
	{
		get
		{
			return (!(this.mMesh != null)) ? 0 : this.mTriangles;
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00069448 File Offset: 0x00067648
	public bool isClipped
	{
		get
		{
			return this.mClipCount != 0;
		}
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x00069458 File Offset: 0x00067658
	private void CreateMaterial()
	{
		this.mLegacyShader = false;
		this.mClipCount = this.panel.clipCount;
		string text = (!(this.mShader != null)) ? ((!(this.mMaterial != null)) ? "Unlit/Transparent Colored" : this.mMaterial.shader.name) : this.mShader.name;
		text = text.Replace("GUI/Text Shader", "Unlit/Text");
		if (text.Length > 2 && text[text.Length - 2] == ' ')
		{
			int num = (int)text[text.Length - 1];
			if (num > 48 && num <= 57)
			{
				text = text.Substring(0, text.Length - 2);
			}
		}
		if (text.StartsWith("Hidden/"))
		{
			text = text.Substring(7);
		}
		text = text.Replace(" (SoftClip)", string.Empty);
		if (this.mClipCount != 0)
		{
			string name = string.Concat(new object[]
			{
				"Hidden/",
				text,
				" ",
				this.mClipCount
			});
			this.shader = Shader.Find(name);
			if (this.shader == null)
			{
				name = text + " " + this.mClipCount;
				this.shader = Shader.Find(name);
				if (this.shader == null && this.mClipCount == 1)
				{
					this.mLegacyShader = true;
					name = text + " (SoftClip)";
					this.shader = Shader.Find(name);
				}
				if (this.shader == null)
				{
					this.shader = Shader.Find(text);
					if (this.shader == null)
					{
						this.shader = Shader.Find("Hidden/" + text);
					}
				}
				if (this.shader == null)
				{
					this.LogShaderError(text);
				}
			}
		}
		else
		{
			this.shader = Shader.Find(text);
			if (this.shader == null && this.shader == null)
			{
				this.shader = Shader.Find("Hidden/" + text);
			}
			if (this.shader == null)
			{
				this.LogShaderError(text);
			}
		}
		if (this.mMaterial != null)
		{
			this.mDynamicMat = new Material(this.mMaterial);
			this.mDynamicMat.hideFlags = (HideFlags.DontSaveInEditor | HideFlags.NotEditable | HideFlags.DontSaveInBuild | HideFlags.DontUnloadUnusedAsset);
			this.mDynamicMat.CopyPropertiesFromMaterial(this.mMaterial);
			string[] shaderKeywords = this.mMaterial.shaderKeywords;
			for (int i = 0; i < shaderKeywords.Length; i++)
			{
				this.mDynamicMat.EnableKeyword(shaderKeywords[i]);
			}
			if (this.shader != null)
			{
				this.mDynamicMat.shader = this.shader;
			}
			else if (this.mClipCount != 0)
			{
				Debug.LogError(string.Concat(new object[]
				{
					text,
					" shader doesn't have a clipped shader version for ",
					this.mClipCount,
					" clip regions"
				}));
			}
		}
		else if (this.shader != null)
		{
			this.mDynamicMat = new Material(this.shader);
			this.mDynamicMat.hideFlags = (HideFlags.DontSaveInEditor | HideFlags.NotEditable | HideFlags.DontSaveInBuild | HideFlags.DontUnloadUnusedAsset);
		}
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x000697D4 File Offset: 0x000679D4
	private void LogShaderError(string shaderName)
	{
		string text = "NGUI can't find shader clipped shader or fallback SoftClip for " + shaderName;
		Debug.LogError(text);
		GameUtils.LeaveCrittercismBreadcrumb(text);
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x000697FC File Offset: 0x000679FC
	private Material RebuildMaterial()
	{
		if (this.ignoreGeometry)
		{
			return null;
		}
		NGUITools.DestroyImmediate(this.mDynamicMat);
		this.CreateMaterial();
		this.mDynamicMat.renderQueue = this.mRenderQueue;
		if (this.mTexture != null)
		{
			this.mDynamicMat.mainTexture = this.mTexture;
		}
		if (this.mRenderer != null)
		{
			this.mRenderer.sharedMaterials = new Material[]
			{
				this.mDynamicMat
			};
		}
		return this.mDynamicMat;
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x0006988C File Offset: 0x00067A8C
	private void UpdateMaterials()
	{
		if (this.ignoreGeometry)
		{
			return;
		}
		if (this.mRebuildMat || this.mDynamicMat == null || this.mClipCount != this.panel.clipCount)
		{
			this.RebuildMaterial();
			this.mRebuildMat = false;
		}
		else if (this.mRenderer.sharedMaterial != this.mDynamicMat)
		{
			this.mRenderer.sharedMaterials = new Material[]
			{
				this.mDynamicMat
			};
		}
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x00069920 File Offset: 0x00067B20
	public void UpdateGeometry()
	{
		if (this.ignoreGeometry)
		{
			return;
		}
		int size = this.verts.size;
		if (size > 0 && size == this.uvs.size && size == this.cols.size && size % 4 == 0)
		{
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.AddComponent<MeshFilter>();
			}
			if (this.verts.size < 65000)
			{
				int num = (size >> 1) * 3;
				bool flag = this.mIndices == null || this.mIndices.Length != num;
				if (this.mMesh == null)
				{
					this.mMesh = new Mesh();
					this.mMesh.hideFlags = HideFlags.DontSave;
					this.mMesh.name = ((!(this.mMaterial != null)) ? "Mesh" : this.mMaterial.name);
					this.mMesh.MarkDynamic();
					flag = true;
				}
				bool flag2 = this.uvs.buffer.Length != this.verts.buffer.Length || this.cols.buffer.Length != this.verts.buffer.Length || (this.norms.buffer != null && this.norms.buffer.Length != this.verts.buffer.Length) || (this.tans.buffer != null && this.tans.buffer.Length != this.verts.buffer.Length);
				if (!flag2 && this.panel.renderQueue != UIPanel.RenderQueue.Automatic)
				{
					flag2 = (this.mMesh == null || this.mMesh.vertexCount != this.verts.buffer.Length);
				}
				this.mTriangles = this.verts.size >> 1;
				if (flag2 || this.verts.buffer.Length > 65000)
				{
					if (flag2 || this.mMesh.vertexCount != this.verts.size)
					{
						this.mMesh.Clear();
						flag = true;
					}
					this.mMesh.vertices = this.verts.ToArray();
					this.mMesh.uv = this.uvs.ToArray();
					this.mMesh.colors32 = this.cols.ToArray();
					if (this.norms != null)
					{
						this.mMesh.normals = this.norms.ToArray();
					}
					if (this.tans != null)
					{
						this.mMesh.tangents = this.tans.ToArray();
					}
				}
				else
				{
					if (this.mMesh.vertexCount != this.verts.buffer.Length)
					{
						this.mMesh.Clear();
						flag = true;
					}
					this.mMesh.vertices = this.verts.buffer;
					this.mMesh.uv = this.uvs.buffer;
					this.mMesh.colors32 = this.cols.buffer;
					if (this.norms != null)
					{
						this.mMesh.normals = this.norms.buffer;
					}
					if (this.tans != null)
					{
						this.mMesh.tangents = this.tans.buffer;
					}
				}
				if (flag)
				{
					this.mIndices = this.GenerateCachedIndexBuffer(size, num);
					this.mMesh.triangles = this.mIndices;
				}
				if (flag2 || !this.alwaysOnScreen)
				{
					this.mMesh.RecalculateBounds();
				}
				this.mFilter.mesh = this.mMesh;
			}
			else
			{
				this.mTriangles = 0;
				if (this.mFilter.mesh != null)
				{
					this.mFilter.mesh.Clear();
				}
				Debug.LogError("Too many vertices on one panel: " + this.verts.size);
			}
			if (this.mRenderer == null)
			{
				this.mRenderer = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (this.mRenderer == null)
			{
				this.mRenderer = base.gameObject.AddComponent<MeshRenderer>();
			}
			this.UpdateMaterials();
		}
		else
		{
			if (this.mFilter.mesh != null)
			{
				this.mFilter.mesh.Clear();
			}
			Debug.LogError("UIWidgets must fill the buffer with 4 vertices per quad. Found " + size);
		}
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.norms.Clear();
		this.tans.Clear();
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x00069E40 File Offset: 0x00068040
	private int[] GenerateCachedIndexBuffer(int vertexCount, int indexCount)
	{
		int i = 0;
		int count = UIDrawCall.mCache.Count;
		while (i < count)
		{
			int[] array = UIDrawCall.mCache[i];
			if (array != null && array.Length == indexCount)
			{
				return array;
			}
			i++;
		}
		int[] array2 = new int[indexCount];
		int num = 0;
		for (int j = 0; j < vertexCount; j += 4)
		{
			array2[num++] = j;
			array2[num++] = j + 1;
			array2[num++] = j + 2;
			array2[num++] = j + 2;
			array2[num++] = j + 3;
			array2[num++] = j;
		}
		if (UIDrawCall.mCache.Count > 10)
		{
			UIDrawCall.mCache.RemoveAt(0);
		}
		UIDrawCall.mCache.Add(array2);
		return array2;
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x00069F1C File Offset: 0x0006811C
	private void OnWillRenderObject()
	{
		this.UpdateMaterials();
		if (this.mDynamicMat == null || this.mClipCount == 0)
		{
			return;
		}
		if (!this.mLegacyShader)
		{
			UIPanel parentPanel = this.panel;
			int num = 0;
			while (parentPanel != null)
			{
				if (parentPanel.hasClipping)
				{
					float angle = 0f;
					Vector4 drawCallClipRange = parentPanel.drawCallClipRange;
					if (parentPanel != this.panel)
					{
						Vector3 vector = parentPanel.cachedTransform.InverseTransformPoint(this.panel.cachedTransform.position);
						drawCallClipRange.x -= vector.x;
						drawCallClipRange.y -= vector.y;
						Vector3 eulerAngles = this.panel.cachedTransform.rotation.eulerAngles;
						Vector3 eulerAngles2 = parentPanel.cachedTransform.rotation.eulerAngles;
						Vector3 vector2 = eulerAngles2 - eulerAngles;
						vector2.x = NGUIMath.WrapAngle(vector2.x);
						vector2.y = NGUIMath.WrapAngle(vector2.y);
						vector2.z = NGUIMath.WrapAngle(vector2.z);
						if (Mathf.Abs(vector2.x) > 0.001f || Mathf.Abs(vector2.y) > 0.001f)
						{
							Debug.LogWarning("Panel can only be clipped properly if X and Y rotation is left at 0", this.panel);
						}
						angle = vector2.z;
					}
					this.SetClipping(num++, drawCallClipRange, parentPanel.clipSoftness, angle);
				}
				parentPanel = parentPanel.parentPanel;
			}
		}
		else
		{
			Vector2 clipSoftness = this.panel.clipSoftness;
			Vector4 drawCallClipRange2 = this.panel.drawCallClipRange;
			Vector2 mainTextureOffset = new Vector2(-drawCallClipRange2.x / drawCallClipRange2.z, -drawCallClipRange2.y / drawCallClipRange2.w);
			Vector2 mainTextureScale = new Vector2(1f / drawCallClipRange2.z, 1f / drawCallClipRange2.w);
			Vector2 v = new Vector2(1000f, 1000f);
			if (clipSoftness.x > 0f)
			{
				v.x = drawCallClipRange2.z / clipSoftness.x;
			}
			if (clipSoftness.y > 0f)
			{
				v.y = drawCallClipRange2.w / clipSoftness.y;
			}
			this.mDynamicMat.mainTextureOffset = mainTextureOffset;
			this.mDynamicMat.mainTextureScale = mainTextureScale;
			this.mDynamicMat.SetVector("_ClipSharpness", v);
		}
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0006A1AC File Offset: 0x000683AC
	private void SetClipping(int index, Vector4 cr, Vector2 soft, float angle)
	{
		angle *= -0.017453292f;
		Vector2 vector = new Vector2(1000f, 1000f);
		if (soft.x > 0f)
		{
			vector.x = cr.z / soft.x;
		}
		if (soft.y > 0f)
		{
			vector.y = cr.w / soft.y;
		}
		if (index < UIDrawCall.ClipRange.Length)
		{
			this.mDynamicMat.SetVector(UIDrawCall.ClipRange[index], new Vector4(-cr.x / cr.z, -cr.y / cr.w, 1f / cr.z, 1f / cr.w));
			this.mDynamicMat.SetVector(UIDrawCall.ClipArgs[index], new Vector4(vector.x, vector.y, Mathf.Sin(angle), Mathf.Cos(angle)));
		}
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0006A2B4 File Offset: 0x000684B4
	private void OnEnable()
	{
		this.mRebuildMat = true;
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x0006A2C0 File Offset: 0x000684C0
	private void OnDisable()
	{
		this.depthStart = int.MaxValue;
		this.depthEnd = int.MinValue;
		this.panel = null;
		this.manager = null;
		this.mMaterial = null;
		this.mTexture = null;
		NGUITools.DestroyImmediate(this.mDynamicMat);
		this.mDynamicMat = null;
		if (this.mRenderer != null)
		{
			this.mRenderer.sharedMaterials = new Material[0];
		}
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x0006A334 File Offset: 0x00068534
	private void OnDestroy()
	{
		NGUITools.DestroyImmediate(this.mMesh);
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x0006A344 File Offset: 0x00068544
	public static UIDrawCall Create(UIPanel panel, Material mat, Texture tex, Shader shader, bool ignoreGeo = false)
	{
		return UIDrawCall.Create(null, panel, mat, tex, shader, ignoreGeo);
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x0006A354 File Offset: 0x00068554
	private static UIDrawCall Create(string name, UIPanel pan, Material mat, Texture tex, Shader shader, bool ignoreGeo = false)
	{
		UIDrawCall uidrawCall = UIDrawCall.Create(name);
		uidrawCall.gameObject.layer = pan.cachedGameObject.layer;
		uidrawCall.baseMaterial = mat;
		uidrawCall.mainTexture = tex;
		uidrawCall.shader = shader;
		uidrawCall.renderQueue = pan.startingRenderQueue;
		uidrawCall.sortingOrder = pan.sortingOrder;
		uidrawCall.manager = pan;
		uidrawCall.ignoreGeometry = ignoreGeo;
		return uidrawCall;
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x0006A3BC File Offset: 0x000685BC
	private static UIDrawCall Create(string name)
	{
		while (UIDrawCall.mInactiveList.size > 0)
		{
			UIDrawCall uidrawCall = UIDrawCall.mInactiveList.Pop();
			if (!(uidrawCall == null))
			{
				UIDrawCall.mActiveList.Add(uidrawCall);
				if (name != null)
				{
					uidrawCall.name = name;
				}
				NGUITools.SetActive(uidrawCall.gameObject, true);
				return uidrawCall;
			}
		}
		GameObject gameObject = new GameObject(name);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		UIDrawCall uidrawCall2 = gameObject.AddComponent<UIDrawCall>();
		UIDrawCall.mActiveList.Add(uidrawCall2);
		return uidrawCall2;
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x0006A440 File Offset: 0x00068640
	public static void ClearAll()
	{
		bool isPlaying = Application.isPlaying;
		int i = UIDrawCall.mActiveList.size;
		while (i > 0)
		{
			UIDrawCall uidrawCall = UIDrawCall.mActiveList[--i];
			if (uidrawCall)
			{
				if (isPlaying)
				{
					NGUITools.SetActive(uidrawCall.gameObject, false);
				}
				else
				{
					NGUITools.DestroyImmediate(uidrawCall.gameObject);
				}
			}
		}
		UIDrawCall.mActiveList.Clear();
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x0006A4B4 File Offset: 0x000686B4
	public static void ReleaseAll()
	{
		UIDrawCall.ClearAll();
		UIDrawCall.ReleaseInactive();
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x0006A4C0 File Offset: 0x000686C0
	public static void ReleaseInactive()
	{
		int i = UIDrawCall.mInactiveList.size;
		while (i > 0)
		{
			UIDrawCall uidrawCall = UIDrawCall.mInactiveList[--i];
			if (uidrawCall)
			{
				NGUITools.DestroyImmediate(uidrawCall.gameObject);
			}
		}
		UIDrawCall.mInactiveList.Clear();
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x0006A514 File Offset: 0x00068714
	public static int Count(UIPanel panel)
	{
		int num = 0;
		for (int i = 0; i < UIDrawCall.mActiveList.size; i++)
		{
			if (UIDrawCall.mActiveList[i].manager == panel)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x0006A560 File Offset: 0x00068760
	public static void Destroy(UIDrawCall dc)
	{
		if (dc)
		{
			if (Application.isPlaying)
			{
				if (UIDrawCall.mActiveList.Remove(dc))
				{
					NGUITools.SetActive(dc.gameObject, false);
					UIDrawCall.mInactiveList.Add(dc);
				}
			}
			else
			{
				UIDrawCall.mActiveList.Remove(dc);
				NGUITools.DestroyImmediate(dc.gameObject);
			}
		}
	}

	// Token: 0x04000958 RID: 2392
	private const int maxIndexBufferCache = 10;

	// Token: 0x04000959 RID: 2393
	private static BetterList<UIDrawCall> mActiveList = new BetterList<UIDrawCall>();

	// Token: 0x0400095A RID: 2394
	private static BetterList<UIDrawCall> mInactiveList = new BetterList<UIDrawCall>();

	// Token: 0x0400095B RID: 2395
	[HideInInspector]
	[NonSerialized]
	public int depthStart = int.MaxValue;

	// Token: 0x0400095C RID: 2396
	[HideInInspector]
	[NonSerialized]
	public int depthEnd = int.MinValue;

	// Token: 0x0400095D RID: 2397
	[HideInInspector]
	[NonSerialized]
	public UIPanel manager;

	// Token: 0x0400095E RID: 2398
	[HideInInspector]
	[NonSerialized]
	public UIPanel panel;

	// Token: 0x0400095F RID: 2399
	[HideInInspector]
	[NonSerialized]
	public bool alwaysOnScreen;

	// Token: 0x04000960 RID: 2400
	[HideInInspector]
	[NonSerialized]
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x04000961 RID: 2401
	[HideInInspector]
	[NonSerialized]
	public BetterList<Vector3> norms = new BetterList<Vector3>();

	// Token: 0x04000962 RID: 2402
	[HideInInspector]
	[NonSerialized]
	public BetterList<Vector4> tans = new BetterList<Vector4>();

	// Token: 0x04000963 RID: 2403
	[HideInInspector]
	[NonSerialized]
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x04000964 RID: 2404
	[HideInInspector]
	[NonSerialized]
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x04000965 RID: 2405
	[HideInInspector]
	[NonSerialized]
	public bool ignoreGeometry;

	// Token: 0x04000966 RID: 2406
	private Material mMaterial;

	// Token: 0x04000967 RID: 2407
	private Texture mTexture;

	// Token: 0x04000968 RID: 2408
	private Shader mShader;

	// Token: 0x04000969 RID: 2409
	private int mClipCount;

	// Token: 0x0400096A RID: 2410
	private Transform mTrans;

	// Token: 0x0400096B RID: 2411
	private Mesh mMesh;

	// Token: 0x0400096C RID: 2412
	private MeshFilter mFilter;

	// Token: 0x0400096D RID: 2413
	private MeshRenderer mRenderer;

	// Token: 0x0400096E RID: 2414
	private Material mDynamicMat;

	// Token: 0x0400096F RID: 2415
	private int[] mIndices;

	// Token: 0x04000970 RID: 2416
	private bool mRebuildMat = true;

	// Token: 0x04000971 RID: 2417
	private bool mLegacyShader;

	// Token: 0x04000972 RID: 2418
	private int mRenderQueue = 3000;

	// Token: 0x04000973 RID: 2419
	private int mTriangles;

	// Token: 0x04000974 RID: 2420
	[NonSerialized]
	public bool isDirty;

	// Token: 0x04000975 RID: 2421
	private static List<int[]> mCache = new List<int[]>(10);

	// Token: 0x04000976 RID: 2422
	private static int[] ClipRange = new int[]
	{
		Shader.PropertyToID("_ClipRange0"),
		Shader.PropertyToID("_ClipRange1"),
		Shader.PropertyToID("_ClipRange2"),
		Shader.PropertyToID("_ClipRange4")
	};

	// Token: 0x04000977 RID: 2423
	private static int[] ClipArgs = new int[]
	{
		Shader.PropertyToID("_ClipArgs0"),
		Shader.PropertyToID("_ClipArgs1"),
		Shader.PropertyToID("_ClipArgs2"),
		Shader.PropertyToID("_ClipArgs3")
	};

	// Token: 0x0200014D RID: 333
	public enum Clipping
	{
		// Token: 0x04000979 RID: 2425
		None,
		// Token: 0x0400097A RID: 2426
		SoftClip = 3,
		// Token: 0x0400097B RID: 2427
		ConstrainButDontClip
	}
}
