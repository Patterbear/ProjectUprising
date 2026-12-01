using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000A54 RID: 2644
[Tutorial("Relic Cart", "SelectCartButton", "EditCartButton", false, -1, null)]
public class RelicCartUI : MonoBehaviour
{
	// Token: 0x17000D03 RID: 3331
	// (get) Token: 0x06005082 RID: 20610 RVA: 0x0019DA74 File Offset: 0x0019BC74
	public RelicMachineModel MachineModel
	{
		get
		{
			return (this.gachaBoxes == null || this.gachaBoxIndex < 0 || this.gachaBoxIndex >= this.gachaBoxes.Count) ? null : this.gachaBoxes[this.gachaBoxIndex];
		}
	}

	// Token: 0x17000D04 RID: 3332
	// (get) Token: 0x06005083 RID: 20611 RVA: 0x0019DAC8 File Offset: 0x0019BCC8
	public int GachaBoxIndex
	{
		get
		{
			return this.gachaBoxIndex;
		}
	}

	// Token: 0x17000D05 RID: 3333
	// (get) Token: 0x06005084 RID: 20612 RVA: 0x0019DAD0 File Offset: 0x0019BCD0
	// (set) Token: 0x06005085 RID: 20613 RVA: 0x0019DAD8 File Offset: 0x0019BCD8
	public int CartIndex { get; set; }

	// Token: 0x06005086 RID: 20614 RVA: 0x0019DAE4 File Offset: 0x0019BCE4
	public void IncrementMachineModel()
	{
		this.SetMachineModel(this.gachaBoxIndex + 1);
	}

	// Token: 0x06005087 RID: 20615 RVA: 0x0019DAF4 File Offset: 0x0019BCF4
	public void DecrementMachineModel()
	{
		this.SetMachineModel(this.gachaBoxIndex - 1);
	}

	// Token: 0x06005088 RID: 20616 RVA: 0x0019DB04 File Offset: 0x0019BD04
	public void SetBoxToggleArrows(UIButton selectBoxLeft, UIButton selectBoxRight)
	{
		if (selectBoxLeft != null)
		{
			selectBoxLeft.isEnabled = (this.gachaBoxIndex > 0);
		}
		if (selectBoxRight != null)
		{
			selectBoxRight.isEnabled = (this.gachaBoxIndex < this.gachaBoxes.Count - 1);
		}
	}

	// Token: 0x06005089 RID: 20617 RVA: 0x0019DB54 File Offset: 0x0019BD54
	public void SetTierLabel(UILabel tierLabel)
	{
		if (tierLabel != null)
		{
			tierLabel.gameObject.SetActive(this.gachaBoxes != null && this.gachaBoxes.Count > 1);
			tierLabel.text = "ID_UI_ARMORY_Tier_" + (this.gachaBoxIndex + 1).ToString();
		}
	}

	// Token: 0x0600508A RID: 20618 RVA: 0x0019DBB4 File Offset: 0x0019BDB4
	public void SetLock(bool isLocked)
	{
		this._isLocked = isLocked;
		if (!this._isLocked)
		{
			if (this._animator == null)
			{
				this.RevealRelics();
			}
			else
			{
				Vector3 vector = this.cartCamera.WorldToScreenPoint(this.leverCollider.bounds.min);
				this._leverScreenHeight = Mathf.Abs(this.cartCamera.WorldToScreenPoint(this.leverCollider.bounds.max).y - vector.y);
				this._leverPullAmount = 0f;
				this._animator.SetTrigger("LeverPull");
				this._animator.speed = 0f;
				this.PlayParticles();
			}
		}
	}

