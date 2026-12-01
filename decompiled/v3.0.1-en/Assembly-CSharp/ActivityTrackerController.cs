using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000923 RID: 2339
public class ActivityTrackerController : MonoBehaviour
{
	// Token: 0x140000BB RID: 187
	// (add) Token: 0x0600468A RID: 18058 RVA: 0x0016B5E0 File Offset: 0x001697E0
	// (remove) Token: 0x0600468B RID: 18059 RVA: 0x0016B5FC File Offset: 0x001697FC
	public event Action<bool> SetUIVisibilityEvent;

	// Token: 0x0600468C RID: 18060 RVA: 0x0016B618 File Offset: 0x00169818
	private void Start()
	{
		this._treasureSpotData = CharacterManager.Instance.CurrentCharacter.SparxCharacterData.GetTreasureSpotData(TreasureSpotData.eSpotType.Digging);
	}

	// Token: 0x0600468D RID: 18061 RVA: 0x0016B640 File Offset: 0x00169840
	public void Update()
	{
		if (Time.time >= this._nextUpdate && this._treasureSpotData != null)
		{
			this._nextUpdate = Time.time + 1f;
			this.UpdateDisplay();
		}
	}

	// Token: 0x0600468E RID: 18062 RVA: 0x0016B680 File Offset: 0x00169880
	public void OnHideButtonPress()
	{
		if (this.SetUIVisibilityEvent != null)
		{
			this.SetUIVisibilityEvent(false);
		}
	}

	// Token: 0x0600468F RID: 18063 RVA: 0x0016B69C File Offset: 0x0016989C
	public void OnHideButtonRelease()
	{
		if (this.SetUIVisibilityEvent != null)
		{
			this.SetUIVisibilityEvent(true);
		}
	}

	// Token: 0x06004690 RID: 18064 RVA: 0x0016B6B8 File Offset: 0x001698B8
	private void UpdateDisplay()
	{
		int timeToNextReplenish = this._treasureSpotData.GetTimeToNextReplenish();
		this.timerLabel.SetLiteralText(string.Format("{0}:{1:00}", timeToNextReplenish / 60, timeToNextReplenish % 60));
		UILabel uilabel = this.countLabel;
		int num = this._treasureSpotData.Current;
		uilabel.LiteralText = num.ToString();
	}

	// Token: 0x04004BF7 RID: 19447
	private const float UpdateInterval = 1f;

	// Token: 0x04004BF8 RID: 19448
	public UILabel timerLabel;

	// Token: 0x04004BF9 RID: 19449
	public UILabel countLabel;

	// Token: 0x04004BFA RID: 19450
	public UISprite hideButton;

	// Token: 0x04004BFB RID: 19451
	private TreasureSpotData _treasureSpotData;

	// Token: 0x04004BFC RID: 19452
	private float _nextUpdate;
}
