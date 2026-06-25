using WindowsFormsApp5.Utils;

namespace WindowsFormsApp5.Entities.RandomEvents
{
    public class CharacteristicDown : Event
    {
        public CharacteristicDown() : base("Втрата характеристики", EventType.Negative)
        {

        }

        public override void execute(Player player)
        {
            int chance = CustomRandomizer.getRandomNumberInRange(1, 4);

            if (chance == 1)
                this.Description = "Ви довго були в подорожі, погано їли, погано спали і із-за цього ваша сила зменшилась на 1.";
            else if (chance == 2)
                this.Description = "Ви немовірно втомились ваша витривалість зменшилась на 1.";
            else if (chance == 3)
                this.Description = "Йшов не дивився під ноги, підвернув лапку, спритність -1.";
            else
                this.Description = "Бомбардіро крокодило скинув на вас кирпич +1 хромосома -1 інтелект.";

            if (chance == 1)
                player.addSTR(-1);
            else if (chance == 2)
                player.addEND(-1);
            else if (chance == 3)
                player.addAGL(-1);
            else
                player.addINT(-1);
        }

    }
}
