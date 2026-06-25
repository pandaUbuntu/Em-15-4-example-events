using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities.RandomEvents
{
    public class FindTreasure : Event
    {
        public FindTreasure() : base("Знайшли грошенят!", EventType.Positive)
        {
            
        }

        public override void execute(Player player)
        {
            int money = CustomRandomizer.getRandomNumberInRange(1, 200);
            this.Description = $"В пилу доріг ви знайшли невеличкий мішочок з монетами {money}.";

            player.addMoney(money);
        }
    }
}