	// Token: 0x0600508B RID: 20619 RVA: 0x0019DC78 File Offset: 0x0019BE78
	public void SetGachaSet(string groupName, GachaSet gachaSet)
	{
		if (gachaSet == null)
		{
			return;
		}
		this.gachaBoxes = new List<RelicMachineModel>();
		for (int i = 0; i < gachaSet.Boxes.Count; i++)
		{
			this.gachaBoxes.Add(RelicMachineModel.CreateFromGachaSet(groupName, gachaSet, i));
		}
		this.SetMachineModel(0);
		ProfileManager.Instance.onCurrencyChange += this.OnCurrencyChange;
		this.OnCurrencyChange(ProfileManager.eCurrencyType.Social, ProfileManager.Instance.SocialCurrency);
		this.OnCurrencyChange(ProfileManager.eCurrencyType.Hard, ProfileManager.Instance.HardCurrency);
	}

	// Token: 0x0600508C RID: 20620 RVA: 0x0019DD08 File Offset: 0x0019BF08
	private void SetUpLabels()
	{
		RelicMachineModel machineModel = this.MachineModel;
		if (machineModel == null)
		{
			return;
		}
		this.cartName.text = machineModel.displayName;
		if (this.cartPrice != null)
		{
			if (machineModel.hardCurrencyCost != 0)
			{
				this.cartPrice.LiteralText = machineModel.hardCurrencyCost.ToString();
			}
			else if (machineModel.socialCurrencyCost != 0)
			{
				this.cartPrice.LiteralText = machineModel.socialCurrencyCost.ToString();
			}
			else
			{
				this.cartPrice.text = string.Empty;
			}
		}
		if (this.stars != null)
		{
			this.stars.SetStars(this.MachineModel.HighestRarity, this.MachineModel.HighestRarity);
		}
	}

	// Token: 0x0600508D RID: 20621 RVA: 0x0019DDD4 File Offset: 0x0019BFD4
	public void SetGear(List<GearInstance> gear)
	{
		this._gearQueue = new Queue<GearInstance>();
		if (gear.Count > 0)
		{
			for (int i = 0; i < gear.Count; i++)
			{
				if (gear[i] != null)
				{
					this._gearQueue.Enqueue(gear[i]);
				}
				else
				{
					new UIModalModel
					{
						visualStyle = eModalVisualStyle.GeneralConfirmation,
						textTitle = "ID_UI_ERROR",
						textBody = "ID_UI_ERROR_SERVER_DATA"
					}.CreateAndShow();
				}
			}
		}
	}

	// Token: 0x0600508E RID: 20622 RVA: 0x0019DE5C File Offset: 0x0019C05C
	public void SetBonusItems(List<GearInstance> bonus)
	{
		if (bonus != null)
		{
			if (this._bonusItems != null)
			{
				this._bonusItems.AddRange(bonus);
			}
			else
			{
				this._bonusItems = new List<GearInstance>(bonus);
			}
		}
	}

	// Token: 0x0600508F RID: 20623 RVA: 0x0019DE98 File Offset: 0x0019C098
	private void Awake()
	{
		this._animator = base.GetComponentInChildren<Animator>();
	}

	// Token: 0x06005090 RID: 20624 RVA: 0x0019DEA8 File Offset: 0x0019C0A8
	private void Update()
	{
		if (!this._isLocked && !this._revealingRelics)
		{
			if (TouchController.Instance.ActiveTouches.Count > 0)
			{
				TouchWrapper touchWrapper = TouchController.Instance.ActiveTouches[0];
				if (!this._hasTouch && touchWrapper.phase == TouchPhase.Began)
				{
					this._hasTouch = true;
					this._leverPullAmount = 0f;
					this._lastTouchPosition = touchWrapper.position;
				}
				if (this._hasTouch)
				{
					float num = -(touchWrapper.position - this._lastTouchPosition).y / this._leverScreenHeight;
					this._lastTouchPosition = touchWrapper.position;
					if (this._leverPullAmount > 0.33f)
					{
						this._leverPullAmount += num;
						this._leverPullAmount = Mathf.Clamp(this._leverPullAmount, 0.33f, 1f);
					}
					else
					{
						if (num < 0f)
						{
							num = 0f;
						}
						this._leverPullAmount += num + UnityEngine.Time.deltaTime;
					}
					if (this._leverPullAmount >= 1f)
					{
						this._hasTouch = false;
						this.RevealRelics();
					}
					if (touchWrapper.phase == TouchPhase.Ended || touchWrapper.phase == TouchPhase.Canceled)
					{
						this._hasTouch = false;
					}
				}
			}
			else if (this._leverPullAmount > 0f && this._leverPullAmount < 1f)
			{
				this._leverPullAmount -= UnityEngine.Time.deltaTime / 0.5f;
				this._leverPullAmount = Mathf.Clamp(this._leverPullAmount, 0.33f, 1f);
			}
			if (this._leverPullAmount > 0f && this._leverPullAmount < 1f)
			{
				this._animator.Play(this._animator.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, this._leverPullAmount * 0.15f);
			}
		}
	}

