namespace Tat.Boilerplate.SharedKernel;

using System.Collections.Generic;

public static class CollectionExtensions
{
    public static int CombineHashCode(this IEnumerable<object> source)
    {
        unchecked
        {
            const int initialHash = 2145390532;
            const int multiplier = 86028121;

            int hashCode = initialHash;
            foreach (object obj in source)
            {
                int hash = 0;
                if (obj != null)
                {
                    var stringValue = obj as string;
                    if (stringValue != null)
                    {
                        hash = stringValue.ToLowerInvariant().GetHashCode();
                    }
                    else
                    {
                        hash = obj.GetHashCode();
                    }
                }

                hashCode = (hashCode * multiplier) + hash;
            }

            return hashCode;
        }
    }
}
