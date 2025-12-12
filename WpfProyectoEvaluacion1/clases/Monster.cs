using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppTest.Models
{
    public class Monster
    {
        public int id { get; set; }
        public string name { get; set; }
        public string url { get; set; }
        public string cr { get; set; }
        public string type { get; set; }
        public string size { get; set; }
        public int ac { get; set; }
        public int hp { get; set; }
        public string speed { get; set; }
        public string align { get; set; }
        public bool legendary { get; set; }
        public string source { get; set; }
        public string str { get; set; }
        public string dex { get; set; }
        public string con { get; set; }
        public string intelligence { get; set; }
        public string wis { get; set; }
        public string cha { get; set; }
        //Constructor con autogeneración de ID
        public Monster(
            string name,
            string type,
            int hp,
            int ac,
            string url,
            string cr,
            string size,
            string speed,
            string align,
            bool legendary,
            string source,
            string str,
            string dex,
            string con,
            string intelligence,
            string wis,
            string cha)
        {
            // ID autogenerada
            this.id = 0;

            this.name = name;
            this.type = type;
            this.hp = hp;
            this.ac = ac;
            this.url = url;
            this.cr = cr;
            this.size = size;
            this.speed = speed;
            this.align = align;
            this.legendary = legendary;
            this.source = source;
            this.str = str;
            this.dex = dex;
            this.con = con;
            this.intelligence = intelligence;
            this.wis = wis;
            this.cha = cha;
        }
        public Monster(
           int id,
           string name,
           string type,
           int hp,
           int ac,
           string url,
           string cr,
           string size,
           string speed,
           string align,
           bool legendary,
           string source,
           string str,
           string dex,
           string con,
           string intelligence,
           string wis,
           string cha)
        {
            // ID autogenerada
            this.id = id;

            this.name = name;
            this.type = type;
            this.hp = hp;
            this.ac = ac;
            this.url = url;
            this.cr = cr;
            this.size = size;
            this.speed = speed;
            this.align = align;
            this.legendary = legendary;
            this.source = source;
            this.str = str;
            this.dex = dex;
            this.con = con;
            this.intelligence = intelligence;
            this.wis = wis;
            this.cha = cha;
        }
        public Monster() { }
    }

}
