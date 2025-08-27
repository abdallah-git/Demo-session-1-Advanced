using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class Helper <T> where T : IEquatable<T>, IComparable<T>  , new()
    {



        #region example01
        //public static void SWAP(ref T x, ref T y)
        //{
        //    T temp = x;
        //    x = y;
        //    y = temp;

        //}
        // passing parameter value type by Ref 
        //public static void SWAP(ref object x,ref object y) 
        //{
        //    object temp = x;
        //    x = y;
        //    y = temp;

        //}

        //public static void SWAP(ref decimal x, ref decimal y)
        //{
        //    decimal temp = x;
        //    x = y;
        //    y = temp;

        //}

        //public static void SWAP(ref Point x, ref Point y)
        //{
        //    Point temp = x;
        //    x = y;
        //    y = temp;

        //}
        #endregion




        #region linearsearch 
        //public static int LinearSearch(T[] arr, T value,  IEqualityComparer<T> comparer)
        //{
        //    // &&=> False 
        //    //& => False
        //    if (arr?.Length > 0 && value is not null)

        //    {
        //        for (int i = 0; i < arr.Length; i++)
        //        {
        //            //if (arr[i] == value)
        //            //if (arr[i]?.Equals(value)??false)
        //            if (value.Equals(arr[i]))
        //                return i;
        //        }

        //    }
        //    return -1;

        //}
        #endregion

        //public static void BubbleSort(T[] array)

        //{
        //    if (array is null) return;
        //    for (int i = 0; i < array.Length; i++)
        //    {
        //        for (int j = 0; j < array.Length - 1; j++)
        //        {
        //            //if (array[j] > array[j + 1])
        //            if (array[j].CompareTo(array[j + 1]) > 0)
        //                Helper<T>.swap (ref array[j], ref array[j + 1]);
        //        }
        //    }
















        }
}
