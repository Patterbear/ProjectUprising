using System;
using Pathfinding.RVO;
using UnityEngine;

// Token: 0x020000C5 RID: 197
[AddComponentMenu("Pathfinding/Local Avoidance/RVO Simulator")]
public class RVOSimulator : MonoBehaviour
{
	// Token: 0x06000746 RID: 1862 RVA: 0x00043EC8 File Offset: 0x000420C8
	public Simulator GetSimulator()
	{
		if (this.simulator == null)
		{
			this.Awake();
		}
		return this.simulator;
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x00043EE4 File Offset: 0x000420E4
	private void Awake()
	{
		RVOSimulator.main = this;
		if (this.desiredSimulatonFPS < 1)
		{
			this.desiredSimulatonFPS = 1;
		}
		if (this.simulator == null)
		{
			int workers = AstarPath.CalculateThreadCount(this.workerThreads);
			this.simulator = new Simulator(workers, this.doubleBuffering);
			this.simulator.Interpolation = this.interpolation;
			this.simulator.DesiredDeltaTime = 1f / (float)this.desiredSimulatonFPS;
			this.simulator.UseUnityTimeDelta = this._useUnityTimeDelta;
		}
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00043F70 File Offset: 0x00042170
	private void Update()
	{
		if (this.desiredSimulatonFPS < 1)
		{
			this.desiredSimulatonFPS = 1;
		}
		this.GetSimulator().DesiredDeltaTime = 1f / (float)this.desiredSimulatonFPS;
		this.simulator.UseUnityTimeDelta = this._useUnityTimeDelta;
		this.GetSimulator().Interpolation = this.interpolation;
		this.GetSimulator().Update();
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00043FD8 File Offset: 0x000421D8
	private void OnDestroy()
	{
		this.simulator.OnDestroy();
	}

	// Token: 0x040005A6 RID: 1446
	public bool doubleBuffering = true;

	// Token: 0x040005A7 RID: 1447
	public bool interpolation = true;

	// Token: 0x040005A8 RID: 1448
	public int desiredSimulatonFPS = 20;

	// Token: 0x040005A9 RID: 1449
	public ThreadCount workerThreads;

	// Token: 0x040005AA RID: 1450
	private Simulator simulator;

	// Token: 0x040005AB RID: 1451
	private bool _useUnityTimeDelta = true;

	// Token: 0x040005AC RID: 1452
	public static RVOSimulator main;
}
