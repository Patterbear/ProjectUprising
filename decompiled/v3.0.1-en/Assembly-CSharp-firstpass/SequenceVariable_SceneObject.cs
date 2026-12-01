using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200044F RID: 1103
[MenuItem(Path = "Variables/Scene Object", VariableType = typeof(GameObject))]
public class SequenceVariable_SceneObject : Variable
{
	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00073368 File Offset: 0x00071568
	// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00073488 File Offset: 0x00071688
	public override object Value
	{
		get
		{
			if (this.ParentName != string.Empty)
			{
				GameObject gameObject = GameObject.Find(this.ParentName);
				if (gameObject != null)
				{
					if (this.Name != string.Empty)
					{
						GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, this.Name);
						if (objectExactMatch != null)
						{
							return objectExactMatch;
						}
						EB.Debug.LogWarning(string.Concat(new object[]
						{
							"SceneObject Variable --- Cannot find object: ",
							this.Name,
							" in hierarchy of object: ",
							base.Parent
						}), new object[0]);
					}
					else
					{
						EB.Debug.LogWarning("SceneObject Variable --- Name not specified!", new object[0]);
					}
				}
				else
				{
					EB.Debug.LogWarning("SceneObject Variable --- Cannot find parent with name: " + base.Parent + "!", new object[0]);
				}
			}
			else
			{
				GameObject gameObject2 = GameObject.Find(this.Name);
				if (gameObject2 != null)
				{
					return gameObject2;
				}
				gameObject2 = GameObject.Find(this.Name + "(Clone)");
				if (gameObject2 != null)
				{
					return gameObject2;
				}
			}
			return null;
		}
		set
		{
			EB.Debug.LogError("SequenceVariable_SceneObject - SET, INVALID OPERATION!", new object[0]);
		}
	}

	// Token: 0x0400123F RID: 4671
	[EB.Sequence.Property]
	public string Name = string.Empty;

	// Token: 0x04001240 RID: 4672
	[EB.Sequence.Property]
	public string ParentName = string.Empty;
}
