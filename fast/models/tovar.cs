using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fast.models
{
    public class tovar
    {
        public int id { get; set; }
        public string article { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public double count { get; set; }
        public double skidka { get; set; }

        public tovar (int id, string article, string name, string description, double count, double skidka)
        
        {
            this.id = id;
            this.article = article;
            this.name = name;
            this.description = description;
            this.count = count;
            this.skidka = skidka;
        }
    }
}
