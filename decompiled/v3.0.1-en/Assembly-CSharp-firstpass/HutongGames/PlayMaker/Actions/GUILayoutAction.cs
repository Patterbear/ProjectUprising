using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x0200076B RID: 1899
	[Tooltip("GUILayout base action - don't use!")]
	public abstract class GUILayoutAction : FsmStateAction
	{
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x000E07F0 File Offset: 0x000DE9F0
		public GUILayoutOption[] LayoutOptions
		{
			get
			{
				if (this.options == null)
				{
					this.options = new GUILayoutOption[this.layoutOptions.Length];
					for (int i = 0; i < this.layoutOptions.Length; i++)
					{
						this.options[i] = this.layoutOptions[i].GetGUILayoutOption();
					}
				}
				return this.options;
			}
		}

		// Token: 0x06003442 RID: 13378 RVA: 0x000E0850 File Offset: 0x000DEA50
		public override void Reset()
		{
			this.layoutOptions = new LayoutOption[0];
		}

		// Token: 0x04002270 RID: 8816
		public LayoutOption[] layoutOptions;

		// Token: 0x04002271 RID: 8817
		private GUILayoutOption[] options;
	}
}
