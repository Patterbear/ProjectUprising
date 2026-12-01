using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A53 RID: 2643
public class RelicCartDetailsUI : MonoBehaviour
{
	// Token: 0x17000D01 RID: 3329
	// (get) Token: 0x06005065 RID: 20581 RVA: 0x0019CF14 File Offset: 0x0019B114
	// (set) Token: 0x06005066 RID: 20582 RVA: 0x0019CF1C File Offset: 0x0019B11C
	public bool IsShowing { get; private set; }

	// Token: 0x17000D02 RID: 3330
	// (get) Token: 0x06005067 RID: 20583 RVA: 0x0019CF28 File Offset: 0x0019B128
	public RelicMachineModel MachineModel
	{
		get
		{
			return (!(this.relicShopUI != null) || !(this.relicShopUI.SelectedCart != null)) ? null : this.relicShopUI.SelectedCart.MachineModel;
		}
	}

	// Token: 0x06005068 RID: 20584 RVA: 0x0019CF74 File Offset: 0x0019B174
	private void SetBuyButtonShine(bool on)
	{
		if (this.buyButtonShine != null)
		{
			this.buyButtonShine.SetActive(on);
		}
		if (this.buyButtonShine5X != null)
		{
			this.buyButtonShine5X.SetActive(on);
		}
		if (this.buyButtonShine10X != null)
		{
			this.buyButtonShine10X.SetActive(on);
		}
	}

	// Token: 0x06005069 RID: 20585 RVA: 0x0019CFD8 File Offset: 0x0019B1D8
	private void Awake()
	{
		ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
		ProfileManager.Instance.onCurrencyChange += this.OnCurrencyChange;
	}

	// Token: 0x0600506A RID: 20586 RVA: 0x0019D014 File Offset: 0x0019B214
	private void OnDestroy()
	{
		ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
		if (this._scene != null)
		{
			this._scene.Destroy();
		}
	}

	// Token: 0x0600506B RID: 20587 RVA: 0x0019D054 File Offset: 0x0019B254
	private void OnCurrencyChange(ProfileManager.eCurrencyType type, int newValue)
	{
		this.UpdateAvailablePulls();
	}

	// Token: 0x0600506C RID: 20588 RVA: 0x0019D05C File Offset: 0x0019B25C
	private void OnTweenFinished()
	{
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
		this._tweenFinished = true;
		if (this.IsShowing)
		{
			this.StartLooping3DModel();
		}
	}

	// Token: 0x0600506D RID: 20589 RVA: 0x0019D098 File Offset: 0x0019B298
	private void StartLooping3DModel()
	{
		if (this._loopingCoroutine == null && base.gameObject.activeInHierarchy)
		{
			this._loopingCoroutine = this.Looping3DModel();
			base.StartCoroutine(this._loopingCoroutine);
		}
	}

	// Token: 0x0600506E RID: 20590 RVA: 0x0019D0DC File Offset: 0x0019B2DC
	private void StopLooping3DModel()
	{
		if (this._loopingCoroutine != null)
		{
			base.StopCoroutine(this._loopingCoroutine);
			this._loopingCoroutine = null;
		}
	}

	// Token: 0x0600506F RID: 20591 RVA: 0x0019D0FC File Offset: 0x0019B2FC
	private IEnumerator Looping3DModel()
	{
		this.Display3DModel(this._modelIndex);
		yield return new WaitForSeconds(this.displayTime);
		while (true && this._gear != null)
		{
			this._modelIndex = (this._modelIndex + 1) % this._gear.Count;
			this.Display3DModel(this._modelIndex);
			yield return new WaitForSeconds(this.displayTime);
		}
		yield break;
	}

