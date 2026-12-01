using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200016B RID: 363
	public abstract class DefaultTlsClient : AbstractTlsClient
	{
		// Token: 0x06000747 RID: 1863 RVA: 0x000293B0 File Offset: 0x000275B0
		public DefaultTlsClient()
		{
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x000293B8 File Offset: 0x000275B8
		public override int[] GetCipherSuites()
		{
			return new int[]
			{
				49199,
				49191,
				49171,
				156,
				60,
				47
			};
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000293CC File Offset: 0x000275CC
		public override TlsKeyExchange GetKeyExchange()
		{
			int mSelectedCipherSuite = this.mSelectedCipherSuite;
			switch (mSelectedCipherSuite)
			{
			case 49266:
			case 49267:
			case 49286:
			case 49287:
			case 49324:
			case 49325:
			case 49326:
			case 49327:
				goto IL_42B;
			case 49268:
			case 49269:
			case 49288:
			case 49289:
				goto IL_419;
			case 49270:
			case 49271:
			case 49290:
			case 49291:
				goto IL_434;
			case 49272:
			case 49273:
			case 49292:
			case 49293:
				goto IL_422;
			case 49274:
			case 49275:
			case 49308:
			case 49309:
			case 49312:
			case 49313:
				goto IL_43D;
			case 49276:
			case 49277:
			case 49310:
			case 49311:
			case 49314:
			case 49315:
				goto IL_411;
			case 49278:
			case 49279:
				goto IL_400;
			case 49280:
			case 49281:
				goto IL_409;
			case 49282:
			case 49283:
				break;
			default:
				switch (mSelectedCipherSuite)
				{
				case 49153:
				case 49154:
				case 49155:
				case 49156:
				case 49157:
				case 49189:
				case 49190:
				case 49197:
				case 49198:
					goto IL_419;
				case 49158:
				case 49159:
				case 49160:
				case 49161:
				case 49162:
				case 49187:
				case 49188:
				case 49195:
				case 49196:
					goto IL_42B;
				case 49163:
				case 49164:
				case 49165:
				case 49166:
				case 49167:
				case 49193:
				case 49194:
				case 49201:
				case 49202:
					goto IL_422;
				case 49168:
				case 49169:
				case 49170:
				case 49171:
				case 49172:
				case 49191:
				case 49192:
				case 49199:
				case 49200:
					goto IL_434;
				default:
					switch (mSelectedCipherSuite)
					{
					case 132:
					case 150:
					case 156:
					case 157:
						goto IL_43D;
					case 133:
					case 151:
					case 164:
					case 165:
						break;
					case 134:
					case 152:
					case 160:
					case 161:
						goto IL_400;
					case 135:
					case 153:
					case 162:
					case 163:
						goto IL_409;
					case 136:
					case 154:
					case 158:
					case 159:
						goto IL_411;
					default:
						switch (mSelectedCipherSuite)
						{
						case 47:
						case 53:
						case 59:
						case 60:
						case 61:
						case 65:
							goto IL_43D;
						case 48:
						case 54:
						case 62:
						case 66:
							break;
						case 49:
						case 55:
						case 63:
						case 67:
							goto IL_400;
						case 50:
						case 56:
						case 64:
						case 68:
							goto IL_409;
						case 51:
						case 57:
						case 69:
							goto IL_411;
						default:
							switch (mSelectedCipherSuite)
							{
							case 58384:
							case 58385:
								goto IL_43D;
							case 58386:
							case 58387:
								goto IL_434;
							case 58388:
							case 58389:
								goto IL_42B;
							default:
								switch (mSelectedCipherSuite)
								{
								case 186:
								case 192:
									goto IL_43D;
								case 187:
								case 193:
									break;
								case 188:
								case 194:
									goto IL_400;
								case 189:
								case 195:
									goto IL_409;
								case 190:
								case 196:
									goto IL_411;
								default:
									switch (mSelectedCipherSuite)
									{
									case 1:
									case 2:
									case 4:
									case 5:
									case 10:
										goto IL_43D;
									default:
										switch (mSelectedCipherSuite)
										{
										case 103:
										case 107:
											goto IL_411;
										case 104:
											break;
										case 105:
											goto IL_400;
										case 106:
											goto IL_409;
										default:
											switch (mSelectedCipherSuite)
											{
											case 13:
												break;
											default:
												switch (mSelectedCipherSuite)
												{
												case 19:
													goto IL_409;
												default:
													switch (mSelectedCipherSuite)
													{
													case 52243:
														goto IL_434;
													case 52244:
														goto IL_42B;
													case 52245:
														goto IL_411;
													default:
														throw new TlsFatalAlert(80);
													}
													break;
												case 22:
													goto IL_411;
												}
												break;
											case 16:
												goto IL_400;
											}
											break;
										}
										break;
									}
									break;
								}
								break;
							case 58398:
							case 58399:
								goto IL_411;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			return this.CreateDHKeyExchange(7);
			IL_400:
			return this.CreateDHKeyExchange(9);
			IL_409:
			return this.CreateDheKeyExchange(3);
			IL_411:
			return this.CreateDheKeyExchange(5);
			IL_419:
			return this.CreateECDHKeyExchange(16);
			IL_422:
			return this.CreateECDHKeyExchange(18);
			IL_42B:
			return this.CreateECDheKeyExchange(17);
			IL_434:
			return this.CreateECDheKeyExchange(19);
			IL_43D:
			return this.CreateRsaKeyExchange();
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00029824 File Offset: 0x00027A24
		public override TlsCipher GetCipher()
		{
			int mSelectedCipherSuite = this.mSelectedCipherSuite;
			switch (mSelectedCipherSuite)
			{
			case 49266:
			case 49268:
			case 49270:
			case 49272:
				break;
			case 49267:
			case 49269:
			case 49271:
			case 49273:
				return this.mCipherFactory.CreateCipher(this.mContext, 13, 4);
			case 49274:
			case 49276:
			case 49278:
			case 49280:
			case 49282:
			case 49286:
			case 49288:
			case 49290:
			case 49292:
				return this.mCipherFactory.CreateCipher(this.mContext, 19, 0);
			case 49275:
			case 49277:
			case 49279:
			case 49281:
			case 49283:
			case 49287:
			case 49289:
			case 49291:
			case 49293:
				return this.mCipherFactory.CreateCipher(this.mContext, 20, 0);
			default:
				switch (mSelectedCipherSuite)
				{
				case 49153:
				case 49158:
				case 49163:
				case 49168:
					goto IL_5C2;
				case 49154:
				case 49159:
				case 49164:
				case 49169:
					goto IL_5FE;
				case 49155:
				case 49160:
				case 49165:
				case 49170:
					break;
				case 49156:
				case 49161:
				case 49166:
				case 49171:
					goto IL_421;
				case 49157:
				case 49162:
				case 49167:
				case 49172:
					goto IL_488;
				default:
					switch (mSelectedCipherSuite)
					{
					case 132:
					case 133:
					case 134:
					case 135:
					case 136:
						return this.mCipherFactory.CreateCipher(this.mContext, 13, 2);
					default:
						switch (mSelectedCipherSuite)
						{
						case 47:
						case 48:
						case 49:
						case 50:
						case 51:
							goto IL_421;
						default:
							switch (mSelectedCipherSuite)
							{
							case 58384:
							case 58386:
							case 58388:
							case 58398:
								return this.mCipherFactory.CreateCipher(this.mContext, 100, 2);
							case 58385:
							case 58387:
							case 58389:
							case 58399:
								return this.mCipherFactory.CreateCipher(this.mContext, 101, 2);
							default:
								switch (mSelectedCipherSuite)
								{
								case 186:
								case 187:
								case 188:
								case 189:
								case 190:
									goto IL_51B;
								default:
									switch (mSelectedCipherSuite)
									{
									case 1:
										return this.mCipherFactory.CreateCipher(this.mContext, 0, 1);
									case 2:
										goto IL_5C2;
									default:
										switch (mSelectedCipherSuite)
										{
										case 103:
											goto IL_435;
										case 104:
										case 105:
										case 106:
										case 107:
											break;
										default:
											switch (mSelectedCipherSuite)
											{
											case 13:
											case 16:
												goto IL_3F8;
											default:
												switch (mSelectedCipherSuite)
												{
												case 19:
												case 22:
													goto IL_3F8;
												default:
													switch (mSelectedCipherSuite)
													{
													case 52243:
													case 52244:
													case 52245:
														return this.mCipherFactory.CreateCipher(this.mContext, 102, 0);
													default:
														throw new TlsFatalAlert(80);
													}
													break;
												}
												break;
											}
											break;
										}
										break;
									case 4:
										return this.mCipherFactory.CreateCipher(this.mContext, 2, 1);
									case 5:
										goto IL_5FE;
									case 10:
										goto IL_3F8;
									}
									break;
								case 192:
								case 193:
								case 194:
								case 195:
								case 196:
									return this.mCipherFactory.CreateCipher(this.mContext, 13, 3);
								}
								break;
							}
							break;
						case 53:
						case 54:
						case 55:
						case 56:
						case 57:
							goto IL_488;
						case 59:
							return this.mCipherFactory.CreateCipher(this.mContext, 0, 3);
						case 60:
						case 62:
						case 63:
						case 64:
							goto IL_435;
						case 61:
							break;
						case 65:
						case 66:
						case 67:
						case 68:
						case 69:
							return this.mCipherFactory.CreateCipher(this.mContext, 12, 2);
						}
						return this.mCipherFactory.CreateCipher(this.mContext, 9, 3);
					case 150:
					case 151:
					case 152:
					case 153:
					case 154:
						return this.mCipherFactory.CreateCipher(this.mContext, 14, 2);
					case 156:
					case 158:
					case 160:
					case 162:
					case 164:
						goto IL_473;
					case 157:
					case 159:
					case 161:
					case 163:
					case 165:
						goto IL_4F1;
					}
					break;
				case 49187:
				case 49189:
				case 49191:
				case 49193:
					goto IL_435;
				case 49188:
				case 49190:
				case 49192:
				case 49194:
					return this.mCipherFactory.CreateCipher(this.mContext, 9, 4);
				case 49195:
				case 49197:
				case 49199:
				case 49201:
					goto IL_473;
				case 49196:
				case 49198:
				case 49200:
				case 49202:
					goto IL_4F1;
				}
				IL_3F8:
				return this.mCipherFactory.CreateCipher(this.mContext, 7, 2);
				IL_421:
				return this.mCipherFactory.CreateCipher(this.mContext, 8, 2);
				IL_435:
				return this.mCipherFactory.CreateCipher(this.mContext, 8, 3);
				IL_473:
				return this.mCipherFactory.CreateCipher(this.mContext, 10, 0);
				IL_488:
				return this.mCipherFactory.CreateCipher(this.mContext, 9, 2);
				IL_4F1:
				return this.mCipherFactory.CreateCipher(this.mContext, 11, 0);
				IL_5C2:
				return this.mCipherFactory.CreateCipher(this.mContext, 0, 2);
				IL_5FE:
				return this.mCipherFactory.CreateCipher(this.mContext, 2, 2);
			case 49308:
			case 49310:
			case 49324:
				return this.mCipherFactory.CreateCipher(this.mContext, 15, 0);
			case 49309:
			case 49311:
			case 49325:
				return this.mCipherFactory.CreateCipher(this.mContext, 17, 0);
			case 49312:
			case 49314:
			case 49326:
				return this.mCipherFactory.CreateCipher(this.mContext, 16, 0);
			case 49313:
			case 49315:
			case 49327:
				return this.mCipherFactory.CreateCipher(this.mContext, 18, 0);
			}
			IL_51B:
			return this.mCipherFactory.CreateCipher(this.mContext, 12, 3);
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x00029E74 File Offset: 0x00028074
		protected virtual TlsKeyExchange CreateDHKeyExchange(int keyExchange)
		{
			return new TlsDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, null);
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x00029E84 File Offset: 0x00028084
		protected virtual TlsKeyExchange CreateDheKeyExchange(int keyExchange)
		{
			return new TlsDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, null);
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00029E94 File Offset: 0x00028094
		protected virtual TlsKeyExchange CreateECDHKeyExchange(int keyExchange)
		{
			return new TlsECDHKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00029EB4 File Offset: 0x000280B4
		protected virtual TlsKeyExchange CreateECDheKeyExchange(int keyExchange)
		{
			return new TlsECDheKeyExchange(keyExchange, this.mSupportedSignatureAlgorithms, this.mNamedCurves, this.mClientECPointFormats, this.mServerECPointFormats);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00029ED4 File Offset: 0x000280D4
		protected virtual TlsKeyExchange CreateRsaKeyExchange()
		{
			return new TlsRsaKeyExchange(this.mSupportedSignatureAlgorithms);
		}
	}
}
