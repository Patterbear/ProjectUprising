using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000376 RID: 886
public class ChatBubbleContainer
{
	// Token: 0x06001F7F RID: 8063 RVA: 0x000CAA34 File Offset: 0x000C8C34
	public static ChatBubbleContainer Instance()
	{
		if (ChatBubbleContainer._instance == null)
		{
			ChatBubbleContainer._instance = new ChatBubbleContainer();
		}
		return ChatBubbleContainer._instance;
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x000CAA50 File Offset: 0x000C8C50
	public void StartUsingChatBubble(ChatBubbleContainer.ChatBubbleType type, ref GameObject refChatBubble, ref UILabel refChatBubbleLabel, ref UILabel refChatBubbleLabelFlipped, ref UISprite refChatBubbleSprite, ref UISprite refChatBubbleSpriteFlipped)
	{
		this.CullDeletedChatBubblesFromPool();
		int num = -1;
		for (int i = 0; i < this._allChatBubbles.Count; i++)
		{
			if (!this._allChatBubbles[i].isInUseCurrently && type == this._allChatBubbles[i].type)
			{
				num = i;
				break;
			}
		}
		if (num == -1 && this.CreateSingleChatBubble(type))
		{
			num = this._allChatBubbles.Count - 1;
		}
		if (num != -1)
		{
			this._allChatBubbles[num].isInUseCurrently = true;
			refChatBubble = this._allChatBubbles[num].bubble;
			refChatBubbleLabel = this._allChatBubbles[num].bubbleLabel;
			refChatBubbleLabelFlipped = this._allChatBubbles[num].bubbleLabelFlipped;
			refChatBubbleSprite = this._allChatBubbles[num].bubbleSprite;
			refChatBubbleSpriteFlipped = this._allChatBubbles[num].bubbleSpriteFlipped;
		}
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x000CAB54 File Offset: 0x000C8D54
	public void StopUsingChatBubble(GameObject chatBubble)
	{
		int chatBubbleIndex;
		for (chatBubbleIndex = 0; chatBubbleIndex < this._allChatBubbles.Count; chatBubbleIndex++)
		{
			if (this._allChatBubbles[chatBubbleIndex].isInUseCurrently && chatBubble == this._allChatBubbles[chatBubbleIndex].bubble)
			{
				UITweenActivator uitweenActivator = new UITweenActivator(chatBubble, 1, true);
				uitweenActivator.onFinished += delegate()
				{
					this._allChatBubbles[chatBubbleIndex].isInUseCurrently = false;
					NGUITools.SetActive(this._allChatBubbles[chatBubbleIndex].bubble, this._allChatBubbles[chatBubbleIndex].isInUseCurrently);
				};
				uitweenActivator.PlayForward();
				return;
			}
		}
		Debug.LogWarning("ChatBubbleContainer.StopUsingChatBubble() chatBubble could not be found");
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x000CAC08 File Offset: 0x000C8E08
	private int CalculateNumChatBubblesOfType(ChatBubbleContainer.ChatBubbleType type)
	{
		int num = 0;
		for (int i = 0; i < this._allChatBubbles.Count; i++)
		{
			if (type == this._allChatBubbles[i].type)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x000CAC50 File Offset: 0x000C8E50
	private void CullDeletedChatBubblesFromPool()
	{
		int i = 0;
		while (i < this._allChatBubbles.Count)
		{
			if (null == this._allChatBubbles[i].bubble)
			{
				this._allChatBubbles.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x000CACA8 File Offset: 0x000C8EA8
	private bool CreateSingleChatBubble(ChatBubbleContainer.ChatBubbleType type)
	{
		GameObject gameObject = null;
		if (type != ChatBubbleContainer.ChatBubbleType.left)
		{
			if (type != ChatBubbleContainer.ChatBubbleType.right)
			{
				Debug.LogError("ChatBubbleContainer.CreateSingleChatBubble() : Unsupported chat bubble type");
			}
			else
			{
				gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_ChatBubble_Pixie", UIHierarchyHelper.eUIType.Dynamic, null, false);
			}
		}
		else
		{
			gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/General/UI_ChatBubble", UIHierarchyHelper.eUIType.Dynamic, null, false);
		}
		if (null != gameObject)
		{
			this._allChatBubbles.Add(new ChatBubbleContainer.ChatBubble(gameObject, type));
			NGUITools.SetActive(gameObject, false);
			return true;
		}
		return false;
	}

	// Token: 0x04001800 RID: 6144
	private static ChatBubbleContainer _instance;

	// Token: 0x04001801 RID: 6145
	private List<ChatBubbleContainer.ChatBubble> _allChatBubbles = new List<ChatBubbleContainer.ChatBubble>();

	// Token: 0x02000377 RID: 887
	public enum ChatBubbleType
	{
		// Token: 0x04001803 RID: 6147
		left,
		// Token: 0x04001804 RID: 6148
		right
	}

	// Token: 0x02000378 RID: 888
	private class ChatBubble
	{
		// Token: 0x06001F85 RID: 8069 RVA: 0x000CAD44 File Offset: 0x000C8F44
		public ChatBubble(GameObject bubble, ChatBubbleContainer.ChatBubbleType bubbleType)
		{
			this.bubble = bubble;
			this.type = bubbleType;
			Transform transform = this.bubble.transform.Find("ChatBubblePanel");
			if (transform)
			{
				Transform transform2 = transform.Find("Sprite");
				if (transform2)
				{
					this.bubbleSprite = transform2.gameObject.GetComponent<UISprite>();
				}
				Transform transform3 = transform.Find("Sprite_Flipped");
				if (transform3)
				{
					this.bubbleSpriteFlipped = transform3.gameObject.GetComponent<UISprite>();
				}
				Transform transform4 = transform.Find("Label");
				if (transform4)
				{
					this.bubbleLabel = transform4.gameObject.GetComponent<UILabel>();
				}
				Transform transform5 = transform.Find("Label_Flipped");
				if (transform5)
				{
					this.bubbleLabelFlipped = transform5.gameObject.GetComponent<UILabel>();
				}
			}
		}

		// Token: 0x04001805 RID: 6149
		public ChatBubbleContainer.ChatBubbleType type;

		// Token: 0x04001806 RID: 6150
		public GameObject bubble;

		// Token: 0x04001807 RID: 6151
		public UILabel bubbleLabel;

		// Token: 0x04001808 RID: 6152
		public UILabel bubbleLabelFlipped;

		// Token: 0x04001809 RID: 6153
		public UISprite bubbleSprite;

		// Token: 0x0400180A RID: 6154
		public UISprite bubbleSpriteFlipped;

		// Token: 0x0400180B RID: 6155
		public bool isInUseCurrently;
	}
}
