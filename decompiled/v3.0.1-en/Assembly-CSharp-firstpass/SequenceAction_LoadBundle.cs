using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000431 RID: 1073
[MenuItem(Path = "Actions/Load Bundle")]
public class SequenceAction_LoadBundle : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A6F RID: 6767 RVA: 0x000719A8 File Offset: 0x0006FBA8
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001A70 RID: 6768 RVA: 0x000719B0 File Offset: 0x0006FBB0
	[Entry]
	public void Load()
	{
		AssetBundleManager.Instance.LoadBundle(this.BundleName);
		this.Activate();
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x000719CC File Offset: 0x0006FBCC
	public override bool Update()
	{
		if (!AssetBundleManager.Instance.IsBundleLoaded(this.BundleName))
		{
			return true;
		}
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x040011C5 RID: 4549
	[Property]
	public string BundleName = string.Empty;

	// Token: 0x040011C6 RID: 4550
	[Trigger]
	public Trigger Finished = new Trigger();
}
