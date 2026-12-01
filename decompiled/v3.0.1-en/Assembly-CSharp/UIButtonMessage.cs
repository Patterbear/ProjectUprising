using System;
using UnityEngine;

// Token: 0x020000F7 RID: 247
[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x060008D8 RID: 2264 RVA: 0x00051328 File Offset: 0x0004F528
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x00051334 File Offset: 0x0004F534
	private void OnEnable()
	{
		if (this.mStarted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x00051354 File Offset: 0x0004F554
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut)))
		{
			this.Send();
		}
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0005138C File Offset: 0x0004F58C
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x000513C4 File Offset: 0x0004F5C4
	private void OnSelect(bool isSelected)
	{
		if (base.enabled && (!isSelected || UICamera.currentScheme == UICamera.ControlScheme.Controller))
		{
			this.OnHover(isSelected);
		}
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x000513EC File Offset: 0x0004F5EC
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0005140C File Offset: 0x0004F60C
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x0005142C File Offset: 0x0004F62C
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				Transform transform = componentsInChildren[i];
				transform.gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
		}
		else
		{
			this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x040006D3 RID: 1747
	public GameObject target;

	// Token: 0x040006D4 RID: 1748
	public string functionName;

	// Token: 0x040006D5 RID: 1749
	public UIButtonMessage.Trigger trigger;

	// Token: 0x040006D6 RID: 1750
	public bool includeChildren;

	// Token: 0x040006D7 RID: 1751
	private bool mStarted;

	// Token: 0x020000F8 RID: 248
	public enum Trigger
	{
		// Token: 0x040006D9 RID: 1753
		OnClick,
		// Token: 0x040006DA RID: 1754
		OnMouseOver,
		// Token: 0x040006DB RID: 1755
		OnMouseOut,
		// Token: 0x040006DC RID: 1756
		OnPress,
		// Token: 0x040006DD RID: 1757
		OnRelease,
		// Token: 0x040006DE RID: 1758
		OnDoubleClick
	}
}
