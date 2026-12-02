using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Tarif
    {
     public int Price_month{ get; set; }
     public int Count_vissits{ get; set; }
     public int? Price_group{ get; set; }
     public int? Price_pool{ get; set; }
     public int? Price_sauna{ get; set; }
        public int Full_price
        {
            get
            {
                int sum = 0;
                sum += Price_group ?? 0;
                sum += Price_pool ?? 0;
                sum += Price_sauna ?? 0;
                sum += Price_month;
                return sum;
            }
        }
        public string Name { get; set; }
    }
}
