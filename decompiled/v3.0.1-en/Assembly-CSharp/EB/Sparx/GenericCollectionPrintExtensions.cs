using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000889 RID: 2185
	public static class GenericCollectionPrintExtensions
	{
		// Token: 0x06004078 RID: 16504 RVA: 0x00156538 File Offset: 0x00154738
		private static string TabbedString(int level, string s)
		{
			for (int i = 0; i < level; i++)
			{
				s = "\t" + s;
			}
			return s;
		}

		// Token: 0x06004079 RID: 16505 RVA: 0x00156568 File Offset: 0x00154768
		public static void PrettyPrint(this Hashtable data, string name)
		{
			string message = GenericCollectionPrintExtensions.PrettyPrintInternal(data, name, 0);
			Debug.LogWarning(message, new object[0]);
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x0015658C File Offset: 0x0015478C
		public static void PrettyPrint(this ArrayList list, string name)
		{
			string message = GenericCollectionPrintExtensions.PrettyPrintInternal(list, name, 0);
			Debug.LogWarning(message, new object[0]);
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x001565B0 File Offset: 0x001547B0
		private static string PrettyPrintInternal(Hashtable data, string name, int level)
		{
			string text = GenericCollectionPrintExtensions.TabbedString(level, name + ":\n");
			text += GenericCollectionPrintExtensions.TabbedString(level, "{\n");
			if (data != null)
			{
				foreach (object obj in data)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					if (dictionaryEntry.Value is Hashtable)
					{
						text += GenericCollectionPrintExtensions.PrettyPrintInternal(dictionaryEntry.Value as Hashtable, dictionaryEntry.Key.ToString(), level + 1);
					}
					else if (dictionaryEntry.Value is ArrayList)
					{
						text += GenericCollectionPrintExtensions.PrettyPrintInternal(dictionaryEntry.Value as ArrayList, dictionaryEntry.Key.ToString(), level + 1);
					}
					else
					{
						text += GenericCollectionPrintExtensions.TabbedString(level + 1, string.Concat(new object[]
						{
							dictionaryEntry.Key,
							" : ",
							dictionaryEntry.Value,
							"\n"
						}));
					}
				}
			}
			text += GenericCollectionPrintExtensions.TabbedString(level, "}\n");
			return text;
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x00156708 File Offset: 0x00154908
		private static string PrettyPrintInternal(ArrayList list, string name, int level)
		{
			string str = GenericCollectionPrintExtensions.TabbedString(level, name + ":\n");
			str += GenericCollectionPrintExtensions.TabbedString(level, "{\n");
			if (list != null)
			{
				int num = 0;
				while (list != null && num < list.Count)
				{
					object obj = list[num];
					if (obj is Hashtable)
					{
						str += GenericCollectionPrintExtensions.PrettyPrintInternal(obj as Hashtable, num.ToString(), level + 1);
					}
					else if (obj is ArrayList)
					{
						str += GenericCollectionPrintExtensions.PrettyPrintInternal(obj as ArrayList, num.ToString(), level + 1);
					}
					else
					{
						str += GenericCollectionPrintExtensions.TabbedString(level + 1, string.Concat(new object[]
						{
							num,
							" : ",
							obj,
							"\n"
						}));
					}
					num++;
				}
			}
			return str + GenericCollectionPrintExtensions.TabbedString(level, "}\n");
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x00156808 File Offset: 0x00154A08
		public static void PrettyPrint(object obj, string name)
		{
			ArrayList arrayList = obj as ArrayList;
			if (arrayList != null)
			{
				arrayList.PrettyPrint(name);
			}
			else
			{
				Hashtable data = obj as Hashtable;
				data.PrettyPrint(name);
			}
		}
	}
}
