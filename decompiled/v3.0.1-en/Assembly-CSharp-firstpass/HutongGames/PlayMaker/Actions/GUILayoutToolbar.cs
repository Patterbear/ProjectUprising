using System;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x02000788 RID: 1928
	[Tooltip("GUILayout Toolbar. NOTE: Arrays must be the same length as NumButtons or empty.")]
	[ActionCategory(ActionCategory.GUILayout)]
	public class GUILayoutToolbar : GUILayoutAction
	{
		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06003498 RID: 13464 RVA: 0x000E1CEC File Offset: 0x000DFEEC
		public GUIContent[] Contents
		{
			get
			{
				if (this.contents == null)
				{
					this.contents = new GUIContent[this.numButtons.Value];
					for (int i = 0; i < this.numButtons.Value; i++)
					{
						this.contents[i] = new GUIContent();
					}
					for (int j = 0; j < this.imagesArray.Length; j++)
					{
						this.contents[j].image = this.imagesArray[j].Value;
					}
					for (int k = 0; k < this.textsArray.Length; k++)
					{
						this.contents[k].text = this.textsArray[k].Value;
					}
					for (int l = 0; l < this.tooltipsArray.Length; l++)
					{
						this.contents[l].tooltip = this.tooltipsArray[l].Value;
					}
				}
				return this.contents;
			}
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000E1DE4 File Offset: 0x000DFFE4
		public override void Reset()
		{
			base.Reset();
			this.numButtons = 0;
			this.selectedButton = null;
			this.buttonEventsArray = new FsmEvent[0];
			this.imagesArray = new FsmTexture[0];
			this.tooltipsArray = new FsmString[0];
			this.style = "Button";
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000E1E40 File Offset: 0x000E0040
		public override void OnEnter()
		{
			string text = this.ErrorCheck();
			if (!string.IsNullOrEmpty(text))
			{
				this.LogError(text);
				base.Finish();
			}
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x000E1E6C File Offset: 0x000E006C
		public override void OnGUI()
		{
			bool changed = GUI.changed;
			GUI.changed = false;
			this.selectedButton.Value = GUILayout.Toolbar(this.selectedButton.Value, this.Contents, this.style.Value, base.LayoutOptions);
			if (GUI.changed)
			{
				if (this.selectedButton.Value < this.buttonEventsArray.Length)
				{
					base.Fsm.Event(this.buttonEventsArray[this.selectedButton.Value]);
					GUIUtility.ExitGUI();
				}
			}
			else
			{
				GUI.changed = changed;
			}
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x000E1F0C File Offset: 0x000E010C
		public override string ErrorCheck()
		{
			string text = string.Empty;
			if (this.imagesArray.Length > 0 && this.imagesArray.Length != this.numButtons.Value)
			{
				text += "Images array doesn't match NumButtons.\n";
			}
			if (this.textsArray.Length > 0 && this.textsArray.Length != this.numButtons.Value)
			{
				text += "Texts array doesn't match NumButtons.\n";
			}
			if (this.tooltipsArray.Length > 0 && this.tooltipsArray.Length != this.numButtons.Value)
			{
				text += "Tooltips array doesn't match NumButtons.\n";
			}
			return text;
		}

		// Token: 0x040022D2 RID: 8914
		public FsmInt numButtons;

		// Token: 0x040022D3 RID: 8915
		[UIHint(UIHint.Variable)]
		public FsmInt selectedButton;

		// Token: 0x040022D4 RID: 8916
		public FsmEvent[] buttonEventsArray;

		// Token: 0x040022D5 RID: 8917
		public FsmTexture[] imagesArray;

		// Token: 0x040022D6 RID: 8918
		public FsmString[] textsArray;

		// Token: 0x040022D7 RID: 8919
		public FsmString[] tooltipsArray;

		// Token: 0x040022D8 RID: 8920
		public FsmString style;

		// Token: 0x040022D9 RID: 8921
		private GUIContent[] contents;
	}
}
