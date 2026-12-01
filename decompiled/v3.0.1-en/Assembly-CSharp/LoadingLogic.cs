using System;
using System.Collections;
using UnityEngine;

// Token: 0x020009FC RID: 2556
public class LoadingLogic : FusionScreenUI
{
	// Token: 0x140000D5 RID: 213
	// (add) Token: 0x06004DF0 RID: 19952 RVA: 0x00190CE8 File Offset: 0x0018EEE8
	// (remove) Token: 0x06004DF1 RID: 19953 RVA: 0x00190D04 File Offset: 0x0018EF04
	public event Action onReady;

	// Token: 0x17000CB5 RID: 3253
	// (get) Token: 0x06004DF2 RID: 19954 RVA: 0x00190D20 File Offset: 0x0018EF20
	public override bool AlwaysOnTop
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CB6 RID: 3254
	// (get) Token: 0x06004DF3 RID: 19955 RVA: 0x00190D24 File Offset: 0x0018EF24
	public override bool AutoOpenWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CB7 RID: 3255
	// (get) Token: 0x06004DF4 RID: 19956 RVA: 0x00190D28 File Offset: 0x0018EF28
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CB8 RID: 3256
	// (get) Token: 0x06004DF5 RID: 19957 RVA: 0x00190D2C File Offset: 0x0018EF2C
	public override bool IsFullscreen
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CB9 RID: 3257
	// (get) Token: 0x06004DF6 RID: 19958 RVA: 0x00190D30 File Offset: 0x0018EF30
	public override float BackgroundUIFadeTime
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000CBA RID: 3258
	// (get) Token: 0x06004DF7 RID: 19959 RVA: 0x00190D38 File Offset: 0x0018EF38
	// (set) Token: 0x06004DF8 RID: 19960 RVA: 0x00190D40 File Offset: 0x0018EF40
	public bool IsWarmedUp { get; private set; }

	// Token: 0x17000CBB RID: 3259
	// (get) Token: 0x06004DF9 RID: 19961 RVA: 0x00190D4C File Offset: 0x0018EF4C
	// (set) Token: 0x06004DFA RID: 19962 RVA: 0x00190D54 File Offset: 0x0018EF54
	public bool ShouldFade { get; set; }

	// Token: 0x17000CBC RID: 3260
	// (get) Token: 0x06004DFB RID: 19963 RVA: 0x00190D60 File Offset: 0x0018EF60
	private UIPanel Panel
	{
		get
		{
			if (this._panel == null)
			{
				this._panel = base.GetComponent<UIPanel>();
			}
			return this._panel;
		}
	}

	// Token: 0x06004DFC RID: 19964 RVA: 0x00190D88 File Offset: 0x0018EF88
	private void Awake()
	{
		if (this.Panel != null)
		{
			this.Panel.alpha = 0f;
		}
	}

	// Token: 0x06004DFD RID: 19965 RVA: 0x00190DAC File Offset: 0x0018EFAC
	private void Start()
	{
		this.IsWarmedUp = false;
		this._isWarmingUp = false;
		this.InitializeLoadingScreen();
	}