	// Token: 0x06005070 RID: 20592 RVA: 0x0019D118 File Offset: 0x0019B318
	private void Display3DModel(int index)
	{
		if (!this._tweenFinished || this._gear == null || this._gear[this._modelIndex].GetGearInstance() == null)
		{
			return;
		}
		if (this._scene == null)
		{
			this._scene = UIScene.LoadScene(false);
		}
		else
		{
			this._scene.gameObject.SetActive(true);
			this._scene.Show();
		}
		this.locatorWidget.bottomAnchor.absolute = ((!this.tierLabel.gameObject.activeInHierarchy) ? 10 : 125);
		this._scene.PlaceBehindNewUI();
		this._scene.portraitController.Gear = null;
		this._scene.SetLocator(this.locatorWidget);
		this._scene.SetAdditionalRTCameras(new Camera[]
		{
			GameVars.MainCamera
		});
		this._scene.InitializeFeaturedItem(this._gear[index].GetGearInstance());
		this.rotater.enabled = true;
		this.rotater.scene = this._scene;
		NGUITools.SetActive(this.rotater.gameObject, true);
		int num = 1;
		int num2 = 1;
		GearModel gearModel = this._gear[this._modelIndex].GetGearInstance().GearModel;
		if (gearModel is SpiritModel)
		{
			num = (gearModel as SpiritModel).rarity;
			num2 = (gearModel as SpiritModel).MaxEvoRarity;
		}
		else if (gearModel is ItemModel)
		{
			num = (gearModel as ItemModel).DisplayRarity;
			num2 = (gearModel as ItemModel).MaxEvoRarity + 1;
		}
		this.itemNameLabel.text = gearModel.DisplayName;
		this.itemNameLabel.transform.parent.GetComponent<UIFusionWidgetContainer>().Center();
		this.stars[0].transform.parent.GetComponent<UIRarityStars>().SetStars(num - 1, num2 - 1);
		UIFusionWidgetContainer component = this.stars[0].transform.parent.GetComponent<UIFusionWidgetContainer>();
		if (component)
		{
			component.Center();
		}
	}

	// Token: 0x06005071 RID: 20593 RVA: 0x0019D34C File Offset: 0x0019B54C
	public void ShowDetailsForMachine(bool delayed = true)
	{
		this._tweenFinished = false;
		base.gameObject.SetActive(true);
		this.RefreshMachineModel();
		base.StartCoroutine(this.Show((!delayed) ? 0f : 1.25f));
	}

	// Token: 0x06005072 RID: 20594 RVA: 0x0019D394 File Offset: 0x0019B594
	private void SetupLabels(RelicMachineModel model)
	{
		this.machineNameLabel.text = model.displayName;
		this.machineDescriptionLabel.text = (model.description ?? string.Empty);
		this.bannerTextLabel.text = (model.bannerText ?? string.Empty);
		for (int i = 0; i < this.costLabels.Length; i++)
		{
			if (model.hardCurrencyCost != 0)
			{
				this.costLabels[i].LiteralText = ((i != 0) ? (model.hardCurrencyCost * i * 5).ToString() : model.hardCurrencyCost.ToString());
				this.currencyIcons[i].spriteName = "SWK_Icon_Currency_MoonStone";
			}
			else if (model.socialCurrencyCost != 0)
			{
				this.costLabels[i].LiteralText = ((i != 0) ? (model.socialCurrencyCost * i * 5).ToString() : model.socialCurrencyCost.ToString());
				this.currencyIcons[i].spriteName = "Icon_RequisitionTicket";
			}
			else
			{
				this.costLabels[i].text = string.Empty;
			}
		}
		if (this.relicShopUI != null)
		{
			this.relicShopUI.SelectedCart.SetBoxToggleArrows(this.selectBoxLeft, this.selectBoxRight);
			this.relicShopUI.SelectedCart.SetTierLabel(this.tierLabel);
		}
		if (this.bannerTextLabel != null)
		{
			this.bannerTextLabel.gameObject.SetActive(model.hardCurrencyCost > 0);
		}
	}

