using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities.RandomEvents
{
    internal class Robber : Event
    {
        public Robber() : base("Вас пограбували!", EventType.Negative)
        {

        }

        public override void execute(Player player)
        {
            
            this.Description = $"Поки ви спали ваші гроші тю-тю.";

            player.setMoney(0);
        }
    }
}
