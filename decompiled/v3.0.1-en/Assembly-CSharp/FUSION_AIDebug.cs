using System;
using System.Text;
using HutongGames.PlayMaker;
using UnityEngine;

// Token: 0x0200064A RID: 1610
[ActionCategory("Fusion AI")]
public class FUSION_AIDebug : FsmStateAction
{
	// Token: 0x06003321 RID: 13089 RVA: 0x00122D50 File Offset: 0x00120F50
	public override void OnEnter()
	{
		base.OnEnter();
		this._originalRect = base.State.Position;
		base.State.Position = new Rect(this._originalRect.xMin + (this._originalRect.width - 200f) / 2f, this._originalRect.yMin, 200f, this._originalRect.height);
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x00122DC4 File Offset: 0x00120FC4
	public override void OnUpdate()
	{
		base.OnUpdate();
		this._sb.Remove(0, this._sb.Length);
		for (int i = 0; i < base.State.Actions.Length; i++)
		{
			if (base.State.Actions[i] is FUSION_AIDebug.IAIDebug)
			{
				((FUSION_AIDebug.IAIDebug)base.State.Actions[i]).GetDescriptionString(this._sb);
			}
		}
		base.State.Description = this._sb.ToString();
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x00122E58 File Offset: 0x00121058
	public override void OnExit()
	{
		base.OnExit();
		base.State.Description = string.Empty;
		base.State.Position = this._originalRect;
	}

	// Token: 0x04003B0F RID: 15119
	private const float BigStateWidth = 200f;

	// Token: 0x04003B10 RID: 15120
	private StringBuilder _sb = new StringBuilder();

	// Token: 0x04003B11 RID: 15121
	private Rect _originalRect;

	// Token: 0x0200064B RID: 1611
	public interface IAIDebug
	{
		// Token: 0x06003324 RID: 13092
		void GetDescriptionString(StringBuilder sb);
	}
}
