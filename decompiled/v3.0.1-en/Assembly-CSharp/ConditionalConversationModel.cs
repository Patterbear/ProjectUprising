using System;

// Token: 0x0200038E RID: 910
[Serializable]
public class ConditionalConversationModel : BaseDataModel
{
	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06002018 RID: 8216 RVA: 0x000CE4A0 File Offset: 0x000CC6A0
	public ConversationModel Conversation
	{
		get
		{
			return (this.conversationId == 0) ? null : ConversationCatalog.Instance.GetModel(this.conversationId);
		}
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000CE4C4 File Offset: 0x000CC6C4
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600201A RID: 8218 RVA: 0x000CE4CC File Offset: 0x000CC6CC
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x000CE4E8 File Offset: 0x000CC6E8
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x000CE4F0 File Offset: 0x000CC6F0
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x000CE510 File Offset: 0x000CC710
	public bool Evaluate()
	{
		return this.conditions == null || this.conditions.EvaluateConditions();
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x000CE52C File Offset: 0x000CC72C
	public bool RegisterForConditionsSatisfiedCallback(Action<ConversationModel> onConditionsSatisfied)
	{
		if (this.conditions != null && this.conditions.RegisterForEvents(new Action(this.OnEventsSatisfied)))
		{
			this._onConditionsSatisfied = (Action<ConversationModel>)Delegate.Remove(this._onConditionsSatisfied, onConditionsSatisfied);
			this._onConditionsSatisfied = (Action<ConversationModel>)Delegate.Combine(this._onConditionsSatisfied, onConditionsSatisfied);
			return true;
		}
		return false;
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x000CE594 File Offset: 0x000CC794
	public void UnregisterForConditionsSatisfiedCallback(Action<ConversationModel> onConditionsSatisfied)
	{
		if (this.conditions != null)
		{
			this.conditions.UnregisterForEvents(new Action(this.OnEventsSatisfied));
		}
		this._onConditionsSatisfied = (Action<ConversationModel>)Delegate.Remove(this._onConditionsSatisfied, onConditionsSatisfied);
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x000CE5D0 File Offset: 0x000CC7D0
	public bool ContainsEventBasedConditions()
	{
		return this.conditions != null && this.conditions.ContainsEventBasedConditions();
	}

	// Token: 0x06002021 RID: 8225 RVA: 0x000CE5EC File Offset: 0x000CC7EC
	private void OnEventsSatisfied()
	{
		if (this._onConditionsSatisfied != null)
		{
			this._onConditionsSatisfied(this.Conversation);
		}
	}

	// Token: 0x04001881 RID: 6273
	[Parameter("Internal Name", "")]
	public string internalName = "New_Conditional_Conversation";

	// Token: 0x04001882 RID: 6274
	public int conversationId;

	// Token: 0x04001883 RID: 6275
	public ConditionMultiSets conditions;

	// Token: 0x04001884 RID: 6276
	public int id;

	// Token: 0x04001885 RID: 6277
	private Action<ConversationModel> _onConditionsSatisfied;
}
