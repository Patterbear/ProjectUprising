using System;
using System.Collections;
using EB;
using Fabric;
using UnityEngine;

// Token: 0x02000955 RID: 2389
public class CreditsUIController : FusionScreenUI
{
	// Token: 0x06004824 RID: 18468 RVA: 0x00173B08 File Offset: 0x00171D08
	public void Awake()
	{
		this.LoadCredits();
		global::EventManager.instance.AddListener<UnhandledBackButtonEvent>(new global::EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x06004825 RID: 18469 RVA: 0x00173B28 File Offset: 0x00171D28
	public void Update()
	{
		this.uiScrollView.transform.localPosition += Vector3.up * this.speed;
	}

	// Token: 0x06004826 RID: 18470 RVA: 0x00173B60 File Offset: 0x00171D60
	protected override void OnDestroy()
	{
		global::EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new global::EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		FusionAudio.PostEvent(FusionAudio.eEvent.Music_Credits, false);
		this.UnloadAudioPrefab();
		this._creditsAudioPrefabInstance = null;
		this._creditsAudioPrefabIsLoaded = false;
		base.OnDestroy();
	}

	// Token: 0x06004827 RID: 18471 RVA: 0x00173BAC File Offset: 0x00171DAC
	public void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		base.Close();
	}

	// Token: 0x06004828 RID: 18472 RVA: 0x00173BBC File Offset: 0x00171DBC
	private void LoadCredits()
	{
		this.m_creditsData = Assets.Load<CreditsData>("Bundles/DataModels/CreditsData");
		base.StartCoroutine(this.CreateCredits());
	}

	// Token: 0x06004829 RID: 18473 RVA: 0x00173BDC File Offset: 0x00171DDC
	private IEnumerator CreateCredits()
	{
		this.m_originalOffset = this.uiTable.transform.localPosition;
		for (int i = 0; i < this.m_creditsData.Groups.Count; i++)
		{
			ListedCreditUI item = NGUITools.AddChild(this.uiTable.gameObject, this.ListedCreditUI_Prefab).GetComponent<ListedCreditUI>();
			item.LabelTitle.LiteralText = this.m_creditsData.Groups[i];
			item.LabelName.LiteralText = this.m_creditsData.Members[i];
			this.uiTable.Reposition();
			this.uiTable.transform.localPosition = this.m_originalOffset;
			if (i == this.m_creditsData.Groups.Count - 1)
			{
				CreditsEnd creditsEnd = item.gameObject.AddComponent<CreditsEnd>();
				creditsEnd.creditsUIController = this;
			}
			yield return null;
		}
		ListedCreditUI emptySpaceAtEnd = NGUITools.AddChild(this.uiTable.gameObject, this.ListedCreditUI_Prefab).GetComponent<ListedCreditUI>();
		emptySpaceAtEnd.LabelTitle.LiteralText = string.Empty;
		emptySpaceAtEnd.LabelName.LiteralText = "\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n\n";
		this.uiTable.Reposition();
		this.uiTable.transform.localPosition = this.m_originalOffset;
		this.LoadAudioPrefab();
		FusionAudio.PostEvent(FusionAudio.eEvent.Music_Credits, true);
		yield break;
	}

	// Token: 0x0600482A RID: 18474 RVA: 0x00173BF8 File Offset: 0x00171DF8
	private void LoadAudioPrefab()
	{
		UnityEngine.Object @object = FusionLoader.Load("Assets/Bundles/Audio/MUS_Credits", eFileExtension.PREFAB);
		if (@object != null)
		{
			this._creditsAudioPrefabInstance = (UnityEngine.Object.Instantiate(@object) as GameObject);
			if (this._creditsAudioPrefabInstance != null)
			{
				FabricManager.Instance.LoadAsset(this._creditsAudioPrefabInstance, CreditsUIController.GetAudioScenePos('_'));
				this._creditsAudioPrefabIsLoaded = true;
			}
		}
		if (this._creditsAudioPrefabIsLoaded)
		{
			FusionAudio.LogDebugInfo(string.Format("Load credits audio prefab {0} success", "Assets/Bundles/Audio/MUS_Credits"));
		}
	}

	// Token: 0x0600482B RID: 18475 RVA: 0x00173C7C File Offset: 0x00171E7C
	private void UnloadAudioPrefab()
	{
		if (this._creditsAudioPrefabIsLoaded)
		{
			if (this._creditsAudioPrefabInstance != null)
			{
				FabricManager.Instance.UnloadAsset(HierarchyUtils.GetTransformPath(this._creditsAudioPrefabInstance.transform, '_'), true);
				FusionAudio.LogDebugInfo(string.Format("Credits: Unloaded audio prefab {0}", this._creditsAudioPrefabInstance.name));
				UnityEngine.Object.Destroy(this._creditsAudioPrefabInstance);
			}
			this._creditsAudioPrefabInstance = null;
			this._creditsAudioPrefabIsLoaded = false;
		}
	}

	// Token: 0x0600482C RID: 18476 RVA: 0x00173CF8 File Offset: 0x00171EF8
	public static string GetAudioScenePos(char separator = '/')
	{
		return string.Format("Audio{0}UIMusic", separator);
	}

	// Token: 0x04004D6F RID: 19823
	private const string _CreditsAudioPrefabAssetPath = "Assets/Bundles/Audio/MUS_Credits";

	// Token: 0x04004D70 RID: 19824
	public GameObject ListedCreditUI_Prefab;

	// Token: 0x04004D71 RID: 19825
	public UIScrollView uiScrollView;

	// Token: 0x04004D72 RID: 19826
	public UITable uiTable;

	// Token: 0x04004D73 RID: 19827
	[Header("Credits Options:")]
	public float speed = 5f;

	// Token: 0x04004D74 RID: 19828
	private Vector3 m_originalOffset;

	// Token: 0x04004D75 RID: 19829
	private CreditsData m_creditsData;

	// Token: 0x04004D76 RID: 19830
	private bool _creditsAudioPrefabIsLoaded;

	// Token: 0x04004D77 RID: 19831
	private GameObject _creditsAudioPrefabInstance;
}
