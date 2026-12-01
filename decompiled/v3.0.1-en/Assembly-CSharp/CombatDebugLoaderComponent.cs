using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002BB RID: 699
public class CombatDebugLoaderComponent : MonoBehaviour
{
	// Token: 0x06001730 RID: 5936 RVA: 0x000A4744 File Offset: 0x000A2944
	public void Awake()
	{
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040012CC RID: 4812
	[SerializeField]
	private string _sceneToStart;

	// Token: 0x040012CD RID: 4813
	[SerializeField]
	private bool _noDamage;

	// Token: 0x040012CE RID: 4814
	[SerializeField]
	private bool _superHealth;

	// Token: 0x040012CF RID: 4815
	[SerializeField]
	private bool _superMana;

	// Token: 0x040012D0 RID: 4816
	[SerializeField]
	private bool _godMode;

	// Token: 0x040012D1 RID: 4817
	[SerializeField]
	private bool _superSpeed;

	// Token: 0x040012D2 RID: 4818
	[SerializeField]
	private List<string> _debugSpawns;

	// Token: 0x040012D3 RID: 4819
	[SerializeField]
	private int _quantityToSpawn;

	// Token: 0x040012D4 RID: 4820
	[SerializeField]
	private List<string> _debugAbilities;

	// Token: 0x040012D5 RID: 4821
	[SerializeField]
	private bool _getFreshAccount;

	// Token: 0x040012D6 RID: 4822
	[SerializeField]
	private bool _noDisconnectMode;
}
