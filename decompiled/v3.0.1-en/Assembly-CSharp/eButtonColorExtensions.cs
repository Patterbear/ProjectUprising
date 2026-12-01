using System;

// Token: 0x02000B27 RID: 2855
public static class eButtonColorExtensions
{
	// Token: 0x0600576B RID: 22379 RVA: 0x001C24C4 File Offset: 0x001C06C4
	public static void GetButtonSpriteNames(this eButtonColor color, out string upSpriteName, out string downSpriteName, out string disabledSpriteName)
	{
		switch (color)
		{
		case eButtonColor.RoundBlue:
			upSpriteName = "Button_Round_Blue_Up";
			downSpriteName = "Button_Round_Blue_Down";
			disabledSpriteName = "Button_Round_Disabled";
			break;
		case eButtonColor.RoundOrange:
			upSpriteName = "Button_Round_Orange_Up";
			downSpriteName = "Button_Round_Orange_Down";
			disabledSpriteName = "Button_Round_Disabled";
			break;
		case eButtonColor.SquareBlue:
			upSpriteName = "Button_Square_Blue_Up";
			downSpriteName = "Button_Square_Blue_Down";
			disabledSpriteName = "Button_Square_Disabled";
			break;
		case eButtonColor.SquareOrange:
			upSpriteName = "Button_Square_Orange_Up";
			downSpriteName = "Button_Square_Orange_Down";
			disabledSpriteName = "Button_Square_Disabled";
			break;
		default:
			upSpriteName = string.Format("Button_Square_{0}_Up", color.ToString());
			downSpriteName = string.Format("Button_Square_{0}_Down", color.ToString());
			disabledSpriteName = "Button_Square_Disabled";
			break;
		}
	}
}
