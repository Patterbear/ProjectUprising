using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200093D RID: 2365
public class ChatChannelIconUI : MonoBehaviour
{
	// Token: 0x06004761 RID: 18273 RVA: 0x0016FFE4 File Offset: 0x0016E1E4
	public void SetActive(bool active)
	{
		this._active = active;
		NGUITools.SetActive(this.selectedArrow.gameObject, active);
		NGUITools.SetActive(this.selectedSprite.gameObject, active);
		if (this.emptyPortrait != null && this._playerId == Id.Null)
		{
			NGUITools.SetActive(this.unselectedSprite.gameObject, false);
		}
		else
		{
			NGUITools.SetActive(this.unselectedSprite.gameObject, !active);
		}
	}

	// Token: 0x06004762 RID: 18274 RVA: 0x0017006C File Offset: 0x0016E26C
	public void SetIcon(Id playerId)
	{
		this._playerId = playerId;
		if (playerId == Id.Null)
		{
			this.heroPortrait.gameObject.SetActive(false);
			this.emptyPortrait.gameObject.SetActive(true);
		}
		else
		{
			this.heroPortrait.gameObject.SetActive(true);
			this.emptyPortrait.gameObject.SetActive(false);
			this.heroPortrait.SetPlayerID(playerId);
		}
		this.SetActive(this._active);
	}

	// Token: 0x06004763 RID: 18275 RVA: 0x001700F4 File Offset: 0x0016E2F4
	public void SetUnreadCount(int count)
	{
		if (count == 0)
		{
			this.unreadCountContainer.SetActive(false);
		}
		else
		{
			this.unreadCountContainer.SetActive(true);
			this.unreadCountLabel.LiteralText = Mathf.Min(99, count).ToString();
		}
	}

	// Token: 0x06004764 RID: 18276 RVA: 0x00170140 File Offset: 0x0016E340
	private void OnSelected()
	{
		if (this.onSelected != null)
		{
			this.onSelected();
		}
	}

	// Token: 0x04004CAE RID: 19630
	public PlayerIconLogic heroPortrait;

	// Token: 0x04004CAF RID: 19631
	public UISprite emptyPortrait;

	// Token: 0x04004CB0 RID: 19632
	public UISprite unselectedSprite;

	// Token: 0x04004CB1 RID: 19633
	public UISprite selectedSprite;

	// Token: 0x04004CB2 RID: 19634
	public UISprite selectedArrow;

	// Token: 0x04004CB3 RID: 19635
	public GameObject unreadCountContainer;

	// Token: 0x04004CB4 RID: 19636
	public UILabel unreadCountLabel;

	// Token: 0x04004CB5 RID: 19637
	public Action onSelected;

	// Token: 0x04004CB6 RID: 19638
	private Id _playerId;

	// Token: 0x04004CB7 RID: 19639
	private bool _active;
}
