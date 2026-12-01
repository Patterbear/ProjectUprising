using System;

// Token: 0x020002D7 RID: 727
[DialogueActionUsage(false)]
[Serializable]
public class DialogueActionEvent : DialogueActionBase
{
	// Token: 0x0600184F RID: 6223 RVA: 0x000A8CA8 File Offset: 0x000A6EA8
	public override string GetDescriptionText()
	{
		return string.Format("Dialog Event: {0}", this.actionID);
	}

	// Token: 0x06001850 RID: 6224 RVA: 0x000A8CBC File Offset: 0x000A6EBC
	public void Raise()
	{
		if (base.IsExecuting() && !this._hasRaised)
		{
			this._hasRaised = true;
			EventManager.instance.Raise(new DialogueEvent(this.actionID, Dialogue.MostRecentOrActiveConversation));
		}
	}

	// Token: 0x06001851 RID: 6225 RVA: 0x000A8CF8 File Offset: 0x000A6EF8
	protected override void Stop()
	{
		this._hasRaised = false;
	}

	// Token: 0x0400138C RID: 5004
	[Parameter("Action ID", "")]
	public string actionID = string.Empty;

	// Token: 0x0400138D RID: 5005
	private bool _hasRaised;
}
