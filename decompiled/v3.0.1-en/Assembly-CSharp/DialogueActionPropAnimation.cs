using System;
using UnityEngine;

// Token: 0x020002E3 RID: 739
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionPropAnimation : DialogueActionBase
{
	// Token: 0x0600188D RID: 6285 RVA: 0x000A9C98 File Offset: 0x000A7E98
	public override string GetDescriptionText()
	{
		return string.Format("Prop Animation.  Prop: {0}, trigger: {1}", this.propName, this.triggerName);
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x000A9CB0 File Offset: 0x000A7EB0
	protected override void Execute()
	{
		ConversationProp conversationProp = ConversationProp.FindConversationProp(this.propName);
		if (null != conversationProp)
		{
			Animator component = conversationProp.GetComponent<Animator>();
			if (null != component)
			{
				component.SetTrigger(this.triggerName);
			}
		}
	}

	// Token: 0x040013D4 RID: 5076
	[Parameter("Prop Name", "")]
	public string propName = string.Empty;

	// Token: 0x040013D5 RID: 5077
	[Parameter("Trigger", "")]
	public string triggerName = string.Empty;
}
