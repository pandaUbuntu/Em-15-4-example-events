using System;
using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities.RandomEvents
{
    public class CharacteristicUp : Event
    {
        int chance = 0;
        public CharacteristicUp() : base("Збільшення характеристики", EventType.Positive)
        {
            
        }

        public override void execute(Player player)
        {
            chance = CustomRandomizer.getRandomNumberInRange(1, 4);

            if (chance == 1)
                this.Description = "Проходячи мимо качалки ви зайшли туди на пару годин і ваша сила збільшилась на 1.";
            else if (chance == 2)
                this.Description = "Ви занадто довго чекали меню в кафе це збільшило вашу витривалість на 1.";
            else if (chance == 3)
                this.Description = "Обіграли шулера в карти, ваша спритність +1.";
            else
                this.Description = "В дорозі ви знайшли книгу та вечорами читали її. Інтелект +1.";

            if (chance == 1)
                player.addSTR(1);
            else if (chance == 2)
                player.addEND(1);
            else if (chance == 3)
                player.addAGL(1);
            else
                player.addINT(1);
        }

    }
}
