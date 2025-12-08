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
using System.IO;

namespace ZsJZ_SM_Fortnite_project
{
    public partial class Form1 : Form
    {
        private List<Control> eredetiOldal = new List<Control>();
        public int x = 10;
        public int y = 50;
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
            foreach (Control c in this.Controls)
                eredetiOldal.Add(c);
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
                    new Jatekos.Item() { Name = "Boogiebomb", Icon = "boogiebomb.png" },
                    new Jatekos.Item() { Name = "Bush", Icon = "bush.png" }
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

        private void ShowPlayerItems(string playerName)
        {
            this.Controls.Clear();

            // Reset x és y pozíciók minden alkalommal
            x = 10;
            y = 50;

            Label lbl = new Label();
            lbl.ForeColor = Color.White;
            lbl.Text = $"{playerName} cuccai:";
            lbl.Location = new Point(10, 10);
            lbl.AutoSize = true;
            lbl.Font = new Font("Arial", 12, FontStyle.Bold);
            this.Controls.Add(lbl);

            string[] gunKepek = Directory.GetFiles(Application.StartupPath, "*_gun.png");
            string[] itemKepek = Directory.GetFiles(Application.StartupPath, "*_item.png");
            /*
            if (gunKepek.Length < 5)
            {
                MessageBox.Show("Nincs elég fegyver kép (_gun.png)!");
                VisszaAzEredetiOldalra();
                return;
            }

            if (itemKepek.Length < 8)
            {
                MessageBox.Show("Nincs elég item kép (_item.png)!");
                VisszaAzEredetiOldalra();
                return;
            }
            */
            Random rnd = new Random();

            var kivalasztottGunok = gunKepek.OrderBy(x => rnd.Next()).Take(5).ToList();
            var kivalasztottItemek = itemKepek.OrderBy(x => rnd.Next()).Take(8).ToList();

            // Gun-ok (fegyverek) - első sor
            foreach (var gun in kivalasztottGunok)
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(100, 100);
                pic.Location = new Point(x, y);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Image = LoadImageSafe(gun);

                this.Controls.Add(pic);
                x += 110;
            }

            // Item-ek - új sor
            x = 10; // Reset x pozíció a második sorhoz
            y = 170; // Új Y pozíció a második sorhoz

            foreach (var item in kivalasztottItemek)
            {
                PictureBox pic = new PictureBox();
                pic.Size = new Size(100, 100);
                pic.Location = new Point(x, y);
                pic.SizeMode = PictureBoxSizeMode.StretchImage;
                pic.Image = LoadImageSafe(item);

                this.Controls.Add(pic);
                x += 110;
            }

            Button btnVissza = new Button();
            btnVissza.Text = "Vissza";
            btnVissza.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVissza.Size = new Size(120, 40);
            btnVissza.Location = new Point(10, 300);
            btnVissza.Click += BtnVissza_Click;

            this.Controls.Add(btnVissza);
        }


        private void label1_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label1.Text);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label2.Text);
        }

        private void label3_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label3.Text);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label4.Text);
        }

        private void label5_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label5.Text);
        }

        private void label6_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label6.Text);
        }

        private void label7_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label7.Text);
        }

        private void label36_Click(object sender, EventArgs e)
        {
            ShowPlayerItems(label36.Text);
        }


        private Image LoadImageSafe(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            using (var ms = new MemoryStream())
            {
                fs.CopyTo(ms);
                return Image.FromStream(ms);
            }
        }
        private void BtnVissza_Click(object sender, EventArgs e)
        {
            this.Controls.Clear();

            
            foreach (Control c in eredetiOldal)
            {
                this.Controls.Add(c);
            }
        }

    }
}