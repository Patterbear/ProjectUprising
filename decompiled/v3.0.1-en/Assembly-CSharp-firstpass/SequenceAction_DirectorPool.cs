using System;
using EB.Director;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020003CF RID: 975
[MenuItem(Path = "Actions/Director Pool")]
public class SequenceAction_DirectorPool : EB.Sequence.Runtime.Action
{
	// Token: 0x060017EB RID: 6123 RVA: 0x00065A10 File Offset: 0x00063C10
	[Entry]
	public void Populate()
	{
		GameObject gameObject = GameObject.Find("Directors");
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		gameObject = new GameObject("Directors");
		int num = 0;
		DirectorInformation.LocalToWorldDirectors.Clear();
		foreach (GameObject gameObject2 in this.DirectorData)
		{
			if (gameObject2 != null)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(gameObject2);
				gameObject3.transform.parent = gameObject.transform;
				gameObject3.name = gameObject2.name;
				gameObject3.GetComponent<EB.Director.Component>().enabled = false;
				num++;
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000F7F RID: 3967
	[EB.Sequence.Property]
	public GameObject[] DirectorData;

	// Token: 0x04000F80 RID: 3968
	[Trigger]
	public Trigger Out = new Trigger();
}