	// Token: 0x06005073 RID: 20595 RVA: 0x0019D534 File Offset: 0x0019B734
	private void UpdateAvailablePulls()
	{
		if (this.MachineModel != null)
		{
			bool flag = CharacterManager.Instance.CurrentCharacter != null && !CharacterManager.Instance.CurrentCharacter.GeneralRecord.hasRedeemedFTESpirit;
			int num = (!flag) ? this.MachineModel.NumAvailableTries : 1;
			this.buyButton.GetComponent<UIButton>().isEnabled = (num > 0 || this.MachineModel.hardCurrencyCost > 0);
			this.buyButton5x.GetComponent<UIButton>().isEnabled = (num >= 5 || this.MachineModel.hardCurrencyCost > 0);
			this.buyButton10x.GetComponent<UIButton>().isEnabled = (num > 0 || this.MachineModel.hardCurrencyCost > 0);
			this.buyButton10xLabel.text = ((this.MachineModel.hardCurrencyCost <= 0 && num <= 10) ? "ID_UIPREFAB_ALL" : "ID_UIPREFAB_10X");
			int num2 = 0;
			if (this.MachineModel.hardCurrencyCost != 0)
			{
				num2 = this.MachineModel.hardCurrencyCost;
			}
			else if (this.MachineModel.socialCurrencyCost != 0)
			{
				num2 = this.MachineModel.socialCurrencyCost;
			}
			if (this.MachineModel.hardCurrencyCost > 0 || num >= 10)
			{
				this.costLabels[2].LiteralText = (num2 * 10).ToString();
			}
			else
			{
				this.costLabels[2].LiteralText = (num2 * num).ToString();
			}
			if (flag)
			{
				this.pullsRemainingLabel.text = "ID_UIPREFAB_FREE_GRAB_AVAILABLE";
			}
			else if (num == 0)
			{
				if (this.MachineModel.hardCurrencyCost == 0)
				{
					this.pullsRemainingLabel.text = "ID_UIPREFAB_NO_PULLS_AVAILABLE";
				}
				else
				{
					this.pullsRemainingLabel.LiteralText = string.Empty;
				}
			}
			else if (num == 1)
			{
				this.pullsRemainingLabel.text = "ID_UI_NUM_PULLS_AVAILABLE_1";
			}
			else
			{
				this.pullsRemainingLabel.SetFormattedText("ID_UI_NUM_PULLS_AVAILABLE_PLURAL", new object[]
				{
					this.MachineModel.NumAvailableTries
				});
			}
		}
	}

