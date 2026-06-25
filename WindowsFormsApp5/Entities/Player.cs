using System;
using System.Windows.Forms;
using WindowsFormsApp5.Entities.Items;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities
{
    public class Player : Character
    {
        private int levelCup = 1000;
        private int experience = 0;

        private int strength = 20;
        private int endurance = 20;
        private int agility = 10;
        private int intelligence = 15;
        private int criticalChance = 0;

        private int Money = 350; //Щоб купити хочаб щось у магазині
        public ProgressBarValueHelper MP;

        public int STR { get => strength; }
        public int END { get => endurance; }
        public int AGL { get => agility; }
        public int INT { get => intelligence; }

        public void addSTR(int value) => strength += value;
        public void addEND(int value) => endurance += value;
        public void addAGL(int value) => agility += value;
        public void addINT(int value) => intelligence += value;


        public int LevelCup { get => levelCup; }
        public int Exp { get => experience; }

        public Weapon CurrentWeapon {  get; protected set; }
        public Armor CurrentArmor { get; protected set; }

        public Player(string name) : base(name, 1)
        {

            criticalChance = (int)Math.Ceiling(agility * 0.5);
            this.HP = new ProgressBarValueHelper(endurance * 10);
            this.MP = new ProgressBarValueHelper(intelligence * 5);

            this.CurrentWeapon = new Weapon("Дерев'яний меч", 10, 2);
            this.CurrentArmor = new Armor("Діряві штани", 1, 2);
        }

        public void setNewWeapon(Weapon newWeapon)
        {
            this.CurrentWeapon = newWeapon;
        }

        public void setNewArmor(Armor armor)
        {
            this.CurrentArmor = armor;
        }

        public Armor getArmor()
        {
            return CurrentArmor;
        }


        public Weapon getWeapon()
        {
            return CurrentWeapon;
        }


        public int getMoney()
        {
            return Money;
        }
        public void setMoney(int money)
        {
            this.Money = money;
        }

        public void addMoney(int money)
        {
            this.Money += money;
        }

        public void lossMoney(int money)
        {
            this.Money -= money;

            if (this.Money < 0)
                this.Money = 0;
        }

        public void addExp(int expValue)
        {
            this.experience += expValue;

            while (this.experience > this.levelCup)
            {
                this.experience -= this.levelCup;

                this.strength += 2;
                this.endurance += 2;
                this.agility += 1;
                this.intelligence += 1;

                this.level++;

                this.levelCup *= 2;

                MessageBox.Show("Level UP!", $"Ви отримали {this.level} рівень!");
            }
        }

    }
}
