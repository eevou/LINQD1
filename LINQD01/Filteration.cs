using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQD01
{
    class Filteration
    {
        public static List<Employee> FilterByDelgate(List<Employee> param, Func<Employee, bool> f1)
        {
           // var result = new List<Employee>();
            foreach (var item in param)
            {
                if (f1(item))

                {
                    //result.Add(item);
                    result.DefaultIfEmpty();
                }
            }
            return result;
        }

    }
}
