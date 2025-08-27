using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Demo
{
    internal class Empolyee : IEquatable<Empolyee> , IComparable<Empolyee>
    {
        //public int CompareTo(Empolyee? other)
        //{
        //    return this.Salary.CompareTo(other?.Salary);
        //}
        


        //public int Id { get; set; }
        //public string? Name { get; set; }
        //public decimal Salary { get; set; }

        //public Empolyee(int id, string? name, decimal salary)
        //{
        //    Id = id;
        //    Name = name;
        //    Salary = salary;
        //}

        //public static bool operator ==(Empolyee left, Empolyee right)

        //{
        //    //return (left.Id == right.Id) && (left.Name == right.Name) && (left.Salary == right.Salary);
        //    return left.Equals(right);
        //}
        //public static bool operator !=(Empolyee left, Empolyee right)

        //{
        //    //return (left.Id != right.Id)  (left.Name != right.Name)  (left.Salary != right.Salary);
        //    //return !left.Equals(right);
        //    return !(left == right);
        //}





        //public override bool Equals(object? obj)

        #region unsave way 
        //{
        //    Empolyee empolyee = (Empolyee?)obj;

        //    if (empolyee is not null)

        //    {
        //        return (this.Id == empolyee.Id) && (this.Name == empolyee.Name) && (this.Salary == empolyee.Salary);
        //    }
        //    else
        //        return false;
        //}

        #endregion

        #region safe way using is operator
        //if (obj is Empolyee empolyee)

        //{
        //    return (this.Id == empolyee.Id) && (this.Name == empolyee.Name) && (this.Salary == empolyee.Salary);

        //}
        //else
        //    return false;
        #endregion

        #region  safe way using As operator
        //   Empolyee? empolyee = obj as Empolyee;
        //if (empolyee is not null)

        //{
        //   return (this.Id == empolyee.Id) && (this.Name == empolyee.Name) && (this.Salary == empolyee.Salary);

        //   }
        //else 
        //    return false;
        #endregion









        //public bool Equals(Empolyee? e1)
        //{
        //    if (e1 is not null)
        //    {
        //        return (this.Id == empolyee.Id) && (this.Name == empolyee.Name) && (this.Salary == empolyee.Salary);

        //    }

        //}



        //public override int GetHashCode()
        //{
        //    // 10 , 1000 , 5 => 1015
        //    // 5 , 1000 , 10 => 1015
        //    //return Id.GetHashCode() +(Name?.GetHashCode() ?? 0) + Salary.GetHashCode();
        //    return HashCode.Combine(Id, Name, Salary);
        //}











    }

}

