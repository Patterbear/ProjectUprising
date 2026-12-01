using System;
using UnityEngine;

// Token: 0x02000796 RID: 1942
public class CartelInfluenceBuffUIComponent : MonoBehaviour
{
	// Token: 0x060038B0 RID: 14512 RVA: 0x001401C4 File Offset: 0x0013E3C4
	public void SetBuff(string name, float amount)
	{
		this.nameLabel.text = name;
		this.amountLabel.SetFormattedText("ID_UI_PLUSPERCENT", new object[]
		{
			amount * 100f
		});
	}

	// Token: 0x040041BA RID: 16826
	public UILabel nameLabel;

	// Token: 0x040041BB RID: 16827
	public UILabel amountLabel;

	// Token: 0x040041BC RID: 16828
	public GameObject background;
}
