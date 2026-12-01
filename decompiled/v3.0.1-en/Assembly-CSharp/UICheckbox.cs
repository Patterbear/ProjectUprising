using System;
using UnityEngine;

// Token: 0x02000B11 RID: 2833
public class UICheckbox : MonoBehaviour
{
	// Token: 0x060056CA RID: 22218 RVA: 0x001BF51C File Offset: 0x001BD71C
	private void Awake()
	{
		this.Check(this.@checked);
	}

	// Token: 0x060056CB RID: 22219 RVA: 0x001BF52C File Offset: 0x001BD72C
	public void Check(bool isChecked)
	{
		this.@checked = isChecked;
		this.box.spriteName = ((!isChecked) ? "SWK_BG_SmallCheckBox" : "SWK_BG_SmallCheckBoxSelected");
		NGUITools.SetActive(this.checkmark.gameObject, isChecked);
	}

	// Token: 0x04005B86 RID: 23430
	public UISprite box;

	// Token: 0x04005B87 RID: 23431
	public UISprite checkmark;

	// Token: 0x04005B88 RID: 23432
	public bool @checked;
}