	// Token: 0x06005091 RID: 20625 RVA: 0x0019E0A8 File Offset: 0x0019C2A8
	private void CreateRevealScreen()
	{
		if (null == this._revealScreen)
		{
			this._revealScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
			if (this._revealScreen != null)
			{
				this._revealScreen.SetActive(false);
			}
		}
	}

	// Token: 0x06005092 RID: 20626 RVA: 0x0019E104 File Offset: 0x0019C304
	private void CreateMultipullRevealScreen()
	{
		if (null == this._multipullRevealScreen)
		{
			this._multipullRevealScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_RelicPullResults_Success", UIHierarchyHelper.eUIType.None, null, false);
		}
	}

	// Token: 0x06005093 RID: 20627 RVA: 0x0019E144 File Offset: 0x0019C344
	private void CreateBonusItemsScreen()
	{
		if (null == this._bonusItemsScreen)
		{
			this._bonusItemsScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaBonus_Container", UIHierarchyHelper.eUIType.None, null, false);
		}
	}

	// Token: 0x06005094 RID: 20628 RVA: 0x0019E184 File Offset: 0x0019C384
	private void PlayParticles()
	{
		if (this.relicParticles != null)
		{
			this.relicParticles.SetActive(true);
			foreach (ParticleSystem particleSystem in this.relicParticles.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.Play();
			}
		}
	}

	// Token: 0x06005095 RID: 20629 RVA: 0x0019E1D8 File Offset: 0x0019C3D8
	private void RevealRelics()
	{
		if (this.relicParticles != null)
		{
			foreach (ParticleSystem particleSystem in this.relicParticles.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.Stop();
			}
		}
		FusionAudio.eEvent evt;
		if (this.MachineModel.hardCurrencyCost > 0)
		{
			evt = FusionAudio.eEvent.SFX_Interact_Spirit_MachineBig;
		}
		else
		{
			evt = FusionAudio.eEvent.SFX_Interact_Spirit_MachineSmall;
		}
		FusionAudio.PostEvent(evt, true);
		this._revealingRelics = true;
		base.StartCoroutine(this.RevealRelicsCoroutine());
	}

	// Token: 0x06005096 RID: 20630 RVA: 0x0019E260 File Offset: 0x0019C460
	private IEnumerator RevealRelicsCoroutine()
	{
		RelicShopUI relicShopUI = GameObject.Find("MainHudUI").GetComponentInChildren<RelicShopUI>();
		if (this._animator != null)
		{
			this._animator.speed = 1f;
		}
		else if (this._gearQueue.Count > 0)
		{
			relicShopUI.Show(false, 0f);
		}
		GachaLootContainer container = GachaLootContainer.GetLootContainer(this.CartIndex);
		if (container != null)
		{
			yield return Coroutines.Run(container.PullGacha());
		}
		yield return new WaitForSeconds(1f);
		if (this.bouncingRelic != null)
		{
			this.bouncingRelic.SetActive(true);
			Transform relicParent = this.bouncingRelic.transform.Find("relic_Bounce");
			if (relicParent != null)
			{
				foreach (object obj in relicParent)
				{
					Transform t = (Transform)obj;
					t.gameObject.SetActive(false);
				}
				int rarity = 0;
				foreach (GearInstance s in this._gearQueue)
				{
					rarity = Mathf.Max(rarity, s.RarityValue);
				}
				Transform correctRelic = relicParent.Find("relic_0" + rarity);
				if (correctRelic != null)
				{
					correctRelic.gameObject.SetActive(true);
				}
			}
		}
		while (this._animator != null && this._animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.7f)
		{
			yield return null;
		}
		if (this.bouncingRelic != null)
		{
			this.bouncingRelic.SetActive(false);
		}
		if (container != null)
		{
			container.ResetAnimation();
		}
		yield return Coroutines.Run(this.RevealRelicsAnimationFinished());
		yield break;
	}

