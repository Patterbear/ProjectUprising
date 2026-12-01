using System;
using UnityEngine;

// Token: 0x0200079B RID: 1947
public class ContentDescriptorUIComponent : MonoBehaviour
{
	// Token: 0x060038BE RID: 14526 RVA: 0x00140544 File Offset: 0x0013E744
	public void SetContentDescriptor(SectorMapContentDescriptor content)
	{
		if (this == null || this.notificationBubble == null || this.notificationIcon == null || this.notificationCount == null)
		{
			return;
		}
		SectorMapIcon mostImportantIcon = content.GetMostImportantIcon();
		if (mostImportantIcon.IsValid)
		{
			this.notificationBubble.enabled = true;
			this.notificationIcon.enabled = true;
			this.notificationCount.enabled = false;
			this.notificationIcon.spriteName = mostImportantIcon.icon;
			this.notificationBubble.color = mostImportantIcon.color;
		}
		else
		{
			this.notificationIcon.enabled = false;
			this.notificationCount.enabled = false;
			this.notificationBubble.enabled = false;
		}
	}

	// Token: 0x040041CB RID: 16843
	public UISprite notificationBubble;

	// Token: 0x040041CC RID: 16844
	public UISprite notificationIcon;

	// Token: 0x040041CD RID: 16845
	public UILabel notificationCount;
}
