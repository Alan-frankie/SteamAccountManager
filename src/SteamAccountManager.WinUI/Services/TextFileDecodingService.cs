using System;
using System.IO;
using System.Text;

namespace SteamAccountManager.WinUI.Services;

public static class TextFileDecodingService
{
	public static string Decode(byte[] bytes)
	{
		ArgumentNullException.ThrowIfNull(bytes, "bytes");
		if (bytes.Length == 0)
		{
			return string.Empty;
		}
		try
		{
			int num = 0;
			Encoding encoding;
			if (bytes.Length >= 4 && bytes[0] == byte.MaxValue && bytes[1] == 254 && bytes[2] == 0 && bytes[3] == 0)
			{
				encoding = new UTF32Encoding(bigEndian: false, byteOrderMark: true, throwOnInvalidCharacters: true);
				num = 4;
			}
			else if (bytes.Length >= 4 && bytes[0] == 0 && bytes[1] == 0 && bytes[2] == 254 && bytes[3] == byte.MaxValue)
			{
				encoding = new UTF32Encoding(bigEndian: true, byteOrderMark: true, throwOnInvalidCharacters: true);
				num = 4;
			}
			else if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191)
			{
				encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
				num = 3;
			}
			else if (bytes.Length >= 2 && bytes[0] == byte.MaxValue && bytes[1] == 254)
			{
				encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: true, throwOnInvalidBytes: true);
				num = 2;
			}
			else if (bytes.Length >= 2 && bytes[0] == 254 && bytes[1] == byte.MaxValue)
			{
				encoding = new UnicodeEncoding(bigEndian: true, byteOrderMark: true, throwOnInvalidBytes: true);
				num = 2;
			}
			else if (LooksLikeUtf16WithoutBom(bytes, bigEndian: false))
			{
				encoding = new UnicodeEncoding(bigEndian: false, byteOrderMark: false, throwOnInvalidBytes: true);
			}
			else if (LooksLikeUtf16WithoutBom(bytes, bigEndian: true))
			{
				encoding = new UnicodeEncoding(bigEndian: true, byteOrderMark: false, throwOnInvalidBytes: true);
			}
			else
			{
				try
				{
					return ValidateText(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes));
				}
				catch (DecoderFallbackException)
				{
					Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
					encoding = Encoding.GetEncoding(54936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
				}
			}
			return ValidateText(encoding.GetString(bytes, num, bytes.Length - num));
		}
		catch (DecoderFallbackException innerException)
		{
			throw new InvalidDataException("无法无损读取此文件。支持 UTF-8、带 BOM 的 UTF-16/32、可识别的无 BOM UTF-16 及 GB18030；请重新保存为 UTF-8 后导入。", innerException);
		}
	}

	private static string ValidateText(string text)
	{
		if (text.Contains('\0'))
		{
			throw new InvalidDataException("文件含空字符，可能为非文本或无法识别的编码；请重新保存为 UTF-8 后导入。");
		}
		return text.TrimStart('\ufeff');
	}

	private static bool LooksLikeUtf16WithoutBom(byte[] bytes, bool bigEndian)
	{
		if (bytes.Length < 4 || bytes.Length % 2 != 0)
		{
			return false;
		}
		int num = Math.Min(bytes.Length / 2, 4096);
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			int num4 = i * 2;
			if (bytes[num4 + ((!bigEndian) ? 1 : 0)] == 0)
			{
				num2++;
			}
			if (bytes[num4 + (bigEndian ? 1 : 0)] == 0)
			{
				num3++;
			}
		}
		int num5 = Math.Max(2, (int)Math.Ceiling((double)num * 0.55));
		if (num2 >= num5)
		{
			return num2 >= Math.Max(2, num3 * 4);
		}
		return false;
	}
}
