using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPFJewery.classes
{
    internal class Helper
    {
        public const string ValidLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";
        private static readonly Random random = new Random();

        public static string RandomString(int length)
        {
            return string.Concat(
                Enumerable
                    .Range(0, length)
                    .Select(_ => ValidLetters[random.Next(ValidLetters.Length)])
            );
        }
    }
}
