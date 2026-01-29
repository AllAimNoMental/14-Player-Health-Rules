using HealthPlayer1;
public class Program()
{
    static void Main()
    {
        HealthPlayer player = new HealthPlayer();

        player.TakeDamage(70);
        player.Heal(30);
        player.TakeDamage(200);

    }



}