using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace MiniJSON
{
    public static class Json
    {
        public static object Deserialize(string json)
        {
            if (json == null) return null;
            return Parser.Parse(json);
        }

        sealed class Parser : IDisposable
        {
            const string WORD_BREAK = "{}[],:\"";

            public static bool IsWordBreak(char c)
            {
                return Char.IsWhiteSpace(c) || WORD_BREAK.IndexOf(c) != -1;
            }

            StringReader json;

            Parser(string jsonString)
            {
                json = new StringReader(jsonString);
            }

            public static object Parse(string jsonString)
            {
                using (var instance = new Parser(jsonString))
                {
                    return instance.ParseValue();
                }
            }

            public void Dispose()
            {
                json.Dispose();
                json = null;
            }

            enum TOKEN
            {
                NONE, CURLY_OPEN, CURLY_CLOSE, SQUARED_OPEN, SQUARED_CLOSE,
                COLON, COMMA, STRING, NUMBER, TRUE, FALSE, NULL
            }

            Dictionary<string, object> ParseObject()
            {
                Dictionary<string, object> table = new Dictionary<string, object>();

                json.Read();

                while (true)
                {
                    TOKEN nextToken = NextToken;

                    if (nextToken == TOKEN.NONE) return null;
                    if (nextToken == TOKEN.CURLY_CLOSE) return table;

                    string name = ParseString();

                    if (NextToken != TOKEN.COLON) return null;
                    json.Read();

                    table[name] = ParseValue();
                }
            }

            List<object> ParseArray()
            {
                List<object> array = new List<object>();

                json.Read();

                var parsing = true;
                while (parsing)
                {
                    TOKEN nextToken = NextToken;

                    if (nextToken == TOKEN.NONE) return null;
                    if (nextToken == TOKEN.SQUARED_CLOSE) break;

                    object value = ParseValue();
                    array.Add(value);
                }

                return array;
            }

            object ParseValue()
            {
                TOKEN nextToken = NextToken;

                switch (nextToken)
                {
                    case TOKEN.STRING: return ParseString();
                    case TOKEN.NUMBER: return ParseNumber();
                    case TOKEN.CURLY_OPEN: return ParseObject();
                    case TOKEN.SQUARED_OPEN: return ParseArray();
                    case TOKEN.TRUE: return true;
                    case TOKEN.FALSE: return false;
                    case TOKEN.NULL: return null;
                    default: return null;
                }
            }

            string ParseString()
            {
                StringBuilder s = new StringBuilder();
                json.Read();

                while (true)
                {
                    if (json.Peek() == -1) break;

                    char c = NextChar;
                    if (c == '"') break;

                    s.Append(c);
                }

                return s.ToString();
            }

            object ParseNumber()
            {
                string number = NextWord;

                if (number.IndexOf('.') == -1)
                    return long.Parse(number);

                return double.Parse(number);
            }

            void EatWhitespace()
            {
                while (Char.IsWhiteSpace(PeekChar)) json.Read();
            }

            char PeekChar { get { return Convert.ToChar(json.Peek()); } }

            char NextChar { get { return Convert.ToChar(json.Read()); } }

            string NextWord
            {
                get
                {
                    StringBuilder word = new StringBuilder();
                    while (!IsWordBreak(PeekChar))
                        word.Append(NextChar);
                    return word.ToString();
                }
            }

            TOKEN NextToken
            {
                get
                {
                    EatWhitespace();

                    if (json.Peek() == -1) return TOKEN.NONE;

                    char c = PeekChar;

                    switch (c)
                    {
                        case '{': return TOKEN.CURLY_OPEN;
                        case '}': json.Read(); return TOKEN.CURLY_CLOSE;
                        case '[': return TOKEN.SQUARED_OPEN;
                        case ']': json.Read(); return TOKEN.SQUARED_CLOSE;
                        case ',': json.Read(); return TOKEN.COMMA;
                        case '"': return TOKEN.STRING;
                        case ':': return TOKEN.COLON;
                        case '0':
                        case '1':
                        case '2':
                        case '3':
                        case '4':
                        case '5':
                        case '6':
                        case '7':
                        case '8':
                        case '9':
                        case '-': return TOKEN.NUMBER;
                    }

                    string word = NextWord;

                    switch (word)
                    {
                        case "false": return TOKEN.FALSE;
                        case "true": return TOKEN.TRUE;
                        case "null": return TOKEN.NULL;
                    }

                    return TOKEN.NONE;
                }
            }
        }
    }
}
