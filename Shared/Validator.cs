using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public static class Validator
    {
        public static object ThrowIfNull(object obj, string name)
        {
            if(obj == null)
            {
                throw new ArgumentNullException($"Object: {name} is null");
            }

            return obj;
        }

        public static string ThrowIfNullOrWhitespace(string str, string name)
        {
            if (string.IsNullOrEmpty(str))
            {
                throw new ArgumentNullException($"String: {name} is null");
            }

            return str;
        }
    }
}
