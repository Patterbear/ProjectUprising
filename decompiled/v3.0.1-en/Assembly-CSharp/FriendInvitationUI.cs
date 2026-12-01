using System;
using EB;
using EB.Sparx;

// Token: 0x02000988 RID: 2440
public class FriendInvitationUI
{
	// Token: 0x060049A7 RID: 18855 RVA: 0x0017D52C File Offset: 0x0017B72C
	public static void ShowInvitation(string playerName, Id playerId, System.Action<bool, Id> resultCallBack)
	{
		if (!UIWindowingSystem.Instance.IsLocked)
		{
			UIModalToastDialogueModel toasterModel = new UIModalToastDialogueModel();
			toasterModel.visualStyle = eModalVisualStyle.ToastDialogue;
			toasterModel.textTitle = "ID_UI_FRIEND_INVITATION";
			toasterModel.PreLocalizedTextBody = Localizer.Format("ID_UI_WANTS_TO_BE_FRIENDS", new object[]
			{
				playerName
			});
			toasterModel.queued = true;
			toasterModel.buttons[eModalButtons.Decline].color = eButtonColor.Red;
			toasterModel.action = delegate(eModalButtons button)
			{
				bool arg = false;
				if (button == eModalButtons.MutePlayer)
				{
					ProfileManager.Instance.MutePlayer(playerId);
				}
				else if (button == eModalButtons.Accept)
				{
					arg = true;
				}
				resultCallBack(arg, playerId);
				toasterModel.ModalWindowObj.GetComponent<ToastDialogueController>().RemoveWindow(false);
			};
			toasterModel.CreateAndShow();
		}
	}
}
