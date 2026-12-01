using System;

namespace EB.Sparx
{
	// Token: 0x02000888 RID: 2184
	public static class QuestExtensions
	{
		// Token: 0x06004077 RID: 16503 RVA: 0x0015651C File Offset: 0x0015471C
		public static string GetLocalizedString(this QuestLine.eType type)
		{
			return "ID_UI_QUESTTYPE_" + type.ToString().ToUpper();
		}
	}
}
