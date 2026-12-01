using System;
using UnityEngine;

// Token: 0x020002FF RID: 767
public class GateComponent : MonoBehaviour
{
	// Token: 0x0600197F RID: 6527 RVA: 0x000B07A0 File Offset: 0x000AE9A0
	private void Awake()
	{
		this._lastStateHash = 0;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x000B07AC File Offset: 0x000AE9AC
	private void OnEnable()
	{
		this._animator = base.GetComponent<Animator>();
		if (this._animator == null)
		{
			Debug.LogWarning(string.Concat(new object[]
			{
				base.GetType(),
				" requires ",
				typeof(Animator),
				" on a parent object in order to work"
			}), this);
			base.enabled = false;
		}
		ComponentUpdateManager.StartUpdate(this, new Action(this.CheckForStateChange), 20);
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x000B082C File Offset: 0x000AEA2C
	private void CheckForStateChange()
	{
		if (this._animator != null)
		{
			AnimatorStateInfo currentAnimatorStateInfo = this._animator.GetCurrentAnimatorStateInfo(0);
			if (this._lastStateHash != 0 && this._lastStateHash != currentAnimatorStateInfo.fullPathHash)
			{
				if (currentAnimatorStateInfo.IsName("Base Layer.Close"))
				{
					if (this._audioEventClose != FusionAudio.eEvent.None)
					{
						FusionAudio.PostEvent(this._audioEventClose, base.gameObject, true);
					}
				}
				else if (currentAnimatorStateInfo.IsName("Base Layer.Open") && this._audioEventOpen != FusionAudio.eEvent.None)
				{
					FusionAudio.PostEvent(this._audioEventOpen, base.gameObject, true);
				}
			}
			this._lastStateHash = currentAnimatorStateInfo.fullPathHash;
		}
	}

	// Token: 0x0400147B RID: 5243
	[HideInInspector]
	public FusionAudio.eEvent _audioEventOpen;

	// Token: 0x0400147C RID: 5244
	[HideInInspector]
	public FusionAudio.eEvent _audioEventClose;

	// Token: 0x0400147D RID: 5245
	public bool _useLoopingAudioEventOpen;

	// Token: 0x0400147E RID: 5246
	public GateComponent.eGateType _gateAudioType;

	// Token: 0x0400147F RID: 5247
	private Animator _animator;

	// Token: 0x04001480 RID: 5248
	private int _lastStateHash;

	// Token: 0x02000300 RID: 768
	public enum eGateType
	{
		// Token: 0x04001482 RID: 5250
		FloorReveal,
		// Token: 0x04001483 RID: 5251
		LeftDoor,
		// Token: 0x04001484 RID: 5252
		RightDoor
	}
}
