using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _591Practice
{
    internal static class Extension
    {
        public static double Median<TSource>(this IEnumerable<TSource> source, Func<TSource, double> keySelector)
        {
            var data = source.OrderBy(keySelector).Select(keySelector);
            if (data.Count() % 2 == 0)
            {
                return data.ToList()[source.Count() / 2];
            }
            return data.ToList()[source.Count() / 2 + 1];
        }

        public static double Complementary<TSource>(this IEnumerable<TSource> source, Func<TSource, double> keySelector)
        {
            var data = source.OrderBy(keySelector).Select(keySelector);
            if (data.Count() % 2 == 0)
            {
                return data.ToList()[source.Count() / 2];
            }
            return data.ToList()[source.Count() / 2 + 1];
        }
    }
}
