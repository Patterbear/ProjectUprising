using System;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x020007C7 RID: 1991
public class TitleSequence : MonoBehaviour
{
	// Token: 0x060039C2 RID: 14786 RVA: 0x00145B6C File Offset: 0x00143D6C
	public static void SetPaused(bool paused)
	{
		TitleSequence.SetSpeed((float)((!paused) ? 1 : 0));
	}

	// Token: 0x060039C3 RID: 14787 RVA: 0x00145B84 File Offset: 0x00143D84
	private void Awake()
	{
		TitleSequence.isOpen = true;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		this.overlay = UIHierarchyHelper.Instance.LoadAndPlace("Bundles/TitleSequences/UI_TitleSequence_Overlay", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), true);
		for (int i = 0; i < this.locedData.Length; i++)
		{
			this.SetLocalizedAsset(this.locedData[i]);
		}
	}

	// Token: 0x060039C4 RID: 14788 RVA: 0x00145BF4 File Offset: 0x00143DF4
	private void OnDestroy()
	{
		TitleSequence.isOpen = false;
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		UnityEngine.Object.Destroy(this.overlay);
	}

	// Token: 0x060039C5 RID: 14789 RVA: 0x00145C20 File Offset: 0x00143E20
	public void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
	}

	// Token: 0x060039C6 RID: 14790 RVA: 0x00145C28 File Offset: 0x00143E28
	private static void SetSpeed(float speed)
	{
		UnityEngine.Time.timeScale = speed;
	}

	// Token: 0x060039C7 RID: 14791 RVA: 0x00145C30 File Offset: 0x00143E30
	private void SetLocalizedAsset(TitleSequence.LocalObjectData locData)
	{
		if (locData != null && locData.localizedObject != null && locData.LocAssets != null)
		{
			ResourcesReference localizedRefAsset = this.GetLocalizedRefAsset(locData);
			if (localizedRefAsset == null)
			{
				DebugSystem.LogError("Error loading localized resource in title sequence!");
				return;
			}
			localizedRefAsset.Preload();
			TitleSequence.eLocObjectType localizedObjType = locData.localizedObjType;
			if (localizedObjType != TitleSequence.eLocObjectType.meshObject)
			{
				if (localizedObjType == TitleSequence.eLocObjectType.textureObject)
				{
					string extension = Path.GetExtension(localizedRefAsset.PathWithoutExtension);
					Texture2D texture2D = FusionLoader.Load<Texture2D>(localizedRefAsset.PathWithoutExtension, false, FusionLoader.ExtensionForString(extension));
					Renderer component = locData.localizedObject.GetComponent<Renderer>();
					if (component != null && texture2D != null)
					{
						component.material.SetTexture("_MainTex", texture2D);
					}
				}
			}
			else
			{
				localizedRefAsset.Preload();
				MeshFilter component2 = locData.localizedObject.GetComponent<MeshFilter>();
				if (component2 != null)
				{
					component2.mesh = (localizedRefAsset.Value as Mesh);
				}
			}
		}
	}

	// Token: 0x060039C8 RID: 14792 RVA: 0x00145D2C File Offset: 0x00143F2C
	private ResourcesReference GetLocalizedRefAsset(TitleSequence.LocalObjectData locData)
	{
		Language localizationLanguage = Localizer.GetLocalizationLanguage();
		for (int i = 0; i < locData.LocAssets.Length; i++)
		{
			if (locData.LocAssets[i].loc == localizationLanguage)
			{
				return locData.LocAssets[i].pathRef;
			}
		}
		return null;
	}

	// Token: 0x040042EE RID: 17134
	public TitleSequence.LocalObjectData[] locedData = new TitleSequence.LocalObjectData[]
	{
		new TitleSequence.LocalObjectData()
	};

	// Token: 0x040042EF RID: 17135
	public static bool isOpen;

	// Token: 0x040042F0 RID: 17136
	public static eTitleSequence currentTitleSequence = eTitleSequence.Act1Title;

	// Token: 0x040042F1 RID: 17137
	private GameObject overlay;

	// Token: 0x020007C8 RID: 1992
	public enum eLocObjectType
	{
		// Token: 0x040042F3 RID: 17139
		meshObject = 1,
		// Token: 0x040042F4 RID: 17140
		textureObject
	}

	// Token: 0x020007C9 RID: 1993
	[System.Serializable]
	public class LocalObjectData
	{
		// Token: 0x060039C9 RID: 14793 RVA: 0x00145D7C File Offset: 0x00143F7C
		public LocalObjectData()
		{
			new TitleSequence.LocalObjectData(null);
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x00145DB4 File Offset: 0x00143FB4
		public LocalObjectData(GameObject inGO)
		{
			this.localizedObject = inGO;
			this.localizedObjType = TitleSequence.eLocObjectType.meshObject;
			this.LocAssets = new TitleSequence.LocalRefData[]
			{
				new TitleSequence.LocalRefData()
			};
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x00145E04 File Offset: 0x00144004
		public LocalObjectData(GameObject inGO, TitleSequence.eLocObjectType locType, TitleSequence.LocalRefData inLocAsset)
		{
			this.localizedObject = inGO;
			this.localizedObjType = locType;
			this.LocAssets = new TitleSequence.LocalRefData[]
			{
				inLocAsset
			};
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x00145E50 File Offset: 0x00144050
		public LocalObjectData(GameObject inGO, TitleSequence.eLocObjectType locType, TitleSequence.LocalRefData[] inLocAssets)
		{
			this.localizedObject = inGO;
			this.localizedObjType = locType;
			this.LocAssets = inLocAssets;
		}

		// Token: 0x040042F5 RID: 17141
		public GameObject localizedObject;

		// Token: 0x040042F6 RID: 17142
		public TitleSequence.eLocObjectType localizedObjType = TitleSequence.eLocObjectType.meshObject;

		// Token: 0x040042F7 RID: 17143
		public TitleSequence.LocalRefData[] LocAssets = new TitleSequence.LocalRefData[]
		{
			new TitleSequence.LocalRefData()
		};
	}

	// Token: 0x020007CA RID: 1994
	[System.Serializable]
	public class LocalRefData
	{
		// Token: 0x060039CD RID: 14797 RVA: 0x00145E94 File Offset: 0x00144094
		public LocalRefData()
		{
			this.pathRef = new ResourcesReference();
			this.loc = Language.Unknown;
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x00145EBC File Offset: 0x001440BC
		public LocalRefData(ResourcesReference inRef, Language inLoc)
		{
			this.pathRef = inRef;
			this.loc = inLoc;
		}

		// Token: 0x040042F8 RID: 17144
		public ResourcesReference pathRef = new ResourcesReference();

		// Token: 0x040042F9 RID: 17145
		public Language loc;
	}
}
