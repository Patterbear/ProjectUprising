using System;

// Token: 0x0200029E RID: 670
[Serializable]
public abstract class CameraParams : BaseDataModel
{
	// Token: 0x060015C0 RID: 5568
	public abstract override string GetName();

	// Token: 0x060015C1 RID: 5569
	public abstract override void SetName(string newName);

	// Token: 0x060015C2 RID: 5570
	public abstract override int GetId();

	// Token: 0x060015C3 RID: 5571
	public abstract override void SetId(int id);

	// Token: 0x0400121A RID: 4634
	public const int InvalidID = -1;
}
