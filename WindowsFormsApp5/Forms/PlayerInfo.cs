using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WindowsFormsApp5.Entities;
using WindowsFormsApp5.Entities.RandomEvents;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Forms
{
    public partial class PlayerInfo : Form
    {
        Player player;
        List<Event> events = new List<Event>();
        public PlayerInfo()
        {
            InitializeComponent();
            player = new Player("Денис");
            this.label2.Text = player.CurrentWeapon.getName();
            this.label3.Text = player.CurrentArmor.getName();
            this.label1.Text = player.getName();
            updateLabels();

            events.Add(new CharacteristicUp());
            events.Add(new CharacteristicDown());
            events.Add(new Robber());
            events.Add(new FindTreasure());
            events.Add(new ReadBook());

        }

        private void updateLabels()
        {
            this.labelSTR.Text = player.STR.ToString();
            this.labelEND.Text = player.END.ToString();
            this.labelAGL.Text = player.AGL.ToString();
            this.labelINT.Text = player.INT.ToString();

            this.labelLvl.Text = player.getLevel().ToString();
            this.labelLevelCup.Text = player.LevelCup.ToString();
            this.labelExp.Text = player.Exp.ToString();

            this.labelMoney.Text = player.getMoney().ToString();
        }

        public void updateWeaponNameLabel()
        {
            this.label2.Text = player.CurrentWeapon.getName();
        }

        public void updateArmorNameLabel()
        {
            this.label3.Text = player.CurrentArmor.getName();
        }


        private void button2_Click(object sender, EventArgs e)
        {
           
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int percent = CustomRandomizer.getRandomNumberInRange(1, 100);

            if (percent <= 15)
            {
                this.labelEventDesc.Text = "Нічого не сталось!";
            } 
            else if (percent <= 55)
            {
                Event randomEvent = events[CustomRandomizer.getRandomNumber(events.Count)];
                randomEvent.execute(player);
                this.labelEventDesc.Text = randomEvent.Name + " \n\n \t" + randomEvent.Description;
            } 
            else if (percent <= 85)
            {
                this.labelEventDesc.Text = "ВИ потрапили у бій! Ваш противник Зелений гоблін!";
            } 
            else
            {
                Shop shopForm = new Shop("Якейсь повідомлення!", this, player);
                this.Visible = false;

                shopForm.Show();
            }

            updateLabels();
        }
    }
}
