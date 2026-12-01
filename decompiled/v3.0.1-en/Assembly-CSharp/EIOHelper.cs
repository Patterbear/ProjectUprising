using System;
using UnityEngine;

// Token: 0x020002F1 RID: 753
public class EIOHelper : MonoBehaviour
{
	// Token: 0x060018C6 RID: 6342 RVA: 0x000AACE8 File Offset: 0x000A8EE8
	public void EnableFX()
	{
		foreach (EIOFXHelper eiofxhelper in base.GetComponentsInChildren<EIOFXHelper>(true))
		{
			eiofxhelper.CanPulse = true;
		}
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x000AAD1C File Offset: 0x000A8F1C
	public void DisableFX()
	{
		foreach (EIOFXHelper eiofxhelper in base.GetComponentsInChildren<EIOFXHelper>(true))
		{
			eiofxhelper.CanPulse = false;
		}
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x000AAD50 File Offset: 0x000A8F50
	public static EIOHelper FindEIOHelper(GameObject eio, string name)
	{
		InteractionSetComponent componentInParent = eio.GetComponentInParent<InteractionSetComponent>();
		if (componentInParent != null)
		{
			foreach (EIOHelper eiohelper in componentInParent.GetComponentsInChildren<EIOHelper>(true))
			{
				if (eiohelper.gameObject.name == name)
				{
					return eiohelper;
				}
			}
		}
		return null;
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x000AADAC File Offset: 0x000A8FAC
	public static void DisableAllEIOs()
	{
		if (LevelDescriptor.current != null)
		{
			foreach (EIOHelper eiohelper in LevelDescriptor.current.GetComponentsInChildren<EIOHelper>(true))
			{
				eiohelper.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x040013FF RID: 5119
	public GameObject customVFX;
}