	// Token: 0x06005074 RID: 20596 RVA: 0x0019D768 File Offset: 0x0019B968
	public void Hide(Action onFinished = null)
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 0, true);
		uitweenActivator.onFinished += delegate()
		{
			this.gameObject.SetActive(false);
			this.backButton.SetActive(false);
			this.SetBuyButtonShine(false);
			if (onFinished != null)
			{
				onFinished();
			}
		};
		uitweenActivator.PlayReverse();
		uitweenActivator = new UITweenActivator(this.backButton, 0, true);
		uitweenActivator.PlayReverse();
		this._gear = null;
		this.HideScene();
	}

	// Token: 0x06005075 RID: 20597 RVA: 0x0019D7D0 File Offset: 0x0019B9D0
	public void HideScene()
	{
		if (this._scene != null)
		{
			this._scene.Hide();
		}
		this._modelIndex = 0;
		this.StopLooping3DModel();
		this.IsShowing = false;
	}

	// Token: 0x06005076 RID: 20598 RVA: 0x0019D810 File Offset: 0x0019BA10
	public void ShowScene()
	{
		if (this._tweenFinished)
		{
			this.StartLooping3DModel();
		}
		this.IsShowing = true;
	}

	// Token: 0x06005077 RID: 20599 RVA: 0x0019D82C File Offset: 0x0019BA2C
	private void CreateBuyButtonShine()
	{
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, 0, true);
		uitweenActivator.onFinished += delegate()
		{
			this.SetBuyButtonShine(true);
		};
		uitweenActivator.PlayForward();
	}

	// Token: 0x06005078 RID: 20600 RVA: 0x0019D860 File Offset: 0x0019BA60
	private IEnumerator Show(float delay)
	{
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
		this.IsShowing = true;
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		this.backButton.SetActive(true);
		this.CreateBuyButtonShine();
		UITweenActivator showTweener = new UITweenActivator(this.backButton, 0, true);
		showTweener.onFinished += this.OnTweenFinished;
		showTweener.PlayForward();
		yield break;
	}

	// Token: 0x06005079 RID: 20601 RVA: 0x0019D88C File Offset: 0x0019BA8C
	public void OnLeftButtonPressed()
	{
		if (this.relicShopUI == null || this.relicShopUI.SelectedCart == null)
		{
			return;
		}
		this._modelIndex = ((this._modelIndex <= 0) ? (this._gear.Count - 1) : (this._modelIndex - 1));
		this.Display3DModel(this._modelIndex);
	}

	// Token: 0x0600507A RID: 20602 RVA: 0x0019D8FC File Offset: 0x0019BAFC
	public void OnRightButtonPressed()
	{
		if (this.relicShopUI == null || this.relicShopUI.SelectedCart == null)
		{
			return;
		}
		this._modelIndex = (this._modelIndex + 1) % this._gear.Count;
		this.Display3DModel(this._modelIndex);
	}

	// Token: 0x0600507B RID: 20603 RVA: 0x0019D958 File Offset: 0x0019BB58
	public void OpenHardCurrencyStore()
	{
		StoreUIController.ShowStore(eShopScreen.Moonstones);
	}

	// Token: 0x0600507C RID: 20604 RVA: 0x0019D964 File Offset: 0x0019BB64
	public void IncrementMachineModel()
	{
		if (this.relicShopUI == null || this.relicShopUI.SelectedCart == null)
		{
			return;
		}
		this.relicShopUI.SelectedCart.IncrementMachineModel();
		this.RefreshMachineModel();
	}

	// Token: 0x0600507D RID: 20605 RVA: 0x0019D9B0 File Offset: 0x0019BBB0
	public void DecrementMachineModel()
	{
		if (this.relicShopUI == null || this.relicShopUI.SelectedCart == null)
		{
			return;
		}
		this.relicShopUI.SelectedCart.DecrementMachineModel();
		this.RefreshMachineModel();
	}

	// Token: 0x0600507E RID: 20606 RVA: 0x0019D9FC File Offset: 0x0019BBFC
	private void RefreshMachineModel()
	{
		RelicMachineModel machineModel = this.MachineModel;
		if (machineModel != null)
		{
			this._gear = machineModel.GetGear();
			this.SetupLabels(machineModel);
			this.UpdateAvailablePulls();
			this._modelIndex = 0;
			this.StopLooping3DModel();
			if (this._tweenFinished)
			{
				this.StartLooping3DModel();
			}
		}
	}

	// Token: 0x0600507F RID: 20607 RVA: 0x0019DA50 File Offset: 0x0019BC50
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
	}

	// Token: 0x040054FA RID: 21754
	public RelicShopUI relicShopUI;

	// Token: 0x040054FB RID: 21755
	public UILabel machineNameLabel;

	// Token: 0x040054FC RID: 21756
	public UILabel machineDescriptionLabel;

	// Token: 0x040054FD RID: 21757
	public UILabel tierLabel;

	// Token: 0x040054FE RID: 21758
	public GameObject backButton;

	// Token: 0x040054FF RID: 21759
	public UILabel bannerTextLabel;

	// Token: 0x04005500 RID: 21760
	public UIButton selectBoxLeft;

	// Token: 0x04005501 RID: 21761
	public UIButton selectBoxRight;

	// Token: 0x04005502 RID: 21762
	[Header("Item:")]
	public UILabel itemNameLabel;

	// Token: 0x04005503 RID: 21763
	public List<GameObject> stars;

	// Token: 0x04005504 RID: 21764
	public RotateCharacter rotater;

	// Token: 0x04005505 RID: 21765
	public UIWidget locatorWidget;

	// Token: 0x04005506 RID: 21766
	public float displayTime = 5f;

	// Token: 0x04005507 RID: 21767
	[Header("Cost:")]
	public UILabel pullsRemainingLabel;

	// Token: 0x04005508 RID: 21768
	public UILabel[] costLabels;

	// Token: 0x04005509 RID: 21769
	public UISprite[] currencyIcons;

	// Token: 0x0400550A RID: 21770
	[Header("Buy Buttons")]
	public GameObject buyButtonShine;

	// Token: 0x0400550B RID: 21771
	[Tutorial("Play Button", null, null, true, -1, null)]
	public GameObject buyButton;

	// Token: 0x0400550C RID: 21772
	public GameObject buyButtonShine5X;

	// Token: 0x0400550D RID: 21773
	public GameObject buyButton5x;

	// Token: 0x0400550E RID: 21774
	public GameObject buyButtonShine10X;

	// Token: 0x0400550F RID: 21775
	public GameObject buyButton10x;

	// Token: 0x04005510 RID: 21776
	public UILabel buyButton10xLabel;

	// Token: 0x04005511 RID: 21777
	private List<RelicMachineModel.RelicReward> _gear;

	// Token: 0x04005512 RID: 21778
	private bool _tweenFinished;

	// Token: 0x04005513 RID: 21779
	private int _modelIndex;

	// Token: 0x04005514 RID: 21780
	private UIScene _scene;

	// Token: 0x04005515 RID: 21781
	private IEnumerator _loopingCoroutine;
}
