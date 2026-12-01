using System;
using System.Collections;

// Token: 0x020002E8 RID: 744
public class EqCompiler
{
	// Token: 0x0600115D RID: 4445 RVA: 0x0004A574 File Offset: 0x00048774
	public EqCompiler(bool bIncludeStandardFunctions)
	{
		this.SetFunction("0");
		if (bIncludeStandardFunctions)
		{
			CFunctionLibrary.AddFunctions(this);
		}
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0004A5AC File Offset: 0x000487AC
	public EqCompiler(string sEquation, bool bIncludeStandardFunctions)
	{
		this.SetFunction(sEquation);
		if (bIncludeStandardFunctions)
		{
			CFunctionLibrary.AddFunctions(this);
		}
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0004A5E0 File Offset: 0x000487E0
	private EqCompiler.CValue Paren()
	{
		bool flag = false;
		EqCompiler.CValue cvalue = null;
		if (this.m_currentToken.ToString() == "(")
		{
			this.PositionNextToken();
			cvalue = this.Relational();
			if (this.m_currentToken.ToString() == ",")
			{
				return cvalue;
			}
			if (this.m_currentToken.ToString() != ")")
			{
				throw new ApplicationException("Unmatched parenthesis in equation.");
			}
		}
		else
		{
			Parser.CharType tokenType = this.m_currentToken.TokenType;
			if (tokenType != Parser.CharType.CT_NUMBER)
			{
				if (tokenType == Parser.CharType.CT_LETTER)
				{
					if (this.m_nextToken.ToString() == "(")
					{
						int num = this.m_slFunctions.IndexOfKey(this.m_currentToken.ToString());
						if (num < 0)
						{
							throw new ApplicationException("Function not found - " + this.m_currentToken.ToString());
						}
						EqCompiler.CFunction cfunction = (EqCompiler.CFunction)this.m_slFunctions.GetByIndex(num);
						ArrayList arrayList = new ArrayList();
						do
						{
							this.PositionNextToken();
							cvalue = this.Paren();
							arrayList.Add(cvalue);
						}
						while (this.m_currentToken.ToString() == ",");
						if (this.m_currentToken.ToString() == ")")
						{
							this.PositionNextToken();
						}
						flag = true;
						cvalue = cfunction.CreateInstance(arrayList);
					}
					else
					{
						cvalue = this.GetVariableByName(this.m_currentToken.ToString());
					}
				}
			}
			else
			{
				cvalue = new EqCompiler.CNumber(this.m_currentToken.ToString());
			}
		}
		if (!flag)
		{
			this.PositionNextToken();
		}
		return cvalue;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0004A788 File Offset: 0x00048988
	private EqCompiler.CValue Sign()
	{
		bool flag = false;
		Parser.Token oToken = null;
		if (this.m_currentToken == "+" || this.m_currentToken == "-")
		{
			oToken = this.m_currentToken;
			flag = (this.m_currentToken == "-");
			this.PositionNextToken();
		}
		EqCompiler.CValue cvalue = this.Paren();
		if (flag)
		{
			this.CheckParms(oToken, cvalue);
			cvalue = new EqCompiler.CSignNeg(cvalue);
		}
		return cvalue;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0004A800 File Offset: 0x00048A00
	private EqCompiler.CValue Power()
	{
		EqCompiler.CValue cvalue = this.Sign();
		while (this.m_currentToken == "^")
		{
			Parser.Token currentToken = this.m_currentToken;
			this.PositionNextToken();
			EqCompiler.CValue cvalue2 = this.Sign();
			this.CheckParms(currentToken, cvalue, cvalue2);
			cvalue = this.OpFactory(currentToken, cvalue, cvalue2);
		}
		return cvalue;
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0004A858 File Offset: 0x00048A58
	private EqCompiler.CValue MultDiv()
	{
		EqCompiler.CValue cvalue = this.Power();
		while (this.m_currentToken == "*" || this.m_currentToken == "/")
		{
			Parser.Token currentToken = this.m_currentToken;
			this.PositionNextToken();
			EqCompiler.CValue cvalue2 = this.Power();
			this.CheckParms(currentToken, cvalue, cvalue2);
			cvalue = this.OpFactory(currentToken, cvalue, cvalue2);
		}
		return cvalue;
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x0004A8C4 File Offset: 0x00048AC4
	private EqCompiler.CValue AddSub()
	{
		EqCompiler.CValue cvalue = this.MultDiv();
		while (this.m_currentToken == "+" || this.m_currentToken == "-")
		{
			Parser.Token currentToken = this.m_currentToken;
			this.PositionNextToken();
			EqCompiler.CValue cvalue2 = this.MultDiv();
			this.CheckParms(currentToken, cvalue, cvalue2);
			cvalue = this.OpFactory(currentToken, cvalue, cvalue2);
		}
		return cvalue;
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0004A930 File Offset: 0x00048B30
	private EqCompiler.CValue Relational()
	{
		EqCompiler.CValue cvalue = this.AddSub();
		while (this.m_currentToken == "&&" || this.m_currentToken == "||" || this.m_currentToken == "==" || this.m_currentToken == "<" || this.m_currentToken == ">" || this.m_currentToken == "<=" || this.m_currentToken == ">=" || this.m_currentToken == "!=" || this.m_currentToken == "<>")
		{
			Parser.Token currentToken = this.m_currentToken;
			this.PositionNextToken();
			EqCompiler.CValue cvalue2 = this.Relational();
			this.CheckParms(currentToken, cvalue, cvalue2);
			cvalue = this.OpFactory(currentToken, cvalue, cvalue2);
		}
		return cvalue;
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0004AA30 File Offset: 0x00048C30
	private EqCompiler.CValue OpFactory(Parser.Token oSourceOp, EqCompiler.CValue oValue1, EqCompiler.CValue oValue2)
	{
		foreach (EqCompiler.COperator coperator in this.m_aOps)
		{
			if (coperator.IsMatch(oSourceOp))
			{
				return coperator.Factory(oValue1, oValue2);
			}
		}
		throw new ApplicationException("Invalid operator in equation.");
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0004AA7C File Offset: 0x00048C7C
	private void CheckParms(Parser.Token oToken, EqCompiler.CValue arg1, EqCompiler.CValue arg2)
	{
		if (arg1 == null || arg2 == null)
		{
			throw new ApplicationException("Argument not supplied near " + oToken.ToString() + " operation.");
		}
	}

	// Token: 0x06001167 RID: 4455 RVA: 0x0004AAA8 File Offset: 0x00048CA8
	private void CheckParms(Parser.Token oToken, EqCompiler.CValue arg1)
	{
		if (arg1 == null)
		{
			throw new ApplicationException("Argument not supplied near " + oToken.ToString() + " operation.");
		}
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0004AACC File Offset: 0x00048CCC
	private void InitFunctions()
	{
		this.m_aOps = new EqCompiler.COperator[11];
		this.m_aOps[0] = new EqCompiler.CAdd();
		this.m_aOps[1] = new EqCompiler.CSubtract();
		this.m_aOps[2] = new EqCompiler.CMultiply();
		this.m_aOps[3] = new EqCompiler.CDivide();
		this.m_aOps[4] = new EqCompiler.CGreaterThan();
		this.m_aOps[5] = new EqCompiler.CGreaterThanEq();
		this.m_aOps[6] = new EqCompiler.CLessThan();
		this.m_aOps[7] = new EqCompiler.CLessThanEq();
		this.m_aOps[8] = new EqCompiler.CEqual();
		this.m_aOps[9] = new EqCompiler.CNotEqual();
		this.m_aOps[10] = new EqCompiler.CPower();
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0004AB78 File Offset: 0x00048D78
	private void PositionNextToken()
	{
		if (this.m_currentToken == null)
		{
			if (!this.m_enumTokens.MoveNext())
			{
				throw new ApplicationException("Invalid equation.");
			}
			this.m_nextToken = (Parser.Token)this.m_enumTokens.Current;
		}
		this.m_currentToken = this.m_nextToken;
		if (!this.m_enumTokens.MoveNext())
		{
			this.m_nextToken = new Parser.Token();
		}
		else
		{
			this.m_nextToken = (Parser.Token)this.m_enumTokens.Current;
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x0004AC0C File Offset: 0x00048E0C
	private EqCompiler.CVariable GetVariableByName(string sVarName)
	{
		if (this.m_slVariables == null)
		{
			this.m_slVariables = new SortedList();
		}
		int num = this.m_slVariables.IndexOfKey(sVarName);
		if (num > -1)
		{
			return (EqCompiler.CVariable)this.m_slVariables.GetByIndex(num);
		}
		EqCompiler.CVariable cvariable = new EqCompiler.CVariable(sVarName);
		this.m_slVariables.Add(sVarName, cvariable);
		return cvariable;
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x0600116B RID: 4459 RVA: 0x0004AC6C File Offset: 0x00048E6C
	public int VariableCount
	{
		get
		{
			return this.m_slVariables.Count;
		}
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0004AC7C File Offset: 0x00048E7C
	public void SetVariable(string sVarName, double dValue)
	{
		EqCompiler.CVariable variableByName = this.GetVariableByName(sVarName);
		variableByName.SetValue(dValue);
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0004AC98 File Offset: 0x00048E98
	public string[] GetVariableList()
	{
		if (this.m_slVariables.Count == 0)
		{
			return null;
		}
		string[] array = new string[this.m_slVariables.Count];
		IEnumerator enumerator = this.m_slVariables.GetKeyList().GetEnumerator();
		string text = string.Empty;
		int num = 0;
		while (enumerator.MoveNext())
		{
			object obj = enumerator.Current;
			text = (string)obj;
			array[num] = text;
			num++;
		}
		return array;
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0004AD08 File Offset: 0x00048F08
	public void SetFunction(string sEquation)
	{
		this.m_currentToken = null;
		this.m_nextToken = null;
		this.m_sEquation = sEquation;
		this.m_Function = null;
		this.InitFunctions();
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0004AD38 File Offset: 0x00048F38
	public void Compile()
	{
		Parser parser = new Parser(this.m_sEquation);
		this.m_enumTokens = parser.GetTokenEnumerator();
		this.PositionNextToken();
		this.m_Function = this.Relational();
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x0004AD70 File Offset: 0x00048F70
	public double Calculate()
	{
		if (this.m_Function == null)
		{
			this.Compile();
		}
		return this.m_Function.GetValue();
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0004AD90 File Offset: 0x00048F90
	public void AddFunction(EqCompiler.CFunction oFunc)
	{
		this.m_slFunctions.Add(oFunc.GetFunction(), oFunc);
	}

	// Token: 0x04000C8E RID: 3214
	private string m_sEquation;

	// Token: 0x04000C8F RID: 3215
	private EqCompiler.CValue m_Function;

	// Token: 0x04000C90 RID: 3216
	private Parser.Token m_currentToken;

	// Token: 0x04000C91 RID: 3217
	private Parser.Token m_nextToken;

	// Token: 0x04000C92 RID: 3218
	private IEnumerator m_enumTokens;

	// Token: 0x04000C93 RID: 3219
	private SortedList m_slVariables = new SortedList();

	// Token: 0x04000C94 RID: 3220
	private SortedList m_slFunctions = new SortedList();

	// Token: 0x04000C95 RID: 3221
	private EqCompiler.COperator[] m_aOps;

	// Token: 0x020002E9 RID: 745
	private class CSignNeg : EqCompiler.CValue
	{
		// Token: 0x06001172 RID: 4466 RVA: 0x0004ADA4 File Offset: 0x00048FA4
		public CSignNeg(EqCompiler.CValue oValue)
		{
			this.m_oValue = oValue;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x0004ADB4 File Offset: 0x00048FB4
		public override double GetValue()
		{
			return this.m_oValue.GetValue() * -1.0;
		}

		// Token: 0x04000C96 RID: 3222
		private EqCompiler.CValue m_oValue;
	}

	// Token: 0x020002EA RID: 746
	public abstract class CValue
	{
		// Token: 0x06001175 RID: 4469
		public abstract double GetValue();
	}

	// Token: 0x020002EB RID: 747
	public class CVariable : EqCompiler.CValue
	{
		// Token: 0x06001176 RID: 4470 RVA: 0x0004ADD4 File Offset: 0x00048FD4
		public CVariable(string sVarName)
		{
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x0004ADDC File Offset: 0x00048FDC
		public CVariable(string sVarName, double dValue)
		{
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0004ADE4 File Offset: 0x00048FE4
		public void SetValue(double dValue)
		{
			this.m_dValue = dValue;
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x0004ADF0 File Offset: 0x00048FF0
		public override double GetValue()
		{
			return this.m_dValue;
		}

		// Token: 0x04000C97 RID: 3223
		private double m_dValue;
	}

	// Token: 0x020002EC RID: 748
	public class CNumber : EqCompiler.CValue
	{
		// Token: 0x0600117A RID: 4474 RVA: 0x0004ADF8 File Offset: 0x00048FF8
		public CNumber(string sValue)
		{
			this.m_dValue = Convert.ToDouble(sValue);
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x0004AE0C File Offset: 0x0004900C
		public CNumber(double dValue)
		{
			this.m_dValue = dValue;
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0004AE1C File Offset: 0x0004901C
		public override double GetValue()
		{
			return this.m_dValue;
		}

		// Token: 0x04000C98 RID: 3224
		private double m_dValue;
	}

	// Token: 0x020002ED RID: 749
	private abstract class COperator : EqCompiler.CValue
	{
		// Token: 0x0600117E RID: 4478
		public abstract bool IsMatch(Parser.Token tkn);

		// Token: 0x0600117F RID: 4479
		public abstract EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2);

		// Token: 0x06001180 RID: 4480 RVA: 0x0004AE2C File Offset: 0x0004902C
		protected void CheckParms(string sOp, EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			if (arg1 == null || arg2 == null)
			{
				throw new ApplicationException("Missing expression on " + sOp + " operator.");
			}
		}
	}

	// Token: 0x020002EE RID: 750
	public abstract class CFunction : EqCompiler.CValue
	{
		// Token: 0x06001182 RID: 4482
		public abstract string GetFunction();

		// Token: 0x06001183 RID: 4483
		public abstract void SetValue(ArrayList alValues);

		// Token: 0x06001184 RID: 4484
		public abstract EqCompiler.CFunction CreateInstance(ArrayList alValues);

		// Token: 0x06001185 RID: 4485 RVA: 0x0004AE64 File Offset: 0x00049064
		protected void CheckParms(ArrayList alValues, int iRequiredValueCount)
		{
			if (alValues.Count != iRequiredValueCount)
			{
				string message = string.Format("Invalid parameter count. Function '" + this.GetFunction() + "' requires {0} parameter(s).", iRequiredValueCount);
				throw new ApplicationException(message);
			}
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x0004AEA8 File Offset: 0x000490A8
		protected void CheckParms(ArrayList alValues, int iMinReq, int iMaxReq)
		{
			if (iMinReq > -1 && iMinReq > alValues.Count)
			{
				string message = string.Format("Invalid parameter count. Function '" + this.GetFunction() + "' requires a minimum of {0} parameter(s).", iMinReq);
				throw new ApplicationException(message);
			}
			if (iMaxReq > -1 && iMaxReq < alValues.Count)
			{
				string message2 = string.Format("Invalid parameter count. Function '" + this.GetFunction() + "' is limited to a maximum of {0} parameter(s).", iMaxReq);
				throw new ApplicationException(message2);
			}
		}
	}

	// Token: 0x020002EF RID: 751
	private class CAdd : EqCompiler.COperator
	{
		// Token: 0x06001187 RID: 4487 RVA: 0x0004AF2C File Offset: 0x0004912C
		public CAdd()
		{
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x0004AF34 File Offset: 0x00049134
		public CAdd(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("+", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x0004AF58 File Offset: 0x00049158
		public override double GetValue()
		{
			return this.m_arg1.GetValue() + this.m_arg2.GetValue();
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x0004AF74 File Offset: 0x00049174
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "+";
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x0004AF88 File Offset: 0x00049188
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CAdd(arg1, arg2);
		}

		// Token: 0x04000C99 RID: 3225
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000C9A RID: 3226
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F0 RID: 752
	private class CSubtract : EqCompiler.COperator
	{
		// Token: 0x0600118C RID: 4492 RVA: 0x0004AF94 File Offset: 0x00049194
		public CSubtract()
		{
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x0004AF9C File Offset: 0x0004919C
		public CSubtract(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("-", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x0004AFC0 File Offset: 0x000491C0
		public override double GetValue()
		{
			return this.m_arg1.GetValue() - this.m_arg2.GetValue();
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x0004AFDC File Offset: 0x000491DC
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "-";
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0004AFF0 File Offset: 0x000491F0
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CSubtract(arg1, arg2);
		}

		// Token: 0x04000C9B RID: 3227
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000C9C RID: 3228
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F1 RID: 753
	private class CLessThan : EqCompiler.COperator
	{
		// Token: 0x06001191 RID: 4497 RVA: 0x0004AFFC File Offset: 0x000491FC
		public CLessThan()
		{
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x0004B004 File Offset: 0x00049204
		public CLessThan(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("<", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0004B028 File Offset: 0x00049228
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() < this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0004B064 File Offset: 0x00049264
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "<";
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0004B078 File Offset: 0x00049278
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CLessThan(arg1, arg2);
		}

		// Token: 0x04000C9D RID: 3229
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000C9E RID: 3230
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F2 RID: 754
	private class COr : EqCompiler.COperator
	{
		// Token: 0x06001196 RID: 4502 RVA: 0x0004B084 File Offset: 0x00049284
		public COr()
		{
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0004B08C File Offset: 0x0004928C
		public COr(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("||", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0004B0B0 File Offset: 0x000492B0
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() != 0.0 || this.m_arg2.GetValue() != 0.0)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0004B104 File Offset: 0x00049304
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "||";
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0004B118 File Offset: 0x00049318
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.COr(arg1, arg2);
		}

		// Token: 0x04000C9F RID: 3231
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CA0 RID: 3232
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F3 RID: 755
	private class CAnd : EqCompiler.COperator
	{
		// Token: 0x0600119B RID: 4507 RVA: 0x0004B124 File Offset: 0x00049324
		public CAnd()
		{
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0004B12C File Offset: 0x0004932C
		public CAnd(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("&&", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0004B150 File Offset: 0x00049350
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() != 0.0 && this.m_arg2.GetValue() != 0.0)
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0004B1A4 File Offset: 0x000493A4
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "&&";
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0004B1B8 File Offset: 0x000493B8
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CAnd(arg1, arg2);
		}

		// Token: 0x04000CA1 RID: 3233
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CA2 RID: 3234
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F4 RID: 756
	private class CEqual : EqCompiler.COperator
	{
		// Token: 0x060011A0 RID: 4512 RVA: 0x0004B1C4 File Offset: 0x000493C4
		public CEqual()
		{
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0004B1CC File Offset: 0x000493CC
		public CEqual(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("= or ==", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0004B1F0 File Offset: 0x000493F0
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() == this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0004B22C File Offset: 0x0004942C
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "=" || tkn.ToString() == "==";
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0004B264 File Offset: 0x00049464
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CEqual(arg1, arg2);
		}

		// Token: 0x04000CA3 RID: 3235
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CA4 RID: 3236
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F5 RID: 757
	private class CNotEqual : EqCompiler.COperator
	{
		// Token: 0x060011A5 RID: 4517 RVA: 0x0004B270 File Offset: 0x00049470
		public CNotEqual()
		{
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0004B278 File Offset: 0x00049478
		public CNotEqual(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("<> or !=", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0004B29C File Offset: 0x0004949C
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() != this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x060011A8 RID: 4520 RVA: 0x0004B2D8 File Offset: 0x000494D8
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "!=" || tkn.ToString() == "<>";
		}

		// Token: 0x060011A9 RID: 4521 RVA: 0x0004B310 File Offset: 0x00049510
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CNotEqual(arg1, arg2);
		}

		// Token: 0x04000CA5 RID: 3237
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CA6 RID: 3238
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F6 RID: 758
	private class CGreaterThan : EqCompiler.COperator
	{
		// Token: 0x060011AA RID: 4522 RVA: 0x0004B31C File Offset: 0x0004951C
		public CGreaterThan()
		{
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0004B324 File Offset: 0x00049524
		public CGreaterThan(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms(">", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0004B348 File Offset: 0x00049548
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() > this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0004B384 File Offset: 0x00049584
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == ">";
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0004B398 File Offset: 0x00049598
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CGreaterThan(arg1, arg2);
		}

		// Token: 0x04000CA7 RID: 3239
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CA8 RID: 3240
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F7 RID: 759
	private class CGreaterThanEq : EqCompiler.COperator
	{
		// Token: 0x060011AF RID: 4527 RVA: 0x0004B3A4 File Offset: 0x000495A4
		public CGreaterThanEq()
		{
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0004B3AC File Offset: 0x000495AC
		public CGreaterThanEq(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms(">=", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0004B3D0 File Offset: 0x000495D0
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() >= this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0004B40C File Offset: 0x0004960C
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == ">=";
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0004B420 File Offset: 0x00049620
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CGreaterThanEq(arg1, arg2);
		}

		// Token: 0x04000CA9 RID: 3241
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CAA RID: 3242
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F8 RID: 760
	private class CLessThanEq : EqCompiler.COperator
	{
		// Token: 0x060011B4 RID: 4532 RVA: 0x0004B42C File Offset: 0x0004962C
		public CLessThanEq()
		{
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0004B434 File Offset: 0x00049634
		public CLessThanEq(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("<=", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0004B458 File Offset: 0x00049658
		public override double GetValue()
		{
			if (this.m_arg1.GetValue() <= this.m_arg2.GetValue())
			{
				return 1.0;
			}
			return 0.0;
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0004B494 File Offset: 0x00049694
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "<=";
		}

		// Token: 0x060011B8 RID: 4536 RVA: 0x0004B4A8 File Offset: 0x000496A8
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CLessThanEq(arg1, arg2);
		}

		// Token: 0x04000CAB RID: 3243
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CAC RID: 3244
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002F9 RID: 761
	private class CMultiply : EqCompiler.COperator
	{
		// Token: 0x060011B9 RID: 4537 RVA: 0x0004B4B4 File Offset: 0x000496B4
		public CMultiply()
		{
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0004B4BC File Offset: 0x000496BC
		public CMultiply(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("*", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0004B4E0 File Offset: 0x000496E0
		public override double GetValue()
		{
			return this.m_arg1.GetValue() * this.m_arg2.GetValue();
		}

		// Token: 0x060011BC RID: 4540 RVA: 0x0004B4FC File Offset: 0x000496FC
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "*";
		}

		// Token: 0x060011BD RID: 4541 RVA: 0x0004B510 File Offset: 0x00049710
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CMultiply(arg1, arg2);
		}

		// Token: 0x04000CAD RID: 3245
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CAE RID: 3246
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002FA RID: 762
	private class CDivide : EqCompiler.COperator
	{
		// Token: 0x060011BE RID: 4542 RVA: 0x0004B51C File Offset: 0x0004971C
		public CDivide()
		{
		}

		// Token: 0x060011BF RID: 4543 RVA: 0x0004B524 File Offset: 0x00049724
		public CDivide(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("/", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011C0 RID: 4544 RVA: 0x0004B548 File Offset: 0x00049748
		public override double GetValue()
		{
			return this.m_arg1.GetValue() / this.m_arg2.GetValue();
		}

		// Token: 0x060011C1 RID: 4545 RVA: 0x0004B564 File Offset: 0x00049764
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "/";
		}

		// Token: 0x060011C2 RID: 4546 RVA: 0x0004B578 File Offset: 0x00049778
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CDivide(arg1, arg2);
		}

		// Token: 0x04000CAF RID: 3247
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CB0 RID: 3248
		private EqCompiler.CValue m_arg2;
	}

	// Token: 0x020002FB RID: 763
	private class CPower : EqCompiler.COperator
	{
		// Token: 0x060011C3 RID: 4547 RVA: 0x0004B584 File Offset: 0x00049784
		public CPower()
		{
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x0004B58C File Offset: 0x0004978C
		public CPower(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			base.CheckParms("^", arg1, arg2);
			this.m_arg1 = arg1;
			this.m_arg2 = arg2;
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0004B5B0 File Offset: 0x000497B0
		public override double GetValue()
		{
			return Math.Pow(this.m_arg1.GetValue(), this.m_arg2.GetValue());
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x0004B5D0 File Offset: 0x000497D0
		public override bool IsMatch(Parser.Token tkn)
		{
			return tkn.ToString() == "^";
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x0004B5E4 File Offset: 0x000497E4
		public override EqCompiler.COperator Factory(EqCompiler.CValue arg1, EqCompiler.CValue arg2)
		{
			return new EqCompiler.CPower(arg1, arg2);
		}

		// Token: 0x04000CB1 RID: 3249
		private EqCompiler.CValue m_arg1;

		// Token: 0x04000CB2 RID: 3250
		private EqCompiler.CValue m_arg2;
	}
}