	// Token: 0x06004DFE RID: 19966 RVA: 0x00190DC4 File Offset: 0x0018EFC4
	public void InitializeLoadingScreen()
	{
		if (this._loadingScreen == null)
		{
			this._loadingScreen = GlobalUIData.Instance.GetRandomLoadingScreen();
		}
		if (this._loadingScreen.type == GlobalUIData.eLoadingScreenType.NPC)
		{
			string texturePath = this._loadingScreen.npcModel.faction.GetTexturePath();
			if (!string.IsNullOrEmpty(texturePath))
			{
				EventDelegate.Add(this.npcHookups.factionIcon.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
				this.npcHookups.factionIcon.LoadMainTexture(texturePath);
			}
			else
			{
				this.npcHookups.factionIcon.width = 0;
			}
		}
		if (this._loadingScreen.image != null)
		{
			EventDelegate.Add(this.background.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
			this.background.LoadMainTexture(this._loadingScreen.image.fileName);
		}
		else
		{
			this.OnBackgroundLoaded();
		}
		this.itemContainer.SetActive(false);
		this.npcContainer.SetActive(false);
		this.tipContainer.SetActive(this._loadingScreen.type != GlobalUIData.eLoadingScreenType.NONE);
		this._rotatingTip.text = GlobalStringData.Instance.GetRandomLoadingTip();
		UITextureAsync[] componentsInChildren = base.GetComponentsInChildren<UITextureAsync>();
		this._numTexturesToLoad = ((componentsInChildren == null) ? 0 : componentsInChildren.Length);
		this._texturesLoading = this._numTexturesToLoad;
		if (this.logoVFX != null)
		{
			this.logoVFX.SetActive(false);
		}
	}

	// Token: 0x06004DFF RID: 19967 RVA: 0x00190F48 File Offset: 0x0018F148
	public void SetLoadingScreen(GlobalUIData.LoadingScreenSettings settings)
	{
		this._loadingScreen = settings;
	}

	// Token: 0x06004E00 RID: 19968 RVA: 0x00190F54 File Offset: 0x0018F154
	public void ShowNewLoadingScreen()
	{
		this.UnregisterEvents();
		this.SetLoadingScreen(null);
		this.InitializeLoadingScreen();
	}

	// Token: 0x06004E01 RID: 19969 RVA: 0x00190F6C File Offset: 0x0018F16C
	public override void Show(bool isShowing, float uiFadeTime)
	{
	}

	// Token: 0x06004E02 RID: 19970 RVA: 0x00190F70 File Offset: 0x0018F170
	public override void WillShow()
	{
	}

	// Token: 0x06004E03 RID: 19971 RVA: 0x00190F74 File Offset: 0x0018F174
	public override IEnumerator OnOpened()
	{
		if (this._rotatingTip != null && !string.IsNullOrEmpty(this._launchParameter))
		{
			this._rotatingTip.LiteralText = this._launchParameter;
		}
		if (this.Panel != null)
		{
			this.Panel.alpha = 1f;
		}
		yield return null;
		UIUtils.ShowPlatformSpinner();
		yield break;
	}

	// Token: 0x06004E04 RID: 19972 RVA: 0x00190F90 File Offset: 0x0018F190
	public override IEnumerator OnClosed()
	{
		float time = 0f;
		if (this.ShouldFade)
		{
			while (time < 0.5f)
			{
				yield return null;
				time += Time.deltaTime;
				if (this.Panel != null)
				{
					this.Panel.alpha = 1f - time / 0.5f;
				}
			}
		}
		UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x06004E05 RID: 19973 RVA: 0x00190FAC File Offset: 0x0018F1AC
	protected override void OnDestroy()
	{
		if (this._loadingScreen != null)
		{
			this._loadingScreen.UnloadResourceReferences();
		}
		DungeonSetupManager.Instance.ShouldWaitOnTransition = false;
		this.UnregisterEvents();
		base.OnDestroy();
	}

	// Token: 0x06004E06 RID: 19974 RVA: 0x00190FE8 File Offset: 0x0018F1E8
	public void UnregisterEvents()
	{
		EventDelegate.Remove(this.npcHookups.factionIcon.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
		EventDelegate.Remove(this.background.onTextureLoaded, new EventDelegate.Callback(this.OnTextureLoaded));
	}

	// Token: 0x06004E07 RID: 19975 RVA: 0x00191034 File Offset: 0x0018F234
	public void NotifyOnReady(Action onReadyCallback)
	{
		if (onReadyCallback != null)
		{
			if (this.IsWarmedUp)
			{
				onReadyCallback();
			}
			else
			{
				this.onReady = (Action)Delegate.Combine(this.onReady, onReadyCallback);
			}
		}
	}

	// Token: 0x06004E08 RID: 19976 RVA: 0x0019106C File Offset: 0x0018F26C
	public void OnLogoLoaded()
	{
		this.OnTextureLoaded();
	}

	// Token: 0x06004E09 RID: 19977 RVA: 0x00191074 File Offset: 0x0018F274
	public void OnLogoFailedToLoad()
	{
		this.OnTextureLoaded();
	}

	// Token: 0x06004E0A RID: 19978 RVA: 0x0019107C File Offset: 0x0018F27C
	public void OnBackgroundLoaded()
	{
		this.OnTextureLoaded();
	}

	// Token: 0x06004E0B RID: 19979 RVA: 0x00191084 File Offset: 0x0018F284
	public void OnBackgroundFailedToLoad()
	{
		this.OnTextureLoaded();
	}

	// Token: 0x06004E0C RID: 19980 RVA: 0x0019108C File Offset: 0x0018F28C
	public void OnTextureLoaded()
	{
		this._texturesLoading--;
		if (this._texturesLoading <= 0)
		{
			this._texturesLoading = this._numTexturesToLoad;
			if (!this._isWarmingUp)
			{
				this._isWarmingUp = true;
				base.StartCoroutine(this.WaitForWarmup());
			}
		}
	}

	// Token: 0x06004E0D RID: 19981 RVA: 0x001910E0 File Offset: 0x0018F2E0
	private IEnumerator WaitForWarmup()
	{
		UITextureAsync[] textures = base.GetComponentsInChildren<UITextureAsync>();
		if (textures != null)
		{
			bool loading;
			do
			{
				yield return new WaitForEndOfFrame();
				loading = false;
				for (int i = 0; i < textures.Length; i++)
				{
					if (!textures[i].IsTextureLoaded && !string.IsNullOrEmpty(textures[i].loadingPath))
					{
						loading = true;
					}
				}
			}
			while (loading);
		}
		yield return new WaitForEndOfFrame();
		switch (this._loadingScreen.type)
		{
		case GlobalUIData.eLoadingScreenType.GEAR:
			this.SetupItem();
			break;
		case GlobalUIData.eLoadingScreenType.NPC:
			this.SetupNPC();
			break;
		case GlobalUIData.eLoadingScreenType.LOCATION:
			this.SetupLocation();
			break;
		}
		this.IsWarmedUp = true;
		if (this.onReady != null)
		{
			this.onReady();
			this.onReady = null;
		}
		yield break;
	}

	// Token: 0x06004E0E RID: 19982 RVA: 0x001910FC File Offset: 0x0018F2FC
	private void SetupItem()
	{
		this.itemContainer.SetActive(true);
		this.tipContainer.SetActive(false);
		string location = this._loadingScreen.armoryModel.location;
		this.itemDetails.locationLabel.text = ((!string.IsNullOrEmpty(location)) ? location : "ID_UI_Role_Unknown");
		this.itemDetails.name.text = (string.IsNullOrEmpty(this._loadingScreen.displayNameOverride) ? this._loadingScreen.armoryModel.displayName : this._loadingScreen.displayNameOverride);
		this.itemDetails.name.color = ((eItemRarity)this._loadingScreen.armoryModel.Rarity).GetColor();
		ItemModel itemModel = this._loadingScreen.armoryModel.GetMainItem() as ItemModel;
		if (itemModel != null)
		{
			UIRarityStars.SetupRarityForItem(itemModel, this.itemDetails.stars, this.itemDetails.rarityLabel, false);
		}
		else
		{
			this.itemDetails.stars.SetStars(this._loadingScreen.armoryModel.Rarity, this._loadingScreen.armoryModel.Rarity);
		}
		this.itemDetails.typeLabel.text = this._loadingScreen.armoryModel.Type.GetLocalizedName();
		this.itemDetails.typeSprite.spriteName = this._loadingScreen.armoryModel.Type.GetSprite();
	}

	// Token: 0x06004E0F RID: 19983 RVA: 0x00191280 File Offset: 0x0018F480
	private void SetupNPC()
	{
		this.npcContainer.SetActive(true);
		this.npcHookups.name.text = this._loadingScreen.npcModel.displayNamesLevelSpecific.GetCurrent().displayName;
		eFaction faction = this._loadingScreen.npcModel.faction;
		string localizedName = faction.GetLocalizedName();
		if (!string.IsNullOrEmpty(localizedName))
		{
			this.npcHookups.factionName.LiteralText = localizedName;
			this.npcHookups.factionTitle.text = ((!(faction.GetLeader() == this._loadingScreen.npcModel)) ? "ID_UIPREFAB_Faction" : "ID_UIPREFAB_FactionLeader");
			this.npcHookups.factionTitle.gameObject.SetActive(true);
			this.npcHookups.factionName.gameObject.SetActive(true);
		}
		else
		{
			this.npcHookups.factionTitle.gameObject.SetActive(false);
			this.npcHookups.factionName.gameObject.SetActive(false);
		}
	}

	// Token: 0x06004E10 RID: 19984 RVA: 0x00191390 File Offset: 0x0018F590
	private void SetupLocation()
	{
		this.locationContainer.SetActive(true);
		this.tipContainer.SetActive(false);
		this.locationDetails.locationLabel1.text = this._loadingScreen.locationName1;
		this.locationDetails.locationLabel2.text = this._loadingScreen.locationName2;
	}

	// Token: 0x06004E11 RID: 19985 RVA: 0x001913EC File Offset: 0x0018F5EC
	public override bool TakeBackButtonAction()
	{
		return true;
	}

	// Token: 0x0400524C RID: 21068
	private bool _isWarmingUp;

	// Token: 0x0400524D RID: 21069
	public UILabel _rotatingTip;

	// Token: 0x0400524E RID: 21070
	public GameObject tipContainer;

	// Token: 0x0400524F RID: 21071
	public GameObject itemContainer;

	// Token: 0x04005250 RID: 21072
	public GameObject npcContainer;

	// Token: 0x04005251 RID: 21073
	public GameObject locationContainer;

	// Token: 0x04005252 RID: 21074
	public UITextureAsync background;

	// Token: 0x04005253 RID: 21075
	public UITextureAsync logo;

	// Token: 0x04005254 RID: 21076
	public GameObject logoVFX;

	// Token: 0x04005255 RID: 21077
	private int _numTexturesToLoad;

	// Token: 0x04005256 RID: 21078
	private int _texturesLoading;

	// Token: 0x04005257 RID: 21079
	private UIPanel _panel;

	// Token: 0x04005258 RID: 21080
	private GlobalUIData.LoadingScreenSettings _loadingScreen;

	// Token: 0x04005259 RID: 21081
	public LoadingLogic.ItemDetailHookups itemDetails;

	// Token: 0x0400525A RID: 21082
	public LoadingLogic.NPCDetailHookups npcHookups;

	// Token: 0x0400525B RID: 21083
	public LoadingLogic.LocationDetailHookups locationDetails;

	// Token: 0x020009FD RID: 2557
	[Serializable]
	public class ItemDetailHookups
	{
		// Token: 0x0400525F RID: 21087
		public UILabel name;

		// Token: 0x04005260 RID: 21088
		public UIRarityStars stars;

		// Token: 0x04005261 RID: 21089
		public UIRarityLabel rarityLabel;

		// Token: 0x04005262 RID: 21090
		public UILabel typeLabel;

		// Token: 0x04005263 RID: 21091
		public UISprite typeSprite;

		// Token: 0x04005264 RID: 21092
		public UILabel locationLabel;
	}

	// Token: 0x020009FE RID: 2558
	[Serializable]
	public class NPCDetailHookups
	{
		// Token: 0x04005265 RID: 21093
		public UILabel name;

		// Token: 0x04005266 RID: 21094
		public UILabel factionTitle;

		// Token: 0x04005267 RID: 21095
		public UILabel factionName;

		// Token: 0x04005268 RID: 21096
		public UITextureAsync factionIcon;
	}

	// Token: 0x020009FF RID: 2559
	[Serializable]
	public class LocationDetailHookups
	{
		// Token: 0x04005269 RID: 21097
		public UILabel locationLabel1;

		// Token: 0x0400526A RID: 21098
		public UILabel locationLabel2;
	}
}
