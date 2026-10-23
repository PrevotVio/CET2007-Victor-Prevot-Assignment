using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Victor_Prevot_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Character[] team = new Character[3];
            team[0] = new ForceWielder(1, "Luke Skywalker", true, 100, 22, 8);
            team[1] = new BountyHunter(2, "Boba Fett", false, 90, 25, 6);
            team[2] = new Trooper(3, "Commander Rex", true, 120, 18, 12);

            for (int i = 0; i < team.Length; i++)
            {
                team[i].UseSpecialAbility(team[0]);
            }
            Console.ReadKey();
        }
    }
}
