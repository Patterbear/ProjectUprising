using System;
using UnityEngine;

// Token: 0x02000AD9 RID: 2777
public class UIButtonSparkleComponent : MonoBehaviour
{
	// Token: 0x17000D85 RID: 3461
	// (get) Token: 0x060054E3 RID: 21731 RVA: 0x001B6318 File Offset: 0x001B4518
	protected virtual bool DisableSparkleOnClick
	{
		get
		{
			return this.disableSparkleOnClick;
		}
	}

	// Token: 0x060054E4 RID: 21732 RVA: 0x001B6320 File Offset: 0x001B4520
	protected virtual void Awake()
	{
		this.Update();
	}

	// Token: 0x060054E5 RID: 21733 RVA: 0x001B6328 File Offset: 0x001B4528
	protected virtual bool ShouldSparkle()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		return currentCharacter != null && !currentCharacter.FlagsRecord.FlagCheck(this.flagsModelId);
	}

	// Token: 0x060054E6 RID: 21734 RVA: 0x001B635C File Offset: 0x001B455C
	protected virtual void SetShouldNotSparkle()
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		if (currentCharacter == null)
		{
			return;
		}
		currentCharacter.FlagsRecord.FlagSet(this.flagsModelId, true);
	}

	// Token: 0x060054E7 RID: 21735 RVA: 0x001B6390 File Offset: 0x001B4590
	public void OnClick()
	{
		if (this.DisableSparkleOnClick)
		{
			this.SetShouldNotSparkle();
			this.Update();
		}
	}

	// Token: 0x060054E8 RID: 21736 RVA: 0x001B63AC File Offset: 0x001B45AC
	public virtual void Update()
	{
		bool flag = this.ShouldSparkle();
		if (this._vfx == null && flag)
		{
			this.StartSparkle();
		}
		else if (this._vfx != null && !flag)
		{
			this.StopSparkle();
		}
	}

	// Token: 0x060054E9 RID: 21737 RVA: 0x001B6400 File Offset: 0x001B4600
	protected virtual void StartSparkle()
	{
		this._vfx = this.sparkleVFX.LoadAsChild((!(this.vfxParent != null)) ? base.gameObject : this.vfxParent);
		if (this._vfx != null)
		{
			this._particleSystems = this._vfx.GetComponentsInChildren<ParticleSystem>();
		}
	}

	// Token: 0x060054EA RID: 21738 RVA: 0x001B6464 File Offset: 0x001B4664
	protected virtual void StopSparkle()
	{
		if (this._vfx != null)
		{
			UnityEngine.Object.Destroy(this._vfx);
		}
	}

	// Token: 0x060054EB RID: 21739 RVA: 0x001B6484 File Offset: 0x001B4684
	protected void ResizeVFX(float size)
	{
		if (this._particleSystems == null)
		{
			return;
		}
		for (int i = 0; i < this._particleSystems.Length; i++)
		{
			this._particleSystems[i].startSize = size;
		}
	}

	// Token: 0x04005A05 RID: 23045
	[HideInInspector]
	public int flagsModelId;

	// Token: 0x04005A06 RID: 23046
	public GameObject vfxParent;

	// Token: 0x04005A07 RID: 23047
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference sparkleVFX;

	// Token: 0x04005A08 RID: 23048
	public bool disableSparkleOnClick = true;

	// Token: 0x04005A09 RID: 23049
	protected GameObject _vfx;

	// Token: 0x04005A0A RID: 23050
	private ParticleSystem[] _particleSystems;
}
