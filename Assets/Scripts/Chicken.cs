using UnityEngine;
using System.Xml.Linq;


public class Chicken : Animals

{

    private int egg;
    public int eggProduced ;
    public int totalEggs = 0;

    public int Egg
    {
        get { return egg; }
        private set 
        { 
            if (value < 0)
            { 
                egg = 0;
            }

            else
            {
                egg = value;
            }
        }
    }

    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        FavoriteFood = FoodType.Grain;
        Egg = egg;
    }

    public override void AdjustHunger(int amount)
    {
        hunger += amount;
    }

    public override void AdjustHappiness(int amount)
    {
        happiness += amount;
    }

    public void ShowStat()
    {
        base.ShowStat();
    }

    public void Feed2(string foodName, int amount)
    {
        AdjustHunger(-amount);
        Debug.Log($"{name} received {amount} of {foodName}.");
    }

    public override void MakeSound()
    {
        Debug.Log($"{name} have made a sound CLUCK!!!!");
    }

    public void sleep()
    {
        AdjustHunger(7);
        AdjustHappiness(15);
        Debug.Log($"{name} has had a wonderful sleep, but felt a bit hungry ");
    }

    public override string Produce()
    {
        int eggsProduced = 0;

        if (happiness <= 50)
        {
            // ไม่ออกไข่ แต่ยังโชว์ยอดรวมทั้งหมด
            return $"{name} is too sad, no eggs produced. Total Eggs: {totalEggs}";
        }
        else if (happiness >= 51 && happiness <= 79)
        {
            eggsProduced = 2;
        }
        else // happiness >= 80
        {
            eggsProduced = 3;
        }

        // อัปเดตจำนวนไข่ทั้งหมด
        totalEggs += eggsProduced;

        return $"{name} laid {eggsProduced} eggs. Total Eggs: {totalEggs}";
    }

}
