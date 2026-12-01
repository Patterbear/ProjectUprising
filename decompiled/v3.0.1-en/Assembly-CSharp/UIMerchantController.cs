using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Fabric;
using UnityEngine;

// Token: 0x02000780 RID: 1920
[Tutorial("Trainer Shop", null, null, false, -1, null)]
public class UIMerchantController : FusionScreenUI
{
	// Token: 0x0600382E RID: 14382 RVA: 0x0013D11C File Offset: 0x0013B31C
	public static string GetMerchantAudioEventName(CharacterModel merchantModel, UIMerchantController.eMerchantSpeechType type)
	{
		return string.Format("DLG_{0}_{1}", merchantModel.name.Replace("/", string.Empty), type.ToString());
	}

	// Token: 0x0600382F RID: 14383 RVA: 0x0013D154 File Offset: 0x0013B354
	public void Setup(CharacterModel pCharacter)
	{
		this.character = pCharacter;
		base.gameObject.name = "UI_" + this.character.merchantType.ToString() + "_Container";
		this.UpdateInventory();
		this.LoadMerchantAudioPrefab();
		this.LoadUIPrefabs();
		this.merchantName.text = this.ProcessForTranslation("ID_TRAINER_Name_", this.character.name);
		this.merchantTitle.text = this.ProcessForTranslation("ID_TRAINER_Title_", this.character.name);
		this.merchantSpeech.text = this.ProcessForTranslation("ID_TRAINER_GreetingSpeech_", this.character.name);
		this.scene = (this.scene ?? UIScene.LoadScene(false));
		this.scene.SetLocator(this.locatorWidget);
		this.scene.InitializeCharacter(this.character, true);
		this.scene.PlaceBehindNewUI();
		this.RenderStore();
		Bounds bounds = this.tabClipViewPanel.gameObject.GetComponent<UIScrollView>().bounds;
		Vector3 a = this.tabClipViewPanel.localCorners[1];
		this.tabClipViewPanel.transform.localPosition = a - new Vector3(bounds.min.x, bounds.max.y, 0f);
		this.tabOriginalPos = this.tabbedItemsColumnGrid.transform.localPosition;
		this.tabMoveUnit = new Vector3(this.tabbedItemsColumnGrid.cellWidth, 0f, 0f);
		this.ShowMerchant();
		this.PlayMerchantSpeechAudio(UIMerchantController.eMerchantSpeechType.Greeting);
	}

	// Token: 0x06003830 RID: 14384 RVA: 0x0013D308 File Offset: 0x0013B508
	public void BuyItem(MerchantItem item)
	{
		if (!item.OwnItem)
		{
			bool flag = true;
			foreach (RedeemerItem redeemer in this.merchantItemDetails.Item.Pricing.Buy)
			{
				if (!StoreHelper.CharacterHasCurrency(redeemer))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Merchant/UI_PurchaseMerchantItem_Popup", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
				MerchantPopupController component = gameObject.GetComponent<MerchantPopupController>();
				component.Item = this.merchantItemDetails.Item;
				component.onPurchased += this.OnItemPurchased;
			}
			else
			{
				GameObject gameObject2 = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Merchant/UI_MerchantItemRequirements_Popup", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
				gameObject2.GetComponent<RequirementsController>().Pricing = this.merchantItemDetails.Item.Pricing;
			}
		}
		else
		{
			DebugSystem.LogWarning("Attempting to purchase when it is already owned!");
		}
	}

