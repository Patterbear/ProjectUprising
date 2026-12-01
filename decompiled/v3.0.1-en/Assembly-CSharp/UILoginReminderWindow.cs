using System;

// Token: 0x02000A08 RID: 2568
public class UILoginReminderWindow : UIModalWindow
{
	// Token: 0x06004E53 RID: 20051 RVA: 0x001928B0 File Offset: 0x00190AB0
	public override void SetModel(UIModalModel model)
	{
		base.SetModel(model);
		this.daysLeftText.LiteralText = (model as UILoginReminderModel).daysLeft.ToString();
	}

	// Token: 0x04005295 RID: 21141
	public UILabel daysLeftText;
}
