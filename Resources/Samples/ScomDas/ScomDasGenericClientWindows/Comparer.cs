using System;
using System.Collections;
using System.Collections.Generic;

namespace ScomDasGenericClient
{
    /// <summary>
    /// A generic sorter, inheriting from IComparer, 
    /// intended to allow for the sorting of
    /// strongly-typed collections on any named public property
    /// which implements IComparable
    /// </summary>
    //[Serializable]
    public class Comparer : IComparer
    {
        string m_SortPropertyName;
        SortDirection m_SortDirection;

        /// <summary>
        /// Initializes an instance of the <see cref="Collections.Comparer"/> class.
        /// </summary>
        /// <param name="sortPropertyName">Property Name to sort on.</param>
        public Comparer(string sortPropertyName)
        {
            this.m_SortPropertyName = sortPropertyName;
            this.m_SortDirection = SortDirection.ASC;
            // default to ascending order
        }
        /// <summary>
        /// Initializes an instance of the <see cref="Collections.Comparer"/> class.
        /// </summary>
        /// <param name="sortPropertyName">Property Name to sort on.</param>
        /// <param name="sortDirection">Direction to sort.</param>
        public Comparer(string sortPropertyName, SortDirection sortDirection)
        {
            this.m_SortPropertyName = sortPropertyName;
            this.m_SortDirection = sortDirection;
        }

        /// <summary>
        /// Compare two objects.
        /// </summary>
        /// <param name="x">First object to compare.</param>
        /// <param name="y">Second object to compare.</param>
        /// <returns></returns>
        public int Compare(object x, object y)
        {
            // Get the values of the relevant property on the
            //  x and y objects

            object valueOfX = x.GetType().GetProperty(m_SortPropertyName).GetValue(x, null);
            object valueOfY = y.GetType().GetProperty(m_SortPropertyName).GetValue(y, null);

            IComparable comp = valueOfY as IComparable;

            // Flip the value from whatever it was to the opposite.
            return Flip(comp.CompareTo(valueOfX));
        }

        private int Flip(int i)
        {

            return (i * (int)m_SortDirection);

        }
    }

   

    /// <summary>
    /// Enumerator to indicate whether to sort in ascending or descending order
    /// </summary>
    public enum SortDirection
    {
        /// <remarks />
        ASC = -1,
        /// <remarks />
        DESC = 1
    }



    // Sample Source: http://support.microsoft.com/kb/320727

    public class valueComparer : IComparable
    {
        // Beginning of nested classes.

        // Nested class to do ascending sort on year property.
        private class sortNumAscendingHelper : IComparer
        {
            int IComparer.Compare(object a, object b)
            {
                valueComparer c1 = (valueComparer)a;
                valueComparer c2 = (valueComparer)b;

                if (c1.num > c2.num)
                    return 1;

                if (c1.num < c2.num)
                    return -1;

                else
                    return 0;
            }
        }

        // Nested class to do descending sort on year property.
        private class sortNumDescendingHelper : IComparer
        {
            int IComparer.Compare(object a, object b)
            {
                valueComparer c1 = (valueComparer)a;
                valueComparer c2 = (valueComparer)b;

                if (c1.num < c2.num)
                    return 1;

                if (c1.num > c2.num)
                    return -1;

                else
                    return 0;
            }
        }

        // Nested class to do descending sort on make property.
        private class sortCharaDescendingHelper : IComparer
        {
            int IComparer.Compare(object a, object b)
            {
                valueComparer c1 = (valueComparer)a;
                valueComparer c2 = (valueComparer)b;
                return String.Compare(c2.chara, c1.chara);
            }
        }

        // End of nested classes.

        private int num;
        private string chara;

        public valueComparer(string Chara, int Num)
        {
            chara = Chara;
            num = Num;
        }

        public int Num
        {
            get { return num; }
            set { num = value; }
        }

        public string Chara
        {
            get { return chara; }
            set { chara = value; }
        }

        // Implement IComparable CompareTo to provide default sort order.
        int IComparable.CompareTo(object obj)
        {
            valueComparer c = (valueComparer)obj;
            return String.Compare(this.chara, c.chara);
        }

        // Method to return IComparer object for sort helper.
        public static IComparer sortNumAscending()
        {
            return (IComparer)new sortNumAscendingHelper();
        }

        // Method to return IComparer object for sort helper.
        public static IComparer sortNumDescending()
        {
            return (IComparer)new sortNumDescendingHelper();
        }

        // Method to return IComparer object for sort helper.
        public static IComparer sortCharaDescending()
        {
            return (IComparer)new sortCharaDescendingHelper();
        }

    }









}
