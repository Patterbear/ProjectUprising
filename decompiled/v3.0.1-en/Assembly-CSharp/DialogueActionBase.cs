using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002D4 RID: 724
[Serializable]
public class DialogueActionBase : ScriptableObject
{
	// Token: 0x0600183D RID: 6205 RVA: 0x000A8B48 File Offset: 0x000A6D48
	public virtual string GetDescriptionText()
	{
		return string.Empty;
	}

	// Token: 0x0600183E RID: 6206 RVA: 0x000A8B50 File Offset: 0x000A6D50
	public virtual Color GetBackgroundColor()
	{
		return DialogueActionBase._actionDefault;
	}

	// Token: 0x0600183F RID: 6207 RVA: 0x000A8B58 File Offset: 0x000A6D58
	public void StartExecute()
	{
		this._isExecuting = true;
		this.Execute();
	}

	// Token: 0x06001840 RID: 6208 RVA: 0x000A8B68 File Offset: 0x000A6D68
	public bool IsExecuting()
	{
		return this._isExecuting;
	}

	// Token: 0x06001841 RID: 6209 RVA: 0x000A8B70 File Offset: 0x000A6D70
	public virtual bool IsStallingExecution()
	{
		return false;
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x000A8B74 File Offset: 0x000A6D74
	public virtual void Update()
	{
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x000A8B78 File Offset: 0x000A6D78
	public void StopExecute()
	{
		if (this._isExecuting)
		{
			this._isExecuting = false;
			this.Stop();
		}
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x000A8B94 File Offset: 0x000A6D94
	public virtual void CharactersUsed(HashSet<CharacterModel> charactersOut)
	{
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x000A8B98 File Offset: 0x000A6D98
	protected virtual void Execute()
	{
	}

	// Token: 0x06001846 RID: 6214 RVA: 0x000A8B9C File Offset: 0x000A6D9C
	protected virtual void Stop()
	{
	}

	// Token: 0x04001385 RID: 4997
	private static readonly Color _actionDefault = new Color(1f, 0.779f, 1f);

	// Token: 0x04001386 RID: 4998
	private bool _isExecuting;
}
