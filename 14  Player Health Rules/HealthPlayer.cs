using System;
using System.Collections.Generic;
using System.Text;

namespace HealthPlayer1
{
    class HealthPlayer
    {
        private int health = 100;
        public int Health
        {
            get { return health; }
            set
            {
                if (value > 100)
                {
                    health = 100;
                }
                else if (value < 0)
                {
                    health = 0;
                }
                else
                {
                      health = value;
                }

            }
        }
        public void TakeDamage(int amount)
        {
            Console.WriteLine("Player takes damage");
            Health -= amount;
            Console.WriteLine("Health = " + Health);
        }
        public void Heal(int amount)
            
        {
            Console.WriteLine("Player take heal");
            Health += amount;   
            Console.WriteLine("Health = " + Health);    
        }
    }


}
