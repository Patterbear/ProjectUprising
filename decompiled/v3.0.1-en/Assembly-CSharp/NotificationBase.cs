using System;
using UnityEngine;

// Token: 0x02000A31 RID: 2609
public abstract class NotificationBase : MonoBehaviour
{
	// Token: 0x17000CE8 RID: 3304
	// (get) Token: 0x06004F76 RID: 20342
	protected abstract bool DisplayVFX { get; }

	// Token: 0x06004F77 RID: 20343 RVA: 0x00198920 File Offset: 0x00196B20
	protected void SetNumber(int amount)
	{
		if (amount > GlobalUIData.Instance.maxNotification)
		{
			this.SetLabel(string.Format(GlobalStringData.GetLocalizedString("ID_NOTIFICATION_BIG", true), GlobalUIData.Instance.maxNotification), true);
		}
		else
		{
			this.SetLabel(amount.ToString(), amount > 0);
		}
	}

	// Token: 0x06004F78 RID: 20344 RVA: 0x0019897C File Offset: 0x00196B7C
	protected void SetLabel(string label, bool hasNotification = true)
	{
		if (this._numberFrame == null || this._numberLabel == null)
		{
			DebugSystem.LogError("NOTIFICATION HOOKUPS NOT PRESENT FOR '{0}'", new object[]
			{
				base.gameObject.name
			});
			return;
		}
		if (hasNotification)
		{
			this._numberLabel.LiteralText = label;
			this._numberFrame.enabled = true;
			if (this.DisplayVFX && this._vfx == null)
			{
				this._vfx = GlobalPrefabData.Instance.notificationVFX.LoadAsChild(this._numberFrame.gameObject);
				UIInsert component = this._vfx.GetComponent<UIInsert>();
				if (component != null)
				{
					component.Depth = this._numberFrame.depth - 1;
				}
			}
		}
		else
		{
			this._numberLabel.text = string.Empty;
			this._numberFrame.enabled = false;
			if (this._vfx != null)
			{
				UnityEngine.Object.Destroy(this._vfx);
				this._vfx = null;
			}
		}
	}

	// Token: 0x0400541D RID: 21533
	public UILabel _numberLabel;

	// Token: 0x0400541E RID: 21534
	public UISprite _numberFrame;

	// Token: 0x0400541F RID: 21535
	private GameObject _vfx;
}
