using System;
using UnityEngine;

// Token: 0x02000342 RID: 834
public class ShowChatBubble : MonoBehaviour
{
	// Token: 0x06001CCE RID: 7374 RVA: 0x000C12F0 File Offset: 0x000BF4F0
	public void Show(string chatText, float displayTime = 4f)
	{
		if (null == this._chatBubbleLabel)
		{
			ChatBubbleContainer.Instance().StartUsingChatBubble(this.bubbleTypeRequired, ref this._chatBubble, ref this._chatBubbleLabel, ref this._chatBubbleLabelFlipped, ref this._chatBubbleSprite, ref this._chatBubbleSpriteFlipped);
			if (!this._chatBubble || !this._chatBubbleLabel || !this._chatBubbleSprite || !this._chatBubbleLabelFlipped || !this._chatBubbleSpriteFlipped)
			{
				this.Hide();
			}
		}
		if (null != this._chatBubbleLabel)
		{
			this._chatBubbleLabel.text = chatText;
			this._chatBubbleLabelFlipped.text = chatText;
			if (GameConstants.UseCustomDialogueColors)
			{
				bool flag = false;
				if (this._itemInventory)
				{
					DyeModel armorDye = this._itemInventory.GetArmorDye();
					if (armorDye)
					{
						UIWidget chatBubbleLabelFlipped = this._chatBubbleLabelFlipped;
						Color color = new Color(armorDye.displayColor.r, armorDye.displayColor.g, armorDye.displayColor.b, 1f);
						this._chatBubbleLabel.color = color;
						chatBubbleLabelFlipped.color = color;
						flag = true;
					}
				}
				if (!flag)
				{
					CharacterModel characterModel = GameUtils.GetCharacterModel(base.gameObject);
					if (null != characterModel)
					{
						UIWidget chatBubbleLabelFlipped2 = this._chatBubbleLabelFlipped;
						Color color = characterModel.dialogueTextColor;
						this._chatBubbleLabel.color = color;
						chatBubbleLabelFlipped2.color = color;
					}
				}
			}
			else
			{
				CharacterModel characterModel2 = GameUtils.GetCharacterModel(base.gameObject);
				UIWidget chatBubbleLabelFlipped3 = this._chatBubbleLabelFlipped;
				Color color = characterModel2.nameColor;
				this._chatBubbleLabel.color = color;
				chatBubbleLabelFlipped3.color = color;
			}
			this._displayTimeSeconds = displayTime;
			this._displayStartTime = Time.time;
			this.CalculateOffsetToTopOfCharactersHead();
		}
	}

	// Token: 0x06001CCF RID: 7375 RVA: 0x000C14C4 File Offset: 0x000BF6C4
	public void Hide()
	{
		if (null != this._chatBubble)
		{
			ChatBubbleContainer.Instance().StopUsingChatBubble(this._chatBubble);
			this._chatBubble = null;
		}
		this._chatBubbleLabelFlipped = (this._chatBubbleLabel = null);
		this._chatBubbleSpriteFlipped = (this._chatBubbleSprite = null);
	}

	// Token: 0x06001CD0 RID: 7376 RVA: 0x000C151C File Offset: 0x000BF71C
	private void Start()
	{
		this._gameCam = Camera.main;
		this._UICam = UICamera.mainCamera;
		this.CalculateOffsetToTopOfCharactersHead();
		if (PlayerManager.IsPlayer(base.gameObject))
		{
			this._itemInventory = base.GetComponent<ItemInventoryComponent>();
		}
	}

	// Token: 0x06001CD1 RID: 7377 RVA: 0x000C1564 File Offset: 0x000BF764
	private void OnDisable()
	{
		if (null != this._chatBubbleLabel)
		{
			this.Hide();
		}
	}