	// Token: 0x06005097 RID: 20631 RVA: 0x0019E27C File Offset: 0x0019C47C
	public void RevealRelicsNoAnimation(bool multipull)
	{
		if (multipull)
		{
			RelicMultipullRevealUI component = this._multipullRevealScreen.GetComponent<RelicMultipullRevealUI>();
			component.Close();
			this._multipullRevealScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_RelicPullResults_Success", UIHierarchyHelper.eUIType.None, null, false);
		}
		else
		{
			RelicRevealUI oldReveal = this._revealScreen.GetComponent<RelicRevealUI>();
			oldReveal.DestroyRelic();
			this._revealScreen = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
			this._revealScreen.GetComponent<RelicRevealUI>().onOpened = delegate()
			{
				if (oldReveal != null)
				{
					oldReveal.Close();
				}
			};
			if (this._revealScreen != null)
			{
				this._revealScreen.SetActive(false);
			}
		}
		this._revealingRelics = true;
		Coroutines.Run(this.RevealRelicsAnimationFinished());
	}

	// Token: 0x06005098 RID: 20632 RVA: 0x0019E354 File Offset: 0x0019C554
	private IEnumerator RevealRelicsAnimationFinished()
	{
		RelicShopUI relicShopUI = GameObject.Find("MainHudUI").GetComponentInChildren<RelicShopUI>();
		if (this._gearQueue.Count > 0)
		{
			if (this._animator != null)
			{
				relicShopUI.Show(false, 0f);
			}
			bool revealEnded = false;
			if (this._gearQueue.Count > 1)
			{
				this.CreateMultipullRevealScreen();
				RelicMultipullRevealUI multipullReveal = this._multipullRevealScreen.GetComponent<RelicMultipullRevealUI>();
				System.Action multipullFinished = delegate()
				{
					if (this == null)
					{
						return;
					}
					multipullReveal.Close();
					this._gearQueue.Clear();
					relicShopUI.Show(true, 0f);
					revealEnded = true;
				};
				if (this._bonusItems != null)
				{
					multipullReveal.ContinueEvent += delegate()
					{
						this.CreateBonusItemsScreen();
						RelicCartBonusUI bonusReveal = this._bonusItemsScreen.GetComponent<RelicCartBonusUI>();
						bonusReveal.ContinueEvent += delegate()
						{
							if (this.<>f__this == null)
							{
								return;
							}
							bonusReveal.Close();
							this.<>f__this._bonusItems = null;
							this.<multipullFinished>__3();
						};
						bonusReveal.RevealGear(new List<GearInstance>(this._bonusItems));
					};
				}
				else
				{
					multipullReveal.ContinueEvent += multipullFinished;
				}
				Func<bool> onPullAgainPressAction;
				if (this.MachineModel.NumAvailableTries >= this._gearQueue.Count || this.MachineModel.hardCurrencyCost > 0)
				{
					bool isGrabAll = false;
					int count = this._gearQueue.Count;
					if (this._gearQueue.Count == 10 && this.MachineModel.NumAvailableTries < 10 && this.MachineModel.NumAvailableTries > 0 && this.MachineModel.hardCurrencyCost == 0)
					{
						isGrabAll = true;
						count = this.MachineModel.NumAvailableTries;
					}
					onPullAgainPressAction = delegate()
					{
						if (this == null)
						{
							return true;
						}
						if (!relicShopUI.TryPullAgain(count))
						{
							StoreUIController.ShowStore(eShopScreen.Moonstones);
							return false;
						}
						this._revealingRelics = false;
						revealEnded = true;
						return true;
					};
					multipullReveal.SetPullAgain(this.MachineModel.Cost * count, count, this.MachineModel.CurrencyType, isGrabAll);
				}
				else
				{
					onPullAgainPressAction = null;
				}
				RelicMultipullRevealUI relicMultipullRevealUI = multipullReveal;
				relicMultipullRevealUI.PullAgainEvent = (Func<bool>)Delegate.Combine(relicMultipullRevealUI.PullAgainEvent, onPullAgainPressAction);
				multipullReveal.RevealGear(new List<GearInstance>(this._gearQueue));
			}
			else
			{
				this.CreateRevealScreen();
				RelicRevealUI reveal = this._revealScreen.GetComponent<RelicRevealUI>();
				System.Action finishReveal = delegate()
				{
					if (this == null)
					{
						return;
					}
					reveal.Close();
					relicShopUI.Show(true, 0f);
					revealEnded = true;
					if (this._gearQueue.Count > 0)
					{
						this.PlayParticles();
						this._gearQueue.Clear();
					}
				};
				System.Action onContinuePressAction;
				if (this._bonusItems != null)
				{
					onContinuePressAction = delegate()
					{
						this.CreateBonusItemsScreen();
						RelicCartBonusUI bonusReveal = this._bonusItemsScreen.GetComponent<RelicCartBonusUI>();
						bonusReveal.ContinueEvent += delegate()
						{
							if (this.<>f__this == null)
							{
								return;
							}
							bonusReveal.Close();
							this.<>f__this._bonusItems = null;
							this.<finishReveal>__8();
						};
						bonusReveal.RevealGear(new List<GearInstance>(this._bonusItems));
					};
				}
				else
				{
					onContinuePressAction = finishReveal;
				}
				Func<bool> onPullAgainPressAction2;
				if (this.MachineModel.NumAvailableTries > 0 || this.MachineModel.hardCurrencyCost > 0)
				{
					onPullAgainPressAction2 = delegate()
					{
						if (this == null)
						{
							return true;
						}
						if (!relicShopUI.TryPullAgain(1))
						{
							StoreUIController.ShowStore(eShopScreen.Moonstones);
							return false;
						}
						this._revealingRelics = false;
						revealEnded = true;
						return true;
					};
					reveal.SetPullAgain(this.MachineModel.Cost, this.MachineModel.CurrencyType);
				}
				else
				{
					onPullAgainPressAction2 = null;
				}
				System.Action onFinishPressAction = null;
				GearInstance gear = this._gearQueue.Dequeue();
				if (gear is SpiritInstance)
				{
					reveal.RevealSpirit(gear as SpiritInstance, onContinuePressAction, onFinishPressAction, onPullAgainPressAction2, false, null);
				}
				else if (gear is ItemInstance)
				{
					reveal.RevealItem(gear as ItemInstance, onContinuePressAction, onFinishPressAction, onPullAgainPressAction2, false, null);
				}
			}
			while (!revealEnded)
			{
				yield return null;
			}
		}
		if (this._revealingRelics && this._gearQueue.Count == 0)
		{
			if (this.onRevealEnded != null)
			{
				this.onRevealEnded();
			}
			this._revealingRelics = false;
		}
		yield break;
	}

