using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ZsJZ_SM_Fortnite_project
{
    public partial class Form1 : Form
    {
        public static List<string> names = new List<string>()
        {
            "PlayerOne",
            "GamerX",
            "NoobMaster69",
            "EpicWarrior",
            "ShadowNinja",
            "DragonSlayer",
            "SniperElite",
            "StealthAssassin",
            "RocketRider",
            "BlazeFury"
        };
        private string name;
        public class Jatekos
        {
            public string Nev { get; set; }
            public int Szint { get; set; }
            public int Eletero { get; set; }
            public int Pajzs { get; set; }
            public int Kill { get; set; }
            public List<Weapon> Weapons { get; set; } = new List<Weapon>();
            public List<Item> Items { get; set; } = new List<Item>();

            public Jatekos(string nev, int szint, int eletero, int pajzs, int kill)
            {
                Nev = nev;
                Szint = szint;
                Eletero = eletero;
                Pajzs = pajzs;
                Kill = kill;
            }
            public class Weapon
            {
                public string Name { get; set; }
                public int MaxAmmo { get; set; }
                public int Ammo { get; set; }
                public string Icon { get; set; }
            }
            public Jatekos()
            {
            }

            public class Item
            {
                public string Name { get; set; }
                public string Icon { get; set; }

                public override string ToString()
                {
                    return Name;
                }
            }

            public override string ToString()
            {
                return $"Név: {Nev}, Szint: {Szint}, Életerő: {Eletero}, Pajzs: {Pajzs}, Kill: {Kill}";
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();
            label1.Text = "";
            var veletlenNevek = names.OrderBy(x => rnd.Next()).Take(8).ToList();

            // 1.jatekos adatai
            var p = new Jatekos()
            {
                Nev = veletlenNevek[0],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Medkit", Icon = "medkit_icon.png" },
                    new Jatekos.Item() { Name = "Shield Potion", Icon = "shield_potion_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label1.Text = p.Nev;
            label8.Text = p.Szint.ToString();
            label15.Text = p.Eletero.ToString();
            label22.Text = p.Pajzs.ToString();
            label29.Text = p.Kill.ToString();

            // 2.jatekos adatai
            var p2 = new Jatekos()
            {
                Nev = veletlenNevek[1],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Bandage", Icon = "bandage_icon.png" },
                    new Jatekos.Item() { Name = "Slurp Juice", Icon = "slurp_juice_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            }; 
            label2.Text = p2.Nev;
            label9.Text = p2.Szint.ToString();
            label16.Text = p2.Eletero.ToString();
            label23.Text = p2.Pajzs.ToString();
            label30.Text = p2.Kill.ToString();

            // 3.jatekos adatai
            var p3 = new Jatekos()
            {
                Nev = veletlenNevek[2],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Small Shield Potion", Icon = "small_shield_potion_icon.png" },
                    new Jatekos.Item() { Name = "Chug Jug", Icon = "chug_jug_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label3.Text = p3.Nev;
            label10.Text = p3.Szint.ToString();
            label17.Text = p3.Eletero.ToString();
            label24.Text = p3.Pajzs.ToString();
            label31.Text = p3.Kill.ToString();

            // 4.jatekos adatai
            var p4 = new Jatekos()
            {
                Nev = veletlenNevek[3],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "First Aid Kit", Icon = "first_aid_kit_icon.png" },
                    new Jatekos.Item() { Name = "Slurp Fish", Icon = "slurp_fish_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label4.Text = p4.Nev;
            label11.Text = p4.Szint.ToString();
            label18.Text = p4.Eletero.ToString();
            label25.Text = p4.Pajzs.ToString();
            label32.Text = p4.Kill.ToString();

            // 5.jatekos adatai
            var p5 = new Jatekos()
            {
                Nev = veletlenNevek[4],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Bandage Bazooka", Icon = "bandage_bazooka_icon.png" },
                    new Jatekos.Item() { Name = "Slurp Truck", Icon = "slurp_truck_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label5.Text = p5.Nev;
            label12.Text = p5.Szint.ToString();
            label19.Text = p5.Eletero.ToString();
            label26.Text = p5.Pajzs.ToString();
            label33.Text = p5.Kill.ToString();

            // 6.jatekos adatai
            var p6 = new Jatekos()
            {
                Nev = veletlenNevek[5],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Medkit", Icon = "medkit_icon.png" },
                    new Jatekos.Item() { Name = "Shield Potion", Icon = "shield_potion_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label6.Text = p6.Nev;
            label13.Text = p6.Szint.ToString();
            label20.Text = p6.Eletero.ToString();
            label27.Text = p6.Pajzs.ToString();
            label34.Text = p6.Kill.ToString();

            // 7.jatekos adatai
            var p7 = new Jatekos()
            {
                Nev = veletlenNevek[6],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Bandage", Icon = "bandage_icon.png" },
                    new Jatekos.Item() { Name = "Slurp Juice", Icon = "slurp_juice_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label7.Text = p7.Nev;
            label14.Text = p7.Szint.ToString();
            label21.Text = p7.Eletero.ToString();
            label28.Text = p7.Pajzs.ToString();
            label35.Text = p7.Kill.ToString();

            //8.jatekos adatai
            var p8 = new Jatekos()
            {
                Nev = veletlenNevek[7],
                Szint = rnd.Next(1, 201),
                Eletero = rnd.Next(1, 101),
                Pajzs = rnd.Next(0, 101),
                Items = new List<Jatekos.Item>()
                {
                    new Jatekos.Item() { Name = "Small Shield Potion", Icon = "small_shield_potion_icon.png" },
                    new Jatekos.Item() { Name = "Chug Jug", Icon = "chug_jug_icon.png" }
                },
                Kill = rnd.Next(0, 41)
            };
            label36.Text = p8.Nev;
            label37.Text = p8.Szint.ToString();
            label38.Text = p8.Eletero.ToString();
            label39.Text = p8.Pajzs.ToString();
            label40.Text = p8.Kill.ToString();

















            /*
            Console.WriteLine($"Player Name: {p.Nev}"); 




            foreach (var item in p.Items)
            {
                Console.WriteLine($"Item: {item.Name}");
            }

            Console.WriteLine(p.ToString());
            Console.WriteLine($"Player Name: {p.Nev}");
            foreach (var item in p.Items)
            {
                Console.WriteLine($"Item: {item.Name}");
            } Console.WriteLine();
            */
        }
    }
}
