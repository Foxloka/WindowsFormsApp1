using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Repozitories
    {
        public static List<Tarif> Tarifs = new List<Tarif>() {
            new Tarif(){
            Name = "Базовый",
            Price_month = 3100,
            Count_vissits = 8},
            new Tarif()
            {
            Name = "Стандарный",
            Price_month = 4300,
            Count_vissits = 12,
            Price_group =2000,
            Price_pool=2000,
            Price_sauna=900
            },
            new Tarif()
            {
            Name = "Премиум",
            Price_month = 7100,
            Count_vissits = 20,
            Price_group =3000,
            Price_pool=1700,
            Price_sauna=700
            },

        };
        public static List<Tarif> Faforite_users_tarif = new List<Tarif>();

    }
}