	// Token: 0x06005099 RID: 20633 RVA: 0x0019E370 File Offset: 0x0019C570
	private void OnCurrencyChange(ProfileManager.eCurrencyType type, int newAmount)
	{
		if (type == ProfileManager.eCurrencyType.Social && this.MachineModel.socialCurrencyCost > 0 && this.cartDescription != null)
		{
			this.cartDescription.SetFormattedText("ID_UI_SOCIAL_CURRENCY", new object[]
			{
				newAmount
			});
		}
		else if (type == ProfileManager.eCurrencyType.Hard && this.MachineModel.hardCurrencyCost > 0 && this.cartDescription != null)
		{
			this.cartDescription.SetFormattedText("ID_UI_PLAYS", new object[]
			{
				newAmount / this.MachineModel.hardCurrencyCost
			});
		}
	}

	// Token: 0x0600509A RID: 20634 RVA: 0x0019E420 File Offset: 0x0019C620
	private void OnDestroy()
	{
		ProfileManager.Instance.onCurrencyChange -= this.OnCurrencyChange;
	}

	// Token: 0x0600509B RID: 20635 RVA: 0x0019E438 File Offset: 0x0019C638
	private void SetMachineModel(int index)
	{
		if (this.gachaBoxes == null || this.gachaBoxes.Count == 0)
		{
			this.gachaBoxIndex = -1;
			return;
		}
		this.gachaBoxIndex = Mathf.Clamp(index, 0, this.gachaBoxes.Count - 1);
		this.SetUpLabels();
	}

