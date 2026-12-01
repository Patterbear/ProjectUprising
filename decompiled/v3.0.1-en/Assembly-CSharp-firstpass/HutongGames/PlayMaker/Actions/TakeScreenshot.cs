using System;
using System.IO;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	// Token: 0x020008CB RID: 2251
	[Tooltip("Saves a Screenshot to the users MyPictures folder. TIP: Can be useful for automated testing and debugging.")]
	[ActionCategory(ActionCategory.Application)]
	public class TakeScreenshot : FsmStateAction
	{
		// Token: 0x060039FD RID: 14845 RVA: 0x000F3C74 File Offset: 0x000F1E74
		public override void Reset()
		{
			this.filename = string.Empty;
			this.autoNumber = false;
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x000F3C90 File Offset: 0x000F1E90
		public override void OnEnter()
		{
			if (string.IsNullOrEmpty(this.filename.Value))
			{
				return;
			}
			string text = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) + "/";
			string path = text + this.filename.Value + ".png";
			if (this.autoNumber)
			{
				while (File.Exists(path))
				{
					this.screenshotCount++;
					path = string.Concat(new object[]
					{
						text,
						this.filename.Value,
						this.screenshotCount,
						".png"
					});
				}
			}
			Application.CaptureScreenshot(path);
			base.Finish();
		}

		// Token: 0x0400287B RID: 10363
		[RequiredField]
		public FsmString filename;

		// Token: 0x0400287C RID: 10364
		public bool autoNumber;

		// Token: 0x0400287D RID: 10365
		private int screenshotCount;
	}
}
