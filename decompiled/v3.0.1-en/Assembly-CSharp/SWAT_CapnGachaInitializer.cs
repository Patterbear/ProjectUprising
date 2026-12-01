using System;
using UnityEngine;

// Token: 0x02000754 RID: 1876
public class SWAT_CapnGachaInitializer : MonoBehaviour
{
	// Token: 0x060036E1 RID: 14049 RVA: 0x00134EE0 File Offset: 0x001330E0
	private void Start()
	{
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		if (gameObject != null || gameObject.name != "capngacha")
		{
			if (gameObject.GetComponent<AnimationSwapSystem>() == null)
			{
				gameObject.AddComponent<AnimationSwapSystem>();
			}
			if (gameObject.GetComponent<AnimationController>() == null)
			{
				gameObject.AddComponent<AnimationController>();
			}
			if (gameObject.GetComponent<PlacedNPCController>() == null)
			{
				PlacedNPCController placedNPCController = gameObject.AddComponent<PlacedNPCController>();
				placedNPCController.npcInternalName = "NPC/Gacha/Brask";
			}
		}
		else
		{
			Debug.LogError("Please Make sure CapnGacha is directly under this object");
		}
	}
}
