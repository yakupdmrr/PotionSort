using System.Collections.Generic;

namespace PotionSort.Utils
{
    public static class ExtensionMethods
    {
        /// <summary>
        /// Stack'in en üstündeki elemanı silmeden döndürür. Boşsa default döner.
        /// </summary>
        public static T PeekOrDefault<T>(this Stack<T> stack)
        {
            return stack.Count > 0 ? stack.Peek() : default;
        }

        /// <summary>
        /// Listenin son elemanını döndürür. Boşsa default döner.
        /// </summary>
        public static T LastOrDefault<T>(this List<T> list)
        {
            return list.Count > 0 ? list[list.Count - 1] : default;
        }

        /// <summary>
        /// Listenin son elemanını siler ve döndürür.
        /// </summary>
        public static T PopLast<T>(this List<T> list)
        {
            if (list.Count == 0) return default;
            int lastIndex = list.Count - 1;
            T item = list[lastIndex];
            list.RemoveAt(lastIndex);
            return item;
        }
    }
}
