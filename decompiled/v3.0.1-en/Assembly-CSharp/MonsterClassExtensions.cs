using System;
using UnityEngine;

// Token: 0x0200046A RID: 1130
public static class MonsterClassExtensions
{
	// Token: 0x06002473 RID: 9331 RVA: 0x000DD654 File Offset: 0x000DB854
	public static bool IsDifferent(this eMonsterClass us, eMonsterClass them)
	{
		return (us & them) == (eMonsterClass)0;
	}

	// Token: 0x06002474 RID: 9332 RVA: 0x000DD65C File Offset: 0x000DB85C
	public static bool IsDifferent(this eMonsterClass us, GameObject them)
	{
		if (them == null)
		{
			return false;
		}
		Controller component = them.GetComponent<Controller>();
		return !(component == null) && us.IsDifferent(component.CharacterModel.monsterClass);
	}

	// Token: 0x06002475 RID: 9333 RVA: 0x000DD6A0 File Offset: 0x000DB8A0
	public static bool IsSame(this eMonsterClass us, eMonsterClass them)
	{
		return !us.IsDifferent(them);
	}

	// Token: 0x06002476 RID: 9334 RVA: 0x000DD6AC File Offset: 0x000DB8AC
	public static bool IsSame(this eMonsterClass us, GameObject them)
	{
		return !us.IsDifferent(them);
	}
}
