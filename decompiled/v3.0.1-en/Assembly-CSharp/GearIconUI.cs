using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000990 RID: 2448
public abstract class GearIconUI : MonoBehaviour
{
	// Token: 0x17000C38 RID: 3128
	// (get) Token: 0x06004A16 RID: 18966 RVA: 0x0017EAC8 File Offset: 0x0017CCC8
	// (set) Token: 0x06004A17 RID: 18967 RVA: 0x0017EAD0 File Offset: 0x0017CCD0
	public bool IsRevealFinished { get; protected set; }

	// Token: 0x17000C39 RID: 3129
	// (get) Token: 0x06004A18 RID: 18968 RVA: 0x0017EADC File Offset: 0x0017CCDC
	// (set) Token: 0x06004A19 RID: 18969 RVA: 0x0017EAE4 File Offset: 0x0017CCE4
	public bool IsRelicRevealIcon { get; protected set; }

	// Token: 0x17000C3A RID: 3130
	// (get) Token: 0x06004A1A RID: 18970 RVA: 0x0017EAF0 File Offset: 0x0017CCF0
	// (set) Token: 0x06004A1B RID: 18971 RVA: 0x0017EAF8 File Offset: 0x0017CCF8
	public eGearDisplayMode DisplayMode { get; set; }

	// Token: 0x17000C3B RID: 3131
	// (get) Token: 0x06004A1C RID: 18972 RVA: 0x0017EB04 File Offset: 0x0017CD04
	public int TweenerGroup
	{
		get
		{
			return (!(this._posTweener != null)) ? 0 : this._posTweener.tweenGroup;
		}
	}

	// Token: 0x06004A1D RID: 18973 RVA: 0x0017EB34 File Offset: 0x0017CD34
	public void InitTweener(float delayTime)
	{
		this._posTweener = base.gameObject.GetComponent<TweenPosition>();
		this._posTweener.from = base.transform.localPosition + new Vector3(300f, 0f, 0f);
		this._posTweener.to = base.transform.localPosition;
		UITweenActivator uitweenActivator = new UITweenActivator(base.gameObject, this._posTweener.tweenGroup, false);
		uitweenActivator.SetGameObjectsInvisible();
		uitweenActivator.SetDelayTime(delayTime);
		this._tweenerDelayTime = delayTime;
	}

	// Token: 0x06004A1E RID: 18974 RVA: 0x0017EBC4 File Offset: 0x0017CDC4
	public IEnumerator PlaySlideSound()
	{
		if (this._tweenerDelayTime > 0f)
		{
			yield return new WaitForSeconds(this._tweenerDelayTime);
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_Gacha_Slide, true);
		yield break;
	}

	// Token: 0x06004A1F RID: 18975 RVA: 0x0017EBE0 File Offset: 0x0017CDE0
	public void Reveal(bool isNew)
	{
		if (isNew)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/GachaMachine/UI_GachaReveal_Container", UIHierarchyHelper.eUIType.None, null, false);
			if (gameObject != null)
			{
				RelicRevealUI revealScript = gameObject.GetComponent<RelicRevealUI>();
				Action onContinuePress = delegate()
				{
					if (this == null)
					{
						return;
					}
					revealScript.Close();
					this.BaseReveal();
				};
				if (this.Gear is ItemInstance)
				{
					revealScript.RevealItem(this.Gear as ItemInstance, onContinuePress, null, null, false, null);
				}
				else
				{
					revealScript.RevealSpirit(this.Gear as SpiritInstance, onContinuePress, null, null, false, null);
				}
			}
		}
		else
		{
			this.BaseReveal();
		}
	}

	// Token: 0x17000C3C RID: 3132
	// (get) Token: 0x06004A20 RID: 18976
	// (set) Token: 0x06004A21 RID: 18977
	public abstract GearInstance Gear { get; protected set; }

	// Token: 0x06004A22 RID: 18978 RVA: 0x0017EC98 File Offset: 0x0017CE98
	public virtual void ForceReveal()
	{
		if (this.relicTexture != null)
		{
			this.relicTexture.gameObject.SetActive(false);
		}
		this.IsRevealFinished = true;
	}

	// Token: 0x06004A23 RID: 18979 RVA: 0x0017ECC4 File Offset: 0x0017CEC4
	protected void BaseReveal()
	{
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_VictoryScreen_Spirit, true);
		EventDelegate.Add(this.tweenScale.onFinished, new EventDelegate.Callback(this.OnTweenForwardFinished), true);
		this.CreateFlipFX();
		this.tweenScale.PlayForward();
	}

	// Token: 0x06004A24 RID: 18980
	protected abstract void CreateFlipFX();

	// Token: 0x06004A25 RID: 18981 RVA: 0x0017ED04 File Offset: 0x0017CF04
	private void OnTweenForwardFinished()
	{
		EventDelegate.Add(this.tweenScale.onFinished, new EventDelegate.Callback(this.OnTweenReverseFinished), true);
		this.ForceReveal();
		this.tweenScale.PlayReverse();
	}

	// Token: 0x06004A26 RID: 18982 RVA: 0x0017ED38 File Offset: 0x0017CF38
	private void OnTweenReverseFinished()
	{
		this.OnRevealEnds();
	}

	// Token: 0x06004A27 RID: 18983 RVA: 0x0017ED40 File Offset: 0x0017CF40
	protected virtual void OnRevealEnds()
	{
		this.IsRevealFinished = true;
	}

	// Token: 0x06004A28 RID: 18984 RVA: 0x0017ED4C File Offset: 0x0017CF4C
	private void Awake()
	{
		this.DisplayMode = eGearDisplayMode.Other;
		this.IsRelicRevealIcon = false;
		this.IsRevealFinished = false;
	}

	// Token: 0x04004F48 RID: 20296
	public UITextureAsync relicTexture;

	// Token: 0x04004F49 RID: 20297
	public TweenScale tweenScale;

	// Token: 0x04004F4A RID: 20298
	public GameObject fxTarget;

	// Token: 0x04004F4B RID: 20299
	protected TweenPosition _posTweener;

	// Token: 0x04004F4C RID: 20300
	private float _tweenerDelayTime;
}
