using System;

// Token: 0x02000A07 RID: 2567
public class UILoginReminderModel : UIModalModel
{
	// Token: 0x06004E51 RID: 20049 RVA: 0x00192898 File Offset: 0x00190A98
	public UILoginReminderModel()
	{
		this.visualStyle = eModalVisualStyle.LoginReminderDialog;
	}

	// Token: 0x04005294 RID: 21140
	public int daysLeft;
}
