using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Ksp1StreamDeck
{
	/// <summary>
	/// JSON minimal (KSP1 ne fournit pas Newtonsoft.Json): ecrit des dictionnaires et lit
	/// les commandes du protocole, qui sont des objets a plat (texte, nombre, booleen, null).
	/// </summary>
	public static class Json
	{
		public static string Write(object value)
		{
			var sb = new StringBuilder();
			Append(sb, value);
			return sb.ToString();
		}

		private static void Append(StringBuilder sb, object value)
		{
			switch (value)
			{
				case null: sb.Append("null"); break;
				case bool b: sb.Append(b ? "true" : "false"); break;
				case string s: AppendString(sb, s); break;
				case double d: sb.Append(double.IsNaN(d) || double.IsInfinity(d) ? "null" : d.ToString("R", CultureInfo.InvariantCulture)); break;
				case float f: Append(sb, (double)f); break;
				case int i: sb.Append(i.ToString(CultureInfo.InvariantCulture)); break;
				case IDictionary dict:
					sb.Append('{');
					bool first = true;
					foreach (DictionaryEntry e in dict)
					{
						if (!first) sb.Append(',');
						first = false;
						AppendString(sb, (string)e.Key);
						sb.Append(':');
						Append(sb, e.Value);
					}
					sb.Append('}');
					break;
				default: AppendString(sb, value.ToString()); break;
			}
		}

		private static void AppendString(StringBuilder sb, string s)
		{
			sb.Append('"');
			foreach (char c in s)
			{
				if (c == '"' || c == '\\') sb.Append('\\').Append(c);
				else if (c < ' ') sb.Append("\\u").Append(((int)c).ToString("x4"));
				else sb.Append(c);
			}
			sb.Append('"');
		}

		/// <summary>Lit un objet a plat. Leve FormatException si le texte n'en est pas un.</summary>
		public static Dictionary<string, object> ReadObject(string text)
		{
			int i = 0;
			var result = new Dictionary<string, object>();
			Expect(text, ref i, '{');
			if (Peek(text, ref i) == '}') return result;
			while (true)
			{
				string key = ReadString(text, ref i);
				Expect(text, ref i, ':');
				result[key] = ReadValue(text, ref i);
				char c = Peek(text, ref i);
				i++;
				if (c == '}') return result;
				if (c != ',') throw new FormatException("virgule attendue");
			}
		}

		private static char Peek(string t, ref int i)
		{
			while (i < t.Length && char.IsWhiteSpace(t[i])) i++;
			if (i >= t.Length) throw new FormatException("texte tronque");
			return t[i];
		}

		private static void Expect(string t, ref int i, char c)
		{
			if (Peek(t, ref i) != c) throw new FormatException("'" + c + "' attendu");
			i++;
		}

		private static string ReadString(string t, ref int i)
		{
			Expect(t, ref i, '"');
			var sb = new StringBuilder();
			while (i < t.Length)
			{
				char c = t[i++];
				if (c == '"') return sb.ToString();
				if (c != '\\') { sb.Append(c); continue; }
				if (i >= t.Length) break;
				char e = t[i++];
				if (e == 'n') sb.Append('\n');
				else if (e == 't') sb.Append('\t');
				else if (e == 'r') sb.Append('\r');
				else if (e == 'u' && i + 4 <= t.Length) { sb.Append((char)Convert.ToInt32(t.Substring(i, 4), 16)); i += 4; }
				else sb.Append(e);
			}
			throw new FormatException("chaine non terminee");
		}

		private static object ReadValue(string t, ref int i)
		{
			char c = Peek(t, ref i);
			if (c == '"') return ReadString(t, ref i);
			int start = i;
			while (i < t.Length && t[i] != ',' && t[i] != '}') i++;
			string word = t.Substring(start, i - start).Trim();
			if (word == "true") return true;
			if (word == "false") return false;
			if (word == "null") return null;
			return double.Parse(word, NumberStyles.Float, CultureInfo.InvariantCulture);
		}
	}
}