	// Token: 0x04005517 RID: 21783
	private const float LeverPullAnimationPercent = 0.15f;

	// Token: 0x04005518 RID: 21784
	private const float LeverPullAnticipationAmount = 0.33f;

	// Token: 0x04005519 RID: 21785
	private List<RelicMachineModel> gachaBoxes;

	// Token: 0x0400551A RID: 21786
	private int gachaBoxIndex;

	// Token: 0x0400551B RID: 21787
	public Camera cartCamera;

	// Token: 0x0400551C RID: 21788
	public Collider leverCollider;

	// Token: 0x0400551D RID: 21789
	[Tutorial("Relic Button", null, null, true, -1, null)]
	public GameObject infoPanel;

	// Token: 0x0400551E RID: 21790
	public GameObject infoLabel;

	// Token: 0x0400551F RID: 21791
	public GameObject bouncingRelic;

	// Token: 0x04005520 RID: 21792
	public UILabel cartName;

	// Token: 0x04005521 RID: 21793
	public UILabel cartDescription;

	// Token: 0x04005522 RID: 21794
	public UILabel cartPrice;

	// Token: 0x04005523 RID: 21795
	public UIButton cartButton;

	// Token: 0x04005524 RID: 21796
	public UIRarityStars stars;

	// Token: 0x04005525 RID: 21797
	public TweenTransform tweenTransform;

	// Token: 0x04005526 RID: 21798
	public System.Action onRevealEnded;

	// Token: 0x04005527 RID: 21799
	private bool _isLocked = true;

	// Token: 0x04005528 RID: 21800
	private Queue<GearInstance> _gearQueue;

	// Token: 0x04005529 RID: 21801
	private List<GearInstance> _bonusItems;

	// Token: 0x0400552A RID: 21802
	private bool _hasTouch;

	// Token: 0x0400552B RID: 21803
	private bool _revealingRelics;

	// Token: 0x0400552C RID: 21804
	private TouchWrapper _touch;

	// Token: 0x0400552D RID: 21805
	private float _leverScreenHeight;

	// Token: 0x0400552E RID: 21806
	private float _leverPullAmount;

	// Token: 0x0400552F RID: 21807
	private Animator _animator;

	// Token: 0x04005530 RID: 21808
	private GameObject _revealScreen;

	// Token: 0x04005531 RID: 21809
	private GameObject _multipullRevealScreen;

	// Token: 0x04005532 RID: 21810
	private GameObject _bonusItemsScreen;

	// Token: 0x04005533 RID: 21811
	private Vector2 _lastTouchPosition;

	// Token: 0x04005534 RID: 21812
	public GameObject relicParticles;
}
