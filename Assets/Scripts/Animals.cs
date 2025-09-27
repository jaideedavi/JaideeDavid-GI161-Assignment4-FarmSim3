using UnityEngine;

public enum FoodType
{
    Hay,  
    Grain, 
    Mixed,  
    RottenFood,  
    AnimalFood, 
}

public abstract class Animals : MonoBehaviour
{
    private string Name;

    public string name
    {
        get => Name;
        set
        {
            if (!string.IsNullOrEmpty(value)) Name = value;
            else Name = "Unnamed Cow";
        }
    }

    private int Hunger;

    public int hunger
    {
        get { return Hunger; }
        set { if (value >= 100) Hunger = 100; else if (value <= 0) Hunger = 0; else Hunger = value; }
    }
    private int Happiness;

    public int happiness
    {
        get { return Happiness; }
        set { if (value >= 100) Happiness = 100; else if (value <= 0) Happiness = 0; else Happiness = value; }
    }

    public FoodType FavoriteFood;

    public virtual void Init(string newName, int newHunger, int newHappiness)
    {
        name = newName;
        hunger = newHunger;
        happiness = newHappiness;
    }

    public virtual void AdjustHunger(int amount)
    {
        hunger += amount;
        if (hunger < 0) hunger = 0;
        if (hunger > 100) hunger = 100;
    }

    public virtual void AdjustHappiness(int amount)
    {
        happiness += amount;
        if (happiness < 0) happiness = 0;
        if (happiness > 100) happiness = 100;
    }

    public virtual void ShowStat()
    {
        Debug.Log($"{name} -> Hunger: {hunger} Happiness: {happiness} Prefered Food: {FavoriteFood}");
    }

    public virtual void Feed(int amount)
    {
        AdjustHunger(-amount);
        AdjustHappiness(+amount);
        Debug.Log($"{name} received {amount} of Food. Current Happiness {happiness} current Hunger {hunger}");
    }

    public virtual void Feed2(FoodType foodName, int amount)
    {
        if (foodName == FavoriteFood)
        {
            AdjustHunger(-amount);
            AdjustHappiness(+15);
            Debug.Log($"{Name} was fed {amount} of prefered food: {foodName}, Happiness increase 15 units Current Happiness {happiness}.");
        }
        else if (foodName == FoodType.RottenFood)
        {
            AdjustHunger(-amount);
            AdjustHappiness(-20);
            Debug.Log($"{Name} was fed {amount} of rotten food: {foodName}, Happiness increase 15 units Current Happiness {happiness}.");
        }
        else if (foodName == FoodType.AnimalFood)
        {
            AdjustHunger(-amount);
            AdjustHappiness(+5);
            Debug.Log($"{Name} was fed {amount} of normal food: {foodName}, Happiness increase 15 units Current Happiness {happiness}.");
        }
    }

    public abstract void MakeSound();
    

    public abstract string Produce();

}
