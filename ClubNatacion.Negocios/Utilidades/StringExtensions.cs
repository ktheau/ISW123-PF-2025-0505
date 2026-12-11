using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubNatacion.Negocios.Utilidades
{

    public static class StringExtensions
    {
        public static string ToTitleCaseCustom(this string str)
        {
            if (string.IsNullOrEmpty(str)) return str;
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(str.ToLower());
        }

        public static string Recortar(this string str, int maxLength)
        {
            if (string.IsNullOrEmpty(str)) return str;
            if (str.Length <= maxLength) return str;
            return str.Substring(0, maxLength) + "...";
        }
    }
}

