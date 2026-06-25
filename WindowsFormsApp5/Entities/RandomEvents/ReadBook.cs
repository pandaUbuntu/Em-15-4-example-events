using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities.RandomEvents
{
    internal class ReadBook : Event
    {
        public ReadBook() : base("Ви знайшли книгу!", EventType.Positive)
        {

        }

        public override void execute(Player player)
        {
            int exp = CustomRandomizer.getRandomNumberInRange(1, 500);
            this.Description = $"Ви прочитали знайдену книгу і вона принесла вам {exp} досвіду.";
            player.addExp(exp);

            if (CustomRandomizer.getRandomNumberInRange(1, 2) == 1)
            {
                this.Description += " А також підвищила ваш інтелект.";
                player.addINT(1);
            }
        }
    }
}
