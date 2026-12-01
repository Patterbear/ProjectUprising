using System;
using System.Collections;

// Token: 0x02000312 RID: 786
public class Parser
{
	// Token: 0x06001233 RID: 4659 RVA: 0x0004C060 File Offset: 0x0004A260
	public Parser(string sFunction)
	{
		this.m_sFunction = sFunction;
		this.m_sWhitespace = " \t";
		this.m_sDelimiters = "+-*/^()<>=&|!,";
		this.m_sNumbers = ".0123456789";
		this.m_sLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz%_";
		this.m_sBrackets = "[]";
		this.Parse();
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x0004C0B8 File Offset: 0x0004A2B8
	public IEnumerator GetTokenEnumerator()
	{
		return this.m_alTokens.GetEnumerator();
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x0004C0C8 File Offset: 0x0004A2C8
	private void CheckMultiCharOps()
	{
		ArrayList arrayList = new ArrayList();
		IEnumerator tokenEnumerator = this.GetTokenEnumerator();
		Parser.Token token = null;
		Parser.Token token2 = null;
		if (tokenEnumerator.MoveNext())
		{
			token = (Parser.Token)tokenEnumerator.Current;
		}
		if (tokenEnumerator.MoveNext())
		{
			token2 = (Parser.Token)tokenEnumerator.Current;
		}
		while (token != null)
		{
			if (token.TokenType == Parser.CharType.CT_DELIM && token2 != null && token2.TokenType == Parser.CharType.CT_DELIM)
			{
				string text = token.ToString() + token2.ToString();
				if (text == "&&" || text == "||" || text == "<=" || text == ">=" || text == "!=" || text == "<>" || text == "==")
				{
					token = new Parser.Token(text, Parser.CharType.CT_DELIM);
					if (tokenEnumerator.MoveNext())
					{
						token2 = (Parser.Token)tokenEnumerator.Current;
					}
				}
			}
			arrayList.Add(token);
			token = token2;
			if (token2 != null)
			{
				if (tokenEnumerator.MoveNext())
				{
					token2 = (Parser.Token)tokenEnumerator.Current;
				}
				else
				{
					token2 = null;
				}
			}
			else
			{
				token = null;
			}
		}
		this.m_alTokens = arrayList;
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0004C234 File Offset: 0x0004A434
	private void Parse()
	{
		this.m_alTokens = new ArrayList();
		Parser.CharType charType = Parser.CharType.CT_UNDEF;
		string text = string.Empty;
		CharEnumerator enumerator = this.m_sFunction.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (this.m_sWhitespace.IndexOf(enumerator.Current) > -1)
			{
				if (text.Length > 0)
				{
					this.m_alTokens.Add(new Parser.Token(text, charType));
				}
				text = string.Empty;
			}
			else if (this.m_sDelimiters.IndexOf(enumerator.Current) > -1)
			{
				if (text.Length > 0)
				{
					this.m_alTokens.Add(new Parser.Token(text, charType));
				}
				this.m_alTokens.Add(new Parser.Token(enumerator.Current, Parser.CharType.CT_DELIM));
				text = string.Empty;
				charType = Parser.CharType.CT_UNDEF;
			}
			else if (this.m_sBrackets.IndexOf(enumerator.Current) > -1)
			{
				if (text.Length > 0)
				{
					this.m_alTokens.Add(new Parser.Token(text, charType));
				}
				this.m_alTokens.Add(new Parser.Token(enumerator.Current, Parser.CharType.CT_BRACKETS));
				text = string.Empty;
				charType = Parser.CharType.CT_UNDEF;
			}
			else if (this.m_sNumbers.IndexOf(enumerator.Current) > -1)
			{
				if (text.Length == 0)
				{
					charType = Parser.CharType.CT_NUMBER;
				}
				text += enumerator.Current;
			}
			else if (this.m_sLetters.IndexOf(enumerator.Current) > -1)
			{
				if (text.Length == 0)
				{
					charType = Parser.CharType.CT_LETTER;
				}
				else if (charType != Parser.CharType.CT_LETTER)
				{
					charType = Parser.CharType.CT_UNDEF;
				}
				text += enumerator.Current;
			}
			else
			{
				if (text.Length > 0)
				{
					this.m_alTokens.Add(new Parser.Token(text, charType));
				}
				text = string.Empty;
				charType = Parser.CharType.CT_UNDEF;
			}
		}
		if (text.Length > 0)
		{
			this.m_alTokens.Add(new Parser.Token(text, charType));
		}
		this.CheckMultiCharOps();
	}

	// Token: 0x04000CC8 RID: 3272
	private string m_sFunction;

	// Token: 0x04000CC9 RID: 3273
	private string m_sWhitespace;

	// Token: 0x04000CCA RID: 3274
	private string m_sDelimiters;

	// Token: 0x04000CCB RID: 3275
	private string m_sNumbers;

	// Token: 0x04000CCC RID: 3276
	private string m_sLetters;

	// Token: 0x04000CCD RID: 3277
	private string m_sBrackets;

	// Token: 0x04000CCE RID: 3278
	private ArrayList m_alTokens;

	// Token: 0x02000313 RID: 787
	public enum CharType
	{
		// Token: 0x04000CD0 RID: 3280
		CT_DELIM,
		// Token: 0x04000CD1 RID: 3281
		CT_WHITESPACE,
		// Token: 0x04000CD2 RID: 3282
		CT_NUMBER,
		// Token: 0x04000CD3 RID: 3283
		CT_LETTER,
		// Token: 0x04000CD4 RID: 3284
		CT_BRACKETS,
		// Token: 0x04000CD5 RID: 3285
		CT_UNDEF
	}

	// Token: 0x02000314 RID: 788
	public class Token
	{
		// Token: 0x06001237 RID: 4663 RVA: 0x0004C438 File Offset: 0x0004A638
		public Token(string sToken, Parser.CharType chType)
		{
			this.m_sToken = sToken;
			this.m_chType = chType;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0004C450 File Offset: 0x0004A650
		public Token()
		{
			this.m_sToken = string.Empty;
			this.m_chType = Parser.CharType.CT_UNDEF;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x0004C46C File Offset: 0x0004A66C
		public Token(char chToken, Parser.CharType chType)
		{
			this.m_sToken = string.Empty;
			this.m_sToken += chToken;
			this.m_chType = chType;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x0004C4A0 File Offset: 0x0004A6A0
		public override bool Equals(object sValue)
		{
			if (sValue == null)
			{
				return this.m_sToken == null;
			}
			return (string)sValue == this.m_sToken;
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600123B RID: 4667 RVA: 0x0004C4CC File Offset: 0x0004A6CC
		public Parser.CharType TokenType
		{
			get
			{
				return this.m_chType;
			}
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0004C4D4 File Offset: 0x0004A6D4
		public override string ToString()
		{
			return this.m_sToken;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x0004C4DC File Offset: 0x0004A6DC
		public override int GetHashCode()
		{
			return this.m_sToken.GetHashCode();
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x0004C4EC File Offset: 0x0004A6EC
		public static bool operator ==(Parser.Token sToken, string sValue)
		{
			return (sToken == null && sValue == null) || (sToken != null && sValue != null && sToken.m_sToken == sValue);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x0004C52C File Offset: 0x0004A72C
		public static bool operator !=(Parser.Token sToken, string sValue)
		{
			if (sToken == null || sValue == null)
			{
				return !(sToken == null) || sValue != null;
			}
			return sToken.m_sToken != sValue;
		}

		// Token: 0x04000CD6 RID: 3286
		private string m_sToken;

		// Token: 0x04000CD7 RID: 3287
		private Parser.CharType m_chType;
	}
}