	// Token: 0x06001CD2 RID: 7378 RVA: 0x000C1580 File Offset: 0x000BF780
	private void LateUpdate()
	{
		if (null == this._chatBubbleLabel)
		{
			return;
		}
		if (Time.time - this._displayStartTime > this._displayTimeSeconds)
		{
			this.Hide();
			return;
		}
		if (this._UICam == null)
		{
			this._UICam = UICamera.mainCamera;
		}
		if (this._gameCam == null)
		{
			this._gameCam = Camera.main;
		}
		if (null == this._UICam || null == this._gameCam)
		{
			return;
		}
		float num = 0f;
		ChatBubbleContainer.ChatBubbleType chatBubbleType = this.bubbleTypeRequired;
		if (chatBubbleType != ChatBubbleContainer.ChatBubbleType.left)
		{
			if (chatBubbleType == ChatBubbleContainer.ChatBubbleType.right)
			{
				num = 0.5f;
			}
		}
		else
		{
			num = -0.5f;
		}
		Vector3 position = this._gameCam.WorldToScreenPoint(base.transform.position + Vector3.up * this._offsetToTopOfCharactersHead);
		bool flag = false;
		UISprite uisprite;
		if (position.y > (float)this._gameCam.pixelHeight - 50f)
		{
			this._chatBubbleSprite.gameObject.SetActive(false);
			this._chatBubbleSpriteFlipped.gameObject.SetActive(true);
			uisprite = this._chatBubbleSpriteFlipped;
			this._chatBubbleLabel.gameObject.SetActive(false);
			this._chatBubbleLabelFlipped.gameObject.SetActive(true);
			position.y = (float)this._gameCam.pixelHeight;
			flag = true;
		}
		else
		{
			uisprite = this._chatBubbleSprite;
			this._chatBubbleSprite.gameObject.SetActive(true);
			this._chatBubbleSpriteFlipped.gameObject.SetActive(false);
			this._chatBubbleLabel.gameObject.SetActive(true);
			this._chatBubbleLabelFlipped.gameObject.SetActive(false);
		}
		position.x = Mathf.Clamp(position.x, 0f, (float)this._gameCam.pixelWidth);
		position.y = Mathf.Clamp(position.y, 0f, (float)this._gameCam.pixelHeight);
		Vector3 position2 = this._UICam.ScreenToWorldPoint(position);
		position2.z = 0f;
		if (this._chatBubble)
		{
			this._chatBubble.transform.position = position2;
			if (flag)
			{
				this._chatBubble.transform.localPosition += new Vector3(this._chatBubbleLabelFlipped.localSize.x * num, (float)uisprite.topAnchor.absolute, 0f);
			}
			else
			{
				this._chatBubble.transform.localPosition += new Vector3(this._chatBubbleLabel.localSize.x * num, (float)(-(float)uisprite.bottomAnchor.absolute), 0f);
			}
			if (!this._chatBubble.activeSelf)
			{
				NGUITools.SetActive(this._chatBubble, true);
				UITweenActivator uitweenActivator = new UITweenActivator(this._chatBubble, 0, true);
				uitweenActivator.PlayForward();
			}
		}
	}

	// Token: 0x06001CD3 RID: 7379 RVA: 0x000C18A4 File Offset: 0x000BFAA4
	private void CalculateOffsetToTopOfCharactersHead()
	{
		Transform transform = base.gameObject.transform;
		Transform transform2 = transform.Find("HUDAnchor");
		if (null != transform2)
		{
			this._offsetToTopOfCharactersHead = transform2.position.y - transform.position.y;
		}
		else
		{
			Bounds bounds = default(Bounds);
			GameUtils.CalculateRenderBounds(base.gameObject, ref bounds);
			this._offsetToTopOfCharactersHead = bounds.extents.y;
		}
	}

	// Token: 0x04001691 RID: 5777
	public const float kDisplayTimeSeconds = 4f;

	// Token: 0x04001692 RID: 5778
	private const float kTopOffscreenThreshold = 50f;

	// Token: 0x04001693 RID: 5779
	public ChatBubbleContainer.ChatBubbleType bubbleTypeRequired;

	// Token: 0x04001694 RID: 5780
	private GameObject _chatBubble;

	// Token: 0x04001695 RID: 5781
	private UILabel _chatBubbleLabel;

	// Token: 0x04001696 RID: 5782
	private UILabel _chatBubbleLabelFlipped;

	// Token: 0x04001697 RID: 5783
	private UISprite _chatBubbleSprite;

	// Token: 0x04001698 RID: 5784
	private UISprite _chatBubbleSpriteFlipped;

	// Token: 0x04001699 RID: 5785
	private Camera _gameCam;

	// Token: 0x0400169A RID: 5786
	private Camera _UICam;

	// Token: 0x0400169B RID: 5787
	private float _displayStartTime = -1f;

	// Token: 0x0400169C RID: 5788
	private float _offsetToTopOfCharactersHead;

	// Token: 0x0400169D RID: 5789
	private float _displayTimeSeconds = 4f;

	// Token: 0x0400169E RID: 5790
	private ItemInventoryComponent _itemInventory;
}
