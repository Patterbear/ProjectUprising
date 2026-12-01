using System;
using System.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000945 RID: 2373
public class QuickChatBubble : MonoBehaviour
{
	// Token: 0x17000BE4 RID: 3044
	// (get) Token: 0x060047B1 RID: 18353 RVA: 0x00171DF8 File Offset: 0x0016FFF8
	// (set) Token: 0x060047B2 RID: 18354 RVA: 0x00171E00 File Offset: 0x00170000
	public Id PlayerId { get; set; }

	// Token: 0x060047B3 RID: 18355 RVA: 0x00171E0C File Offset: 0x0017000C
	public void Awake()
	{
		this._scrollPanel = this.scrollView.GetComponent<UIPanel>();
		this._bubbleWidth = this._scrollPanel.localCorners[3].x - this._scrollPanel.localCorners[0].x;
	}

	// Token: 0x060047B4 RID: 18356 RVA: 0x00171E60 File Offset: 0x00170060
	public void ShowChat(string chat)
	{
		base.gameObject.SetActive(true);
		this.label.LiteralText = chat;
		this._scrollPanel.depth = this.parentPanel.depth + 1;
		this._scrollPanel.Refresh();
		this._scrollPanel.GetComponent<UIScrollView>().ResetPosition();
		this.ShowPlayerIcon();
		base.StopAllCoroutines();
		base.StartCoroutine(this.WaitToHideCoroutine(3f));
	}

	// Token: 0x060047B5 RID: 18357 RVA: 0x00171ED8 File Offset: 0x001700D8
	public void Hide()
	{
		if (base.gameObject.activeInHierarchy)
		{
			this.HidePlayerIcon();
			this._scrollPanel.depth = 0;
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x060047B6 RID: 18358 RVA: 0x00171F14 File Offset: 0x00170114
	private IEnumerator WaitToHideCoroutine(float seconds)
	{
		float timeWaited = 0f;
		float scrolledAmount = 0f;
		while (timeWaited < seconds)
		{
			if (this.scrollView.shouldMoveHorizontally)
			{
				float delta = -Time.deltaTime * 100f;
				scrolledAmount += Mathf.Abs(delta);
				if (scrolledAmount > this.scrollView.bounds.size.x - this._bubbleWidth + 25f)
				{
					timeWaited += Time.deltaTime;
				}
				else
				{
					this.scrollView.MoveRelative(new Vector3(delta, 0f, 0f));
				}
			}
			else
			{
				timeWaited += Time.deltaTime;
			}
			yield return null;
		}
		this.Hide();
		yield break;
	}

	// Token: 0x060047B7 RID: 18359 RVA: 0x00171F40 File Offset: 0x00170140
	private void ShowPlayerIcon()
	{
		PlayerController playerController = global::PlayerManager.GetPlayerController(this.PlayerId);
		if (playerController != null)
		{
			playerController.ShowChatIcon();
		}
	}

	// Token: 0x060047B8 RID: 18360 RVA: 0x00171F6C File Offset: 0x0017016C
	private void HidePlayerIcon()
	{
		PlayerController playerController = global::PlayerManager.GetPlayerController(this.PlayerId);
		if (playerController != null)
		{
			playerController.HideChatIcon();
		}
	}

	// Token: 0x04004D05 RID: 19717
	private const float kScrollSpeed = 100f;

	// Token: 0x04004D06 RID: 19718
	private const float kShowTime = 3f;

	// Token: 0x04004D07 RID: 19719
	public UILabel label;

	// Token: 0x04004D08 RID: 19720
	public UIScrollView scrollView;

	// Token: 0x04004D09 RID: 19721
	public UIPanel parentPanel;

	// Token: 0x04004D0A RID: 19722
	private UIPanel _scrollPanel;

	// Token: 0x04004D0B RID: 19723
	private float _bubbleWidth;
}
