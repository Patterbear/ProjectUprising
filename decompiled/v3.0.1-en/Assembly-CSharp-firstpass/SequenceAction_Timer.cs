using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200043F RID: 1087
[MenuItem(Path = "Actions/Timer")]
public class SequenceAction_Timer : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A99 RID: 6809 RVA: 0x00072734 File Offset: 0x00070934
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
		this._pause = false;
	}

	// Token: 0x06001A9A RID: 6810 RVA: 0x00072768 File Offset: 0x00070968
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x06001A9B RID: 6811 RVA: 0x00072774 File Offset: 0x00070974
	[Entry]
	public void Pause()
	{
		this._pause = true;
	}

	// Token: 0x06001A9C RID: 6812 RVA: 0x00072780 File Offset: 0x00070980
	[Entry]
	public void Continue()
	{
		this._running = true;
		this._pause = false;
		this.Activate();
	}

	// Token: 0x06001A9D RID: 6813 RVA: 0x00072798 File Offset: 0x00070998
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x06001A9E RID: 6814 RVA: 0x000727A8 File Offset: 0x000709A8
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		if (this._pause)
		{
			return true;
		}
		this._remaining -= Time.deltaTime;
		this.RemainingTime.Value = this._remaining;
		if (this._remaining > 0f)
		{
			return true;
		}
		this.OnTimer.Invoke();
		if (this.OneShot)
		{
			return false;
		}
		this.Start();
		return true;
	}

	// Token: 0x04001209 RID: 4617
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x0400120A RID: 4618
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x0400120B RID: 4619
	[EB.Sequence.Property]
	public bool OneShot;

	// Token: 0x0400120C RID: 4620
	private float _remaining;

	// Token: 0x0400120D RID: 4621
	private bool _running;

	// Token: 0x0400120E RID: 4622
	private bool _pause;

	// Token: 0x0400120F RID: 4623
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
