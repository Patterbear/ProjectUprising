using System;
using System.Text;
using EB;
using UnityEngine;

// Token: 0x02000267 RID: 615
public static class NameGenerator
{
	// Token: 0x06001408 RID: 5128 RVA: 0x00094910 File Offset: 0x00092B10
	public static string GenerateCharacterFirstName(bool isMale)
	{
		return NameGenerator.GenerateNameFromFile((!isMale) ? "Bundles/Data/syllables_first_name_female" : "Bundles/Data/syllables_first_name_male");
	}

	// Token: 0x06001409 RID: 5129 RVA: 0x0009492C File Offset: 0x00092B2C
	public static string GenerateCharacterLastName()
	{
		return NameGenerator.GenerateNameFromFile("Bundles/Data/syllables_last_name");
	}

	// Token: 0x0600140A RID: 5130 RVA: 0x00094938 File Offset: 0x00092B38
	public static bool IsBlacklisted(string name)
	{
		TextAsset textAsset = FusionLoader.Load("Bundles/Data/blacklisted_names", typeof(TextAsset), eFileExtension.TXT) as TextAsset;
		string[] array = textAsset.text.ToLower().Split(new char[]
		{
			'\n'
		});
		name = name.ToLower();
		if (array.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]) && name.Contains(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600140B RID: 5131 RVA: 0x000949C0 File Offset: 0x00092BC0
	private static string GenerateNameFromFile(string filename)
	{
		TextAsset textAsset = FusionLoader.Load(filename, typeof(TextAsset), eFileExtension.TXT) as TextAsset;
		string[] array = textAsset.text.Split(new char[]
		{
			'\n'
		});
		if (array.Length == 0)
		{
			DebugSystem.LogError("NameGenerator failed to load syllables from file: " + filename);
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = UnityEngine.Random.Range(1, 3);
		int num2 = 0;
		while (num2 < num || stringBuilder.Length < 3)
		{
			string text = array[UnityEngine.Random.Range(0, array.Length - 1)].Trim(Environment.NewLine.ToCharArray());
			if (text.Length > 0)
			{
				if (stringBuilder.Length == 0)
				{
					stringBuilder.Append(char.ToUpper(text[0]));
					stringBuilder.Append(text.Substring(1));
				}
				else
				{
					stringBuilder.Append(text);
				}
			}
			num2++;
		}
		return (stringBuilder.Length <= 10) ? stringBuilder.ToString() : stringBuilder.ToString(0, 10);
	}

	// Token: 0x040010B4 RID: 4276
	private const string FirstNameMaleSyllablesFile = "Bundles/Data/syllables_first_name_male";

	// Token: 0x040010B5 RID: 4277
	private const string FirstNameFemaleSyllablesFile = "Bundles/Data/syllables_first_name_female";

	// Token: 0x040010B6 RID: 4278
	private const string LastNameSyllablesFile = "Bundles/Data/syllables_last_name";

	// Token: 0x040010B7 RID: 4279
	private const string BlacklistedNamesFile = "Bundles/Data/blacklisted_names";
}
