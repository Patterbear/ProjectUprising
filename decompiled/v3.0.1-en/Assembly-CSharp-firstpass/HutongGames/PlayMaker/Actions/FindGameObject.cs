using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200074E RID: 1870
	[Tooltip("Finds a Game Object by Name and/or Tag.")]
	[ActionCategory(ActionCategory.GameObject)]
	public class FindGameObject : FsmStateAction
	{
		// Token: 0x060033D0 RID: 13264 RVA: 0x000DF03C File Offset: 0x000DD23C
		public override void Reset()
		{
			this.objectName = string.Empty;
			this.withTag = "Untagged";
			this.store = null;
		}

		// Token: 0x060033D1 RID: 13265 RVA: 0x000DF068 File Offset: 0x000DD268
		public override void OnEnter()
		{
			base.Finish();
			if (!(this.withTag.Value != "Untagged"))
			{
				this.store.Value = GameObject.Find(this.objectName.Value);
				return;
			}
			if (!string.IsNullOrEmpty(this.objectName.Value))
			{
				GameObject[] array = GameObject.FindGameObjectsWithTag(this.withTag.Value);
				foreach (GameObject gameObject in array)
				{
					if (gameObject.name == this.objectName.Value)
					{
						this.store.Value = gameObject;
						return;
					}
				}
				this.store.Value = null;
				return;
			}
			this.store.Value = GameObject.FindGameObjectWithTag(this.withTag.Value);
		}

		// Token: 0x060033D2 RID: 13266 RVA: 0x000DF144 File Offset: 0x000DD344
		public override string ErrorCheck()
		{
			if (string.IsNullOrEmpty(this.objectName.Value) && string.IsNullOrEmpty(this.withTag.Value))
			{
				return "Specify Name, Tag, or both.";
			}
			return null;
		}

		// Token: 0x040021EC RID: 8684
		[Tooltip("The name of the GameObject to find. You can leave this empty if you specify a Tag.")]
		public FsmString objectName;

		// Token: 0x040021ED RID: 8685
		[Tooltip("Find a GameObject with this tag. If Object Name is specified then both name and Tag must match.")]
		[UIHint(UIHint.Tag)]
		public FsmString withTag;

		// Token: 0x040021EE RID: 8686
		[RequiredField]
		[UIHint(UIHint.Variable)]
		[Tooltip("Store the result in a GameObject variable.")]
		public FsmGameObject store;
	}
}