	// Token: 0x06003831 RID: 14385 RVA: 0x0013D42C File Offset: 0x0013B62C
	protected virtual void OnItemPurchased(bool success)
	{
		if (this == null)
		{
			return;
		}
		if (success)
		{
			if (this.merchantItemDetails.Item != null && this.merchantItemDetails.Item.Item is AbilityModel)
			{
				global::EventManager.instance.Raise(new AbilityPurchasedEvent());
				global::EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.AbilityPurchased));
			}
			this.UpdateInventory();
			this.DeselectAll();
			this.RenderStore();
			this.merchantSpeech.text = this.ProcessForTranslation("ID_TRAINER_PurchaseSpeech_", this.character.name);
			this.PlayMerchantSpeechAudio(UIMerchantController.eMerchantSpeechType.Purchased);
		}
	}

	// Token: 0x06003832 RID: 14386 RVA: 0x0013D4D0 File Offset: 0x0013B6D0
	protected void Awake()
	{
		this.merchantManager = Hub.Instance.GetManager<MerchantManager>();
		this.notificationManager = Hub.Instance.GetManager<CharacterNotificationManager>();
		CharacterNotificationManager characterNotificationManager = this.notificationManager;
		characterNotificationManager.OnQuestChanged = (EB.Action<QuestChangedData>)Delegate.Combine(characterNotificationManager.OnQuestChanged, new EB.Action<QuestChangedData>(this.OnQuestChanged));
		UIWindowingSystem.Instance.onWindowOpens += this.UpdateSceneState;
		UIWindowingSystem.Instance.onWindowCloses += this.UpdateSceneState;
	}

	// Token: 0x06003833 RID: 14387 RVA: 0x0013D550 File Offset: 0x0013B750
	protected override void OnDestroy()
	{
		base.OnDestroy();
		CharacterNotificationManager characterNotificationManager = this.notificationManager;
		characterNotificationManager.OnQuestChanged = (EB.Action<QuestChangedData>)Delegate.Remove(characterNotificationManager.OnQuestChanged, new EB.Action<QuestChangedData>(this.OnQuestChanged));
		UIWindowingSystem.Instance.onWindowOpens -= this.UpdateSceneState;
		UIWindowingSystem.Instance.onWindowCloses -= this.UpdateSceneState;
		this.UnloadMerchantAudioPrefab();
		this.UnloadUIPrefabs();
		if (this.scene != null)
		{
			this.scene.Destroy();
		}
	}

	// Token: 0x06003834 RID: 14388 RVA: 0x0013D5E0 File Offset: 0x0013B7E0
	protected void OnQuestChanged(QuestChangedData changeData)
	{
		QuestLine questLine = null;
		foreach (MerchantItem merchantItem in this.merchantInventory)
		{
			if (merchantItem.Item != null && merchantItem.Item is QuestLine)
			{
				if ((merchantItem.Item as QuestLine).Id == changeData.QuestLineId)
				{
					questLine = (merchantItem.Item as QuestLine);
					break;
				}
			}
		}
		if (questLine != null)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Merchant/UI_ForceQuestDetails_Container");
			GameObject gameObject2 = UIHierarchyHelper.Instance.LoadAndPlace(gameObject, UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center));
			gameObject2.GetComponent<MerchantQuestController>().Setup(questLine);
			Assets.Unload(gameObject);
		}
	}

	// Token: 0x06003835 RID: 14389 RVA: 0x0013D6D4 File Offset: 0x0013B8D4
	protected void OnTabSelected(MerchantTabController tab)
	{
		int num = 0;
		for (int i = 0; i < this.merchantTabs.Count; i++)
		{
			if (this.merchantTabs[i] == tab)
			{
				this.merchantTabs[i].isSelected = true;
				num = i;
			}
			else
			{
				this.merchantTabs[i].isSelected = false;
			}
		}
		this.tabbedItemsColumnGrid.transform.localPosition = this.tabOriginalPos - (float)num * this.tabMoveUnit;
		this.tabbedItemsColumnGrid.Reposition();
		this.itemGroupTabTable.Reposition();
	}

	// Token: 0x06003836 RID: 14390 RVA: 0x0013D780 File Offset: 0x0013B980
	protected void OnItemSelected(MerchantItem item)
	{
		this.Select(item);
	}

	// Token: 0x06003837 RID: 14391 RVA: 0x0013D78C File Offset: 0x0013B98C
	protected void UpdateInventory()
	{
		if (this.character == null)
		{
			DebugSystem.LogError("Character assigned is null, can not get inventory!");
			return;
		}
		this.merchantInventory = this.merchantManager.GetInventory(this.character);
		this.GetItemTypes(this.merchantInventory);
	}

	// Token: 0x06003838 RID: 14392 RVA: 0x0013D7D8 File Offset: 0x0013B9D8
	protected void GetItemTypes(List<MerchantItem> merchantItems)
	{
		foreach (KeyValuePair<MerchantTabModel, List<MerchantItem>> keyValuePair in this.merchantItemsByType)
		{
			keyValuePair.Value.Clear();
		}
		for (int i = 0; i < merchantItems.Count; i++)
		{
			MerchantTabModel tabModel = merchantItems[i].TabModel;
			if (!(tabModel == null))
			{
				if (this.merchantItemsByType.ContainsKey(tabModel))
				{
					this.merchantItemsByType[tabModel].Add(merchantItems[i]);
				}
				else
				{
					List<MerchantItem> list = new List<MerchantItem>();
					list.Add(merchantItems[i]);
					this.merchantItemsByType[tabModel] = list;
				}
			}
		}
		foreach (List<MerchantItem> list2 in this.merchantItemsByType.Values)
		{
			list2.Sort(delegate(MerchantItem a, MerchantItem b)
			{
				if (a.Priority != b.Priority)
				{
					return a.Priority.CompareTo(b.Priority);
				}
				return a.LocalizedTitle.CompareTo(b.LocalizedTitle);
			});
		}
	}

	// Token: 0x06003839 RID: 14393 RVA: 0x0013D944 File Offset: 0x0013BB44
	protected void RenderStore()
	{
		int num = 0;
		if (this.merchantTabs != null)
		{
			for (int i = 0; i < this.merchantTabs.Count; i++)
			{
				if (this.merchantTabs[i].isSelected)
				{
					num = i;
					break;
				}
			}
		}
		this.ClearStore();
		if (this.merchantItemsByType.Count > 1)
		{
			int num2 = 0;
			this.nonTabbedContainer.SetActive(false);
			this.tabbedContainer.SetActive(true);
			foreach (KeyValuePair<MerchantTabModel, List<MerchantItem>> keyValuePair in this.merchantItemsByType)
			{
				if (num2 >= this.tabbedItemsGrids.Length)
				{
					UnityEngine.Debug.LogError("out of index!");
					break;
				}
				this.tabbedItemsGrids[num2].gameObject.SetActive(true);
				MerchantTabController component = NGUITools.AddChild(this.itemGroupTabTable.gameObject, this.tabItemPrefab).GetComponent<MerchantTabController>();
				component.Setup(keyValuePair.Key, new System.Action<MerchantTabController>(this.OnTabSelected));
				if (num2 == num)
				{
					component.isSelected = true;
				}
				this.merchantTabs.Add(component);
				foreach (MerchantItem merchantItem in keyValuePair.Value)
				{
					GameObject itemPrefab = this.GetItemPrefab(merchantItem);
					if (itemPrefab != null)
					{
						GameObject gameObject = NGUITools.AddChild(this.tabbedItemsGrids[num2].gameObject, itemPrefab);
						gameObject.GetComponent<MerchantItemController>().Setup(merchantItem, new System.Action<MerchantItem>(this.OnItemSelected));
						this.merchantItems.Add(gameObject);
					}
					else
					{
						DebugSystem.LogError("Could not find ItemPrefab mapping for item: " + merchantItem.StoreItem.Name);
					}
				}
				num2++;
			}
			Coroutines.NextFrame(delegate
			{
				if (this == null)
				{
					return;
				}
				for (int j = 0; j < this.tabbedItemsGrids.Length; j++)
				{
					this.tabbedItemsGrids[j].Reposition();
				}
				this.tabbedItemsColumnGrid.Reposition();
				this.itemGroupTabTable.Reposition();
			});
		}
		else
		{
			if (this.merchantInventory.Count <= 0)
			{
				DebugSystem.LogWarning("There are no items available for this merchant!");
				return;
			}
			this.nonTabbedContainer.SetActive(true);
			this.tabbedContainer.SetActive(false);
			foreach (MerchantItem merchantItem2 in this.merchantInventory)
			{
				GameObject itemPrefab2 = this.GetItemPrefab(merchantItem2);
				if (itemPrefab2 != null)
				{
					GameObject gameObject2 = NGUITools.AddChild(this.nonTabbedItemsGrid.gameObject, itemPrefab2);
					gameObject2.GetComponent<MerchantItemController>().Setup(merchantItem2, new System.Action<MerchantItem>(this.OnItemSelected));
					this.merchantItems.Add(gameObject2);
				}
				else
				{
					DebugSystem.LogError("Could not find ItemPrefab mapping for item: " + merchantItem2.StoreItem.Name);
				}
			}
			Coroutines.NextFrame(delegate
			{
				if (this == null)
				{
					return;
				}
				this.nonTabbedItemsGrid.Reposition();
			});
		}
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x0013DC8C File Offset: 0x0013BE8C
	protected void ClearStore()
	{
		if (this.merchantItems != null)
		{
			foreach (GameObject obj in this.merchantItems)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		this.merchantItems = (this.merchantItems ?? new List<GameObject>());
		this.merchantItems.Clear();
		if (this.merchantTabs != null)
		{
			for (int i = 0; i < this.merchantTabs.Count; i++)
			{
				MerchantTabController merchantTabController = this.merchantTabs[i];
				UnityEngine.Object.Destroy(merchantTabController.gameObject);
			}
			this.merchantTabs.Clear();
		}
		else
		{
			this.merchantTabs = new List<MerchantTabController>();
		}
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x0013DD7C File Offset: 0x0013BF7C
	protected void DeselectAll()
	{
		foreach (GameObject gameObject in this.merchantItems)
		{
			gameObject.GetComponent<MerchantItemController>().IsSelected = false;
		}
		this.ShowMerchant();
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x0013DDF0 File Offset: 0x0013BFF0
	protected void Select(MerchantItem item)
	{
		foreach (GameObject gameObject in this.merchantItems)
		{
			MerchantItemController component = gameObject.GetComponent<MerchantItemController>();
			component.IsSelected = (component.Item == item);
		}
		this.ShowDetails(item);
		global::EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.ItemSelected));
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x0013DE80 File Offset: 0x0013C080
	private void ShowDetails(MerchantItem item)
	{
		this.state = UIMerchantController.eModalState.Details;
		this.tutorial.SetPage(2);
		this.merchantItemDetails.GetComponent<MerchantItemDetails>().Setup(item, new System.Action<MerchantItem>(this.BuyItem));
		this.merchantItemDetails.gameObject.SetActive(true);
		this.merchantContainer.SetActive(false);
		this.scene.Hide();
	}

	// Token: 0x0600383E RID: 14398 RVA: 0x0013DEE8 File Offset: 0x0013C0E8
	private void ShowMerchant()
	{
		this.state = UIMerchantController.eModalState.Merchant;
		this.tutorial.SetPage(1);
		this.merchantItemDetails.gameObject.SetActive(false);
		this.merchantContainer.SetActive(true);
		this.scene.Show();
	}

	// Token: 0x0600383F RID: 14399 RVA: 0x0013DF30 File Offset: 0x0013C130
	private void UpdateSceneState(Window window)
	{
		if (this == null || this.scene == null || window.windowObject == this.tutorial.gameObject)
		{
			return;
		}
		if (UIWindowingSystem.Instance.Topmost == this.Window && this.state == UIMerchantController.eModalState.Merchant)
		{
			this.scene.Show();
		}
		else if (UIWindowingSystem.Instance.Topmost != this.Window && !(UIWindowingSystem.Instance.Topmost.windowable is TutorialControlSet) && !(UIWindowingSystem.Instance.Topmost.windowable is TutorialComponent) && !(UIWindowingSystem.Instance.Topmost.windowable is GeneralBarkLogic) && !(UIWindowingSystem.Instance.Topmost.windowable is ToastDialogueController))
		{
			this.scene.Hide();
		}
	}

	// Token: 0x06003840 RID: 14400 RVA: 0x0013E02C File Offset: 0x0013C22C
	private GameObject GetItemPrefab(MerchantItem item)
	{
		if (this.prefabRefs.ContainsKey(item.ItemPrefab))
		{
			return this.prefabRefs[item.ItemPrefab];
		}
		return null;
	}

	// Token: 0x06003841 RID: 14401 RVA: 0x0013E064 File Offset: 0x0013C264
	private void LoadUIPrefabs()
	{
		this.prefabRefs = (this.prefabRefs ?? new Dictionary<string, GameObject>());
		this.UnloadUIPrefabs();
		foreach (MerchantItem merchantItem in this.merchantInventory)
		{
			if (!this.prefabRefs.ContainsKey(merchantItem.ItemPrefab))
			{
				this.prefabRefs[merchantItem.ItemPrefab] = Assets.Load<GameObject>(merchantItem.ItemPrefab);
			}
		}
		this.tabItemPrefab = Assets.Load<GameObject>("UIPrefabs/Merchant/UI_MerchantListTabItem");
	}

	// Token: 0x06003842 RID: 14402 RVA: 0x0013E124 File Offset: 0x0013C324
	private void UnloadUIPrefabs()
	{
		foreach (KeyValuePair<string, GameObject> keyValuePair in this.prefabRefs)
		{
			Assets.Unload(keyValuePair.Value);
		}
		this.prefabRefs.Clear();
		Assets.Unload(this.tabItemPrefab);
	}

	// Token: 0x06003843 RID: 14403 RVA: 0x0013E1A8 File Offset: 0x0013C3A8
	private void LoadMerchantAudioPrefab()
	{
		string merchantAudioPrefabAssetPath = this.GetMerchantAudioPrefabAssetPath(this.character);
		UnityEngine.Object @object = FusionLoader.Load(merchantAudioPrefabAssetPath, eFileExtension.PREFAB);
		if (@object != null)
		{
			this.merchantAudioPrefabInstance = (UnityEngine.Object.Instantiate(@object) as GameObject);
			FabricManager.Instance.LoadAsset(this.merchantAudioPrefabInstance, ConversationModel.GetAudioScenePos('_'));
			this.merchantAudioPrefabIsLoaded = true;
		}
		if (this.merchantAudioPrefabIsLoaded)
		{
			FusionAudio.LogDebugInfo(string.Format("Load merchant audio prefab {0} success", this.GetMerchantAudioPrefabName(this.character)));
		}
		else
		{
			FusionAudio.LogError(string.Format("Error loading merchant audio prefab {0}", this.GetMerchantAudioPrefabName(this.character)));
		}
	}

	// Token: 0x06003844 RID: 14404 RVA: 0x0013E24C File Offset: 0x0013C44C
	private void UnloadMerchantAudioPrefab()
	{
		if (this.merchantAudioPrefabIsLoaded)
		{
			if (this.merchantAudioPrefabInstance != null)
			{
				FabricManager.Instance.UnloadAsset(HierarchyUtils.GetTransformPath(this.merchantAudioPrefabInstance.transform, '_'), true);
				FusionAudio.LogDebugInfo(string.Format("Unloaded merchant audio prefab {0}", this.merchantAudioPrefabInstance.name));
				UnityEngine.Object.Destroy(this.merchantAudioPrefabInstance);
			}
			this.merchantAudioPrefabInstance = null;
			this.merchantAudioPrefabIsLoaded = false;
		}
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x0013E2C8 File Offset: 0x0013C4C8
	private string GetMerchantAudioPrefabName(CharacterModel merchantModel)
	{
		return string.Format("DLG_{0}", merchantModel.name.Replace("/", string.Empty));
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x0013E2EC File Offset: 0x0013C4EC
	private string GetMerchantAudioPrefabAssetPath(CharacterModel merchantModel)
	{
		Language localizationLanguage = Localizer.GetLocalizationLanguage();
		string arg = Localizer.GetLanguageCode(localizationLanguage).Substring(0, 2);
		return string.Format("{0}/{1}/DLG_{2}", "Assets/Bundles/Audio/Dialog", arg, merchantModel.name.Replace("/", string.Empty));
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x0013E334 File Offset: 0x0013C534
	private void PlayMerchantSpeechAudio(UIMerchantController.eMerchantSpeechType type)
	{
		string merchantAudioEventName = UIMerchantController.GetMerchantAudioEventName(this.character, type);
		if (Enum.IsDefined(typeof(FusionAudio.eDialogueEvent), merchantAudioEventName))
		{
			FusionAudio.PostEvent((FusionAudio.eDialogueEvent)((int)Enum.Parse(typeof(FusionAudio.eDialogueEvent), merchantAudioEventName)), true);
		}
		else
		{
			string message = string.Format("Dialogue audio event {0} not found", merchantAudioEventName);
			DebugSystem.LogError(message);
			FusionAudio.LogError(message);
		}
	}

	// Token: 0x06003848 RID: 14408 RVA: 0x0013E39C File Offset: 0x0013C59C
	private string ProcessForTranslation(string id, string name)
	{
		return id + name.Replace("/", "_");
	}

	// Token: 0x04004127 RID: 16679
	private const string ID_NAME = "ID_TRAINER_Name_";

	// Token: 0x04004128 RID: 16680
	private const string ID_TITLE = "ID_TRAINER_Title_";

	// Token: 0x04004129 RID: 16681
	private const string ID_GREETING_SPEECH = "ID_TRAINER_GreetingSpeech_";

	// Token: 0x0400412A RID: 16682
	private const string ID_PURCHASE_SPEECH = "ID_TRAINER_PurchaseSpeech_";

	// Token: 0x0400412B RID: 16683
	private const string AUDIO_PREFAB_BASE_PATH = "Assets/Bundles/Audio/Dialog";

	// Token: 0x0400412C RID: 16684
	public UILabel merchantName;

	// Token: 0x0400412D RID: 16685
	public UILabel merchantTitle;

	// Token: 0x0400412E RID: 16686
	public UILabel merchantSpeech;

	// Token: 0x0400412F RID: 16687
	public UIGrid itemsGrid;

	// Token: 0x04004130 RID: 16688
	public UIGrid abilitiesGrid;

	// Token: 0x04004131 RID: 16689
	public UIGrid nonTabbedItemsGrid;

	// Token: 0x04004132 RID: 16690
	public UIGrid[] tabbedItemsGrids;

	// Token: 0x04004133 RID: 16691
	public UIGrid tabbedItemsColumnGrid;

	// Token: 0x04004134 RID: 16692
	public GameObject nonTabbedContainer;

	// Token: 0x04004135 RID: 16693
	public GameObject tabbedContainer;

	// Token: 0x04004136 RID: 16694
	public MerchantItemBase merchantItemDetails;

	// Token: 0x04004137 RID: 16695
	public GameObject merchantContainer;

	// Token: 0x04004138 RID: 16696
	public UIWidget locatorWidget;

	// Token: 0x04004139 RID: 16697
	public TutorialComponent tutorial;

	// Token: 0x0400413A RID: 16698
	public UIPanel tabClipViewPanel;

	// Token: 0x0400413B RID: 16699
	public UITable itemGroupTabTable;

	// Token: 0x0400413C RID: 16700
	protected List<MerchantItem> merchantInventory;

	// Token: 0x0400413D RID: 16701
	protected CharacterNotificationManager notificationManager;

	// Token: 0x0400413E RID: 16702
	protected UIMerchantController.eModalState state;

	// Token: 0x0400413F RID: 16703
	protected MerchantManager merchantManager;

	// Token: 0x04004140 RID: 16704
	protected CharacterModel character;

	// Token: 0x04004141 RID: 16705
	[Tutorial("Abilities", "SelectAbilityFromGameObject", "EditAbility", true, -1, null)]
	protected List<GameObject> merchantItems;

	// Token: 0x04004142 RID: 16706
	protected List<MerchantTabController> merchantTabs;

	// Token: 0x04004143 RID: 16707
	private SortedDictionary<MerchantTabModel, List<MerchantItem>> merchantItemsByType = new SortedDictionary<MerchantTabModel, List<MerchantItem>>();

	// Token: 0x04004144 RID: 16708
	private UIScene scene;

	// Token: 0x04004145 RID: 16709
	private bool merchantAudioPrefabIsLoaded;

	// Token: 0x04004146 RID: 16710
	private GameObject merchantAudioPrefabInstance;

	// Token: 0x04004147 RID: 16711
	private Dictionary<string, GameObject> prefabRefs;

	// Token: 0x04004148 RID: 16712
	private GameObject tabItemPrefab;

	// Token: 0x04004149 RID: 16713
	private Vector3 tabOriginalPos;

	// Token: 0x0400414A RID: 16714
	private Vector3 tabMoveUnit;

	// Token: 0x02000781 RID: 1921
	public enum eModalState
	{
		// Token: 0x0400414D RID: 16717
		Merchant,
		// Token: 0x0400414E RID: 16718
		Details
	}

	// Token: 0x02000782 RID: 1922
	public enum eMerchantSpeechType
	{
		// Token: 0x04004150 RID: 16720
		Greeting,
		// Token: 0x04004151 RID: 16721
		Purchased
	}
}
