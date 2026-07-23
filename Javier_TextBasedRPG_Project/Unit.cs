using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Javier_TextBasedRPG_Project
{
    internal class Unit
    {
        //the variables
        private int currentHp;
        private double rng;
        private int MaxHp;
        private int attackPower;
        private int healPower;
        private string unitName;
        private int defendPower;
        private Random random; //this will be like enemy attack

        //this will tell the players HP
        public int Hp { get { return currentHp; } }
        public string UnitName {  get { return unitName; } }

        public bool IsDead { get { return currentHp <= 0; } }

        public Unit(int maxHp, int attackPower, int healPower, int defendPower, string unitName)
        {
            this.MaxHp = maxHp;
            this.currentHp = maxHp;
            this.attackPower = attackPower;
            this.healPower = healPower;
            this.unitName = unitName;
            this.defendPower = defendPower;
            this.random = new Random();
        }

        public void Attack(Unit unitToAttack)
        {
            double rng = random.NextDouble();
            rng = rng / 2 + 0.75f;
            int randDamage = (int)(attackPower * rng);
            unitToAttack.TakeDamage(randDamage);
            Console.WriteLine(unitName + " attacks " + unitToAttack.unitName + " and deals " + randDamage + " damage!");
        }

        public void Defend(Unit unitToDefend)
        {
            double rng = random.NextDouble();
            rng = rng / 2 + 0.75f;
            int randDamage = (int)(attackPower * rng);
            //unitToDefend.TakeDamage(randDamage);
            Console.WriteLine(unitName + " Defends themself from " + unitToDefend.unitName + " and has taken" + randDamage+ " damage!");

        }
        public void TakeDamage(int damage)
        {
            currentHp -= damage;

            if(IsDead)
                Console.WriteLine(UnitName + " has been Defeated");
        }

        public void Heal()
        {
            double rng = random.NextDouble();
            rng = rng / 2 + 0.75f;
            int heal = (int)(rng);
            currentHp = heal + currentHp > MaxHp ? MaxHp : currentHp + heal;
            Console.WriteLine(UnitName + " heals"+ heal);
        }

        public void Run()
        {
            Console.WriteLine("Player FLEES from battle");
        }

        
    }
}
