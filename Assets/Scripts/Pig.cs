using UnityEngine;

public class Pig : Animals
{
    public override void Init(string newName, int newHunger, int newHappiness)
    {
        base.Init(newName, newHunger, newHappiness);
        FavoriteFood = FoodType.Mixed;
    }


    public override void ShowStat()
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
        Debug.Log($"{name} have made a sound OINK OINK!!!!!");
    }

    public override string Produce()
    {
        if (happiness < 50)
        {
            return $"{name} is too unhappy to produce anything.";
        }
        else
        {
            return $"{name} produced 2 kg of manure.";
        }
    }
}
