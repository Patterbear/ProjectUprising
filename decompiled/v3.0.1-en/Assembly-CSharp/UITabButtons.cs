using System;
using UnityEngine;

// Token: 0x02000B1F RID: 2847
public class UITabButtons : MonoBehaviour
{
	// Token: 0x140000F8 RID: 248
	// (add) Token: 0x06005705 RID: 22277 RVA: 0x001C05F8 File Offset: 0x001BE7F8
	// (remove) Token: 0x06005706 RID: 22278 RVA: 0x001C0614 File Offset: 0x001BE814
	public event Action<int> onTabSelection;

	// Token: 0x06005707 RID: 22279 RVA: 0x001C0630 File Offset: 0x001BE830
	public void SetSelection()
	{
		this.SetSelectionInternal(Array.IndexOf<UIButton>(this.buttons, UIButton.current));
	}

	// Token: 0x06005708 RID: 22280 RVA: 0x001C0648 File Offset: 0x001BE848
	private void Start()
	{
		this.SetSelectionInternal(this.defaultSelection);
	}

	// Token: 0x06005709 RID: 22281 RVA: 0x001C0658 File Offset: 0x001BE858
	public void SetSelectionInternal(int selection)
	{
		if (selection == this.currentSelection)
		{
			return;
		}
		if (this.currentSelection >= 0)
		{
			this.buttons[this.currentSelection].isEnabled = true;
			this.buttons[this.currentSelection].transform.GetChild(0).GetComponent<UISprite>().color = this.buttons[this.currentSelection].defaultColor;
		}
		this.currentSelection = selection;
		if (this.currentSelection >= 0)
		{
			this.buttons[this.currentSelection].isEnabled = false;
			this.buttons[this.currentSelection].transform.GetChild(0).GetComponent<UISprite>().color = this.buttons[this.currentSelection].disabledColor;
			if (this.onTabSelection != null)
			{
				this.onTabSelection(this.currentSelection);
			}
		}
	}

	// Token: 0x04005BBD RID: 23485
	public UIButton[] buttons;

	// Token: 0x04005BBE RID: 23486
	public int defaultSelection;

	// Token: 0x04005BBF RID: 23487
	private int currentSelection = -1;
}
