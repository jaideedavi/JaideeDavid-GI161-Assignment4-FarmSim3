using UnityEngine;
using System.Xml.Linq;


public class Cows : Animals
{

    private float milk;

    public float Milk
    {
        get { return milk; }
        private set { milk = Mathf.Max(0f, value); }
    }

    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        FavoriteFood = FoodType.Hay;
        Milk = milk;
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
        Debug.Log($"{name} have made a sound MOOO!!!!!");
    }

    public void Moo()
    {
        AdjustHunger(-5);
        AdjustHappiness(+10);
        Debug.Log($"{name} Gave a loude MOO!!!| {happiness} ");
    }

    public override string Produce()
    {
        if (happiness > 70)
        {
            int totalMilk = happiness / 10;
            return $"{name} produced Total Milk: {totalMilk} liters.";
        }
        else
        {
            return $"{name} is not happy enough to produce milk.";
        }
    }
}
