using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000AAA RID: 2730
public abstract class UISuccessDialogueCountdownWidget : UISuccessDialogueWidget
{
	// Token: 0x17000D6C RID: 3436
	// (get) Token: 0x060053C6 RID: 21446 RVA: 0x001B0554 File Offset: 0x001AE754
	// (set) Token: 0x060053C7 RID: 21447 RVA: 0x001B055C File Offset: 0x001AE75C
	private protected int _currentGainedValue { protected get; private set; }

	// Token: 0x17000D6D RID: 3437
	// (get) Token: 0x060053C8 RID: 21448 RVA: 0x001B0568 File Offset: 0x001AE768
	// (set) Token: 0x060053C9 RID: 21449 RVA: 0x001B0570 File Offset: 0x001AE770
	private protected int _currentTotalValue { protected get; private set; }

	// Token: 0x060053CA RID: 21450
	protected abstract void InitializeValues();

	// Token: 0x060053CB RID: 21451 RVA: 0x001B057C File Offset: 0x001AE77C
	protected override void Awake()
	{
		base.Awake();
		this.Reset();
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x001B058C File Offset: 0x001AE78C
	protected void Reset()
	{
		this.InitializeValues();
		this._currentGainedValue = this._initialGainedValue;
		this._currentTotalValue = this._initialTotalValue;
		this.Update();
	}

	// Token: 0x060053CD RID: 21453 RVA: 0x001B05C0 File Offset: 0x001AE7C0
	protected override void OnBeginTweenFinished()
	{
		if (this._initialGainedValue > 0)
		{
			if (this._animateValuesCoroutine == null)
			{
				FusionAudio.PostEvent(this.soundFX, true);
				this._animateValuesCoroutine = base.StartCoroutine(this.AnimateValues());
			}
		}
		else
		{
			this.PlayEndTween();
		}
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x001B0610 File Offset: 0x001AE810
	private IEnumerator AnimateValues()
	{
		float time = this.maxTime;
		float speed = (float)this._initialGainedValue / time;
		if (speed < this.minSpeed)
		{
			speed = this.minSpeed;
			time = (float)this._initialGainedValue / speed;
		}
		while (!this._interrupt && time > 0f)
		{
			yield return null;
			time -= Time.deltaTime;
			float frameIncrease = speed * Time.deltaTime;
			this._increase += frameIncrease;
			if (this._increase >= 1f)
			{
				int integerIncrease = Mathf.FloorToInt(this._increase);
				this._increase -= (float)integerIncrease;
				this._currentTotalValue += integerIncrease;
				this._currentGainedValue -= integerIncrease;
			}
		}
		this._currentGainedValue = 0;
		this._currentTotalValue = this._initialGainedValue + this._initialTotalValue;
		this.PlayEndTween();
		this.StopSounds();
		yield break;
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x001B062C File Offset: 0x001AE82C
	protected override void Update()
	{
		base.Update();
		this.totalValueLabel.SetLiteralText(Mathf.RoundToInt((float)this._currentTotalValue).ToString());
		this.OnUpdate();
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x001B0664 File Offset: 0x001AE864
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x060053D1 RID: 21457 RVA: 0x001B0668 File Offset: 0x001AE868
	public void StopSounds()
	{
		FusionAudio.PostEvent(this.soundFX, false);
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x001B0678 File Offset: 0x001AE878
	private void OnDestroy()
	{
		this.StopSounds();
	}

	// Token: 0x04005866 RID: 22630
	public UILabel totalValueLabel;

	// Token: 0x04005867 RID: 22631
	public float maxTime;

	// Token: 0x04005868 RID: 22632
	public float minSpeed;

	// Token: 0x04005869 RID: 22633
	protected int _initialGainedValue;

	// Token: 0x0400586A RID: 22634
	protected int _initialTotalValue;

	// Token: 0x0400586B RID: 22635
	protected FusionAudio.eEvent soundFX;

	// Token: 0x0400586C RID: 22636
	private float _increase;

	// Token: 0x0400586D RID: 22637
	private Coroutine _animateValuesCoroutine;
}
