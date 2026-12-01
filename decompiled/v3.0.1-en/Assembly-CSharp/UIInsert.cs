using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000AF4 RID: 2804
public class UIInsert : MonoBehaviour
{
	// Token: 0x17000DA9 RID: 3497
	// (get) Token: 0x060055BB RID: 21947 RVA: 0x001B9FCC File Offset: 0x001B81CC
	// (set) Token: 0x060055BC RID: 21948 RVA: 0x001B9FD4 File Offset: 0x001B81D4
	public int Depth
	{
		get
		{
			return this._depth;
		}
		set
		{
			if (value != this._depth)
			{
				this._depth = value;
				if (Application.isPlaying)
				{
					UIInsert.InsertAtDepth(base.gameObject, this._depth, this.useUniqueMaterialInstance, this.allOnSameDepth, false, false);
				}
			}
		}
	}

	// Token: 0x060055BD RID: 21949 RVA: 0x001BA020 File Offset: 0x001B8220
	private void Awake()
	{
		if (!string.IsNullOrEmpty(this.loadOnAwake))
		{
			this.LoadAsChild(this.loadOnAwake);
		}
		if (this.loadOnAwakeRef != null)
		{
			this.LoadAsChild(this.loadOnAwakeRef.PathWithoutExtension);
		}
		if (this.addComponentsToChildrenOnAwake)
		{
			bool flag = this.allOnSameDepth;
			UIInsert.InsertAtDepth(base.gameObject, this.Depth, this.useUniqueMaterialInstance, false, flag, this.dontOverrideDepth);
		}
	}

	// Token: 0x060055BE RID: 21950 RVA: 0x001BA098 File Offset: 0x001B8298
	private void Start()
	{
		if (this.applyStandardVFXScale)
		{
			base.transform.localScale = new Vector3(768f, 768f, 768f);
		}
	}

	// Token: 0x060055BF RID: 21951 RVA: 0x001BA0D0 File Offset: 0x001B82D0
	public GameObject LoadFromPrefab(string resourcesPath)
	{
		GameObject gameObject = this.LoadAsChild(resourcesPath);
		UIInsert.InsertAtDepth(gameObject, this.Depth, this.useUniqueMaterialInstance, true, this.allOnSameDepth, false);
		return gameObject;
	}

	// Token: 0x060055C0 RID: 21952 RVA: 0x001BA100 File Offset: 0x001B8300
	public void RemoveChildren()
	{
		for (int i = base.transform.childCount - 1; i >= 0; i--)
		{
			UnityEngine.Object.Destroy(base.transform.GetChild(i).gameObject);
		}
	}

	// Token: 0x060055C1 RID: 21953 RVA: 0x001BA144 File Offset: 0x001B8344
	public void RefreshDepth()
	{
		bool flag = this.allOnSameDepth;
		UIInsert.InsertAtDepth(base.gameObject, this.Depth, this.useUniqueMaterialInstance, false, flag, false);
	}

	// Token: 0x060055C2 RID: 21954 RVA: 0x001BA174 File Offset: 0x001B8374
	public static void InsertAtDepth(GameObject root, int depth, bool useUniqueMaterialInstance, bool assumeTargetsAreNull = false, bool allOnSameDepth = false, bool dontOverrideDepth = false)
	{
		if (root == null)
		{
			return;
		}
		List<Renderer> list = new List<Renderer>(root.GetComponentsInChildren<Renderer>(true));
		list.RemoveAll((Renderer r) => r == null || r.sharedMaterial == null);
		list.Sort(delegate(Renderer r1, Renderer r2)
		{
			int num = r1.sharedMaterial.renderQueue.CompareTo(r2.sharedMaterial.renderQueue);
			if (num == 0)
			{
				return r2.transform.position.z.CompareTo(r1.transform.position.z);
			}
			return num;
		});
		if (!assumeTargetsAreNull)
		{
			UIInsertedRenderer[] componentsInChildren = root.GetComponentsInChildren<UIInsertedRenderer>(true);
			foreach (UIInsertedRenderer uiinsertedRenderer in componentsInChildren)
			{
				uiinsertedRenderer.Target = null;
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			Renderer renderer = list[j];
			UIInsertedRenderer[] components = renderer.GetComponents<UIInsertedRenderer>();
			UIInsertedRenderer uiinsertedRenderer2 = null;
			for (int k = 0; k < components.Length; k++)
			{
				if (components[k].Target == null || components[k].Target == renderer)
				{
					uiinsertedRenderer2 = components[k];
					uiinsertedRenderer2.hasUniqueMaterialInstance = useUniqueMaterialInstance;
					break;
				}
			}
			if (uiinsertedRenderer2 == null)
			{
				uiinsertedRenderer2 = renderer.gameObject.AddComponent<UIInsertedRenderer>();
				uiinsertedRenderer2.hasUniqueMaterialInstance = useUniqueMaterialInstance;
				uiinsertedRenderer2.Target = renderer;
				uiinsertedRenderer2.depth = depth;
			}
			else
			{
				uiinsertedRenderer2.Target = renderer;
				if (!dontOverrideDepth)
				{
					uiinsertedRenderer2.depth = depth;
				}
			}
			if (!allOnSameDepth)
			{
				depth++;
			}
		}
	}

	// Token: 0x060055C3 RID: 21955 RVA: 0x001BA2FC File Offset: 0x001B84FC
	private GameObject LoadAsChild(string resourcesPath)
	{
		GameObject gameObject = Assets.Load<GameObject>(resourcesPath);
		GameObject gameObject2 = null;
		if (gameObject != null)
		{
			gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject);
			NGUITools.SetLayer(gameObject2, base.gameObject.layer);
			gameObject2.transform.parent = base.transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localScale = Vector3.one;
			Assets.Unload(gameObject);
		}
		return gameObject2;
	}

	// Token: 0x04005AAA RID: 23210
	[HideInInspector]
	[SerializeField]
	private int _depth;

	// Token: 0x04005AAB RID: 23211
	public string loadOnAwake;

	// Token: 0x04005AAC RID: 23212
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference loadOnAwakeRef;

	// Token: 0x04005AAD RID: 23213
	public bool allOnSameDepth;

	// Token: 0x04005AAE RID: 23214
	public bool addComponentsToChildrenOnAwake;

	// Token: 0x04005AAF RID: 23215
	public bool dontOverrideDepth;

	// Token: 0x04005AB0 RID: 23216
	public bool applyStandardVFXScale = true;

	// Token: 0x04005AB1 RID: 23217
	public bool useUniqueMaterialInstance;
}
