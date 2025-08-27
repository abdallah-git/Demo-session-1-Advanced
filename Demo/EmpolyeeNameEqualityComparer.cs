using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    internal class EmpolyeeNameEqualityComparer : IEqualityComparer<Empolyee>
    {



        //public bool Equals(Empolyee? x, Empolyee? y)
        //{
        //    return x?.Name == y?.Name;
        //}

        //public int GetHashCode([DisallowNull] Empolyee obj)
        //{
        //    return HashCode.Combine(obj.Name);
        //}
    }
}
