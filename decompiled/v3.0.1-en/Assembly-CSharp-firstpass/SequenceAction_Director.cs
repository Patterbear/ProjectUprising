using System;
using EB;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020003CE RID: 974
[MenuItem(Path = "Actions/Director")]
public class SequenceAction_Director : EB.Sequence.Runtime.Action
{
	// Token: 0x060017E3 RID: 6115 RVA: 0x0006589C File Offset: 0x00063A9C
	public override void Dispose()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
			UnityEngine.Object.Destroy(this._instance.gameObject);
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000658D8 File Offset: 0x00063AD8
	public override void Init()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.DirectorData);
		this._instance = ((!(gameObject != null)) ? null : gameObject.GetComponent<EB.Director.Component>());
		if (this._instance == null)
		{
			EB.Debug.LogError("ERROR: missing director data on prefab!", new object[0]);
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			UnityEngine.Object.DontDestroyOnLoad(this._instance);
			this._instance.Bind(this);
		}
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x00065954 File Offset: 0x00063B54
	public override bool Update()
	{
		return this._instance != null && this._instance.IsPlaying;
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x00065974 File Offset: 0x00063B74
	[Entry]
	public void Play()
	{
		if (this._instance != null)
		{
			this._instance.Play();
			this.Activate();
		}
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x0006599C File Offset: 0x00063B9C
	[Entry]
	public void Pause()
	{
		if (this._instance != null)
		{
			this._instance.Pause();
		}
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x000659BC File Offset: 0x00063BBC
	[Entry]
	public void Resume()
	{
		if (this._instance != null)
		{
			this._instance.Resume();
		}
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000659DC File Offset: 0x00063BDC
	[Entry]
	public void Stop()
	{
		if (this._instance != null)
		{
			this._instance.Stop();
		}
	}

	// Token: 0x04000F79 RID: 3961
	[EB.Sequence.Property]
	public GameObject DirectorData;

	// Token: 0x04000F7A RID: 3962
	[Variable(Show = false)]
	public Variable[] Groups = new Variable[0];

	// Token: 0x04000F7B RID: 3963
	[Trigger(Show = false)]
	public Trigger[] Events = new Trigger[0];

	// Token: 0x04000F7C RID: 3964
	private EB.Director.Component _instance;

	// Token: 0x04000F7D RID: 3965
	[Trigger]
	public Trigger Started = new Trigger();

	// Token: 0x04000F7E RID: 3966
	[Trigger]
	public Trigger Stopped = new Trigger();
}
