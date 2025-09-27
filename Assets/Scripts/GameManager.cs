using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public Chicken chicken;
    public Cows cows;
    public Pig pig;
   
    public List<Animals> farmAnimals = new List<Animals> ();


    void Start()
    {
        chicken = Instantiate(chicken);
        chicken.Init("Chicky", 50, 50);
        farmAnimals.Add(chicken);

        cows = Instantiate(cows);
        cows.Init("Milkky", 50, 50);
        farmAnimals.Add(cows);

        pig = Instantiate(pig);
        pig.Init("Piggy", 50, 50);
        farmAnimals.Add(pig);


        Debug.Log($"There are {farmAnimals.Count} animals living in the Happy Farm =");

        // Show initial stats
        foreach (var animal in farmAnimals)
        {
            animal.ShowStat();
        }

        chicken.MakeSound();
        chicken.Feed(5);
        cows.MakeSound();
        cows.Feed(5);
        pig.MakeSound();
        pig.Feed(5);
        cows.Feed(10);
        chicken.Feed(10);
        chicken.Feed2(FoodType.Grain, 20);
        Debug.Log(chicken.Produce());
        chicken.Feed2(FoodType.RottenFood, 30);
        Debug.Log(chicken.Produce());
        chicken.Feed2(FoodType.RottenFood, 30);
        Debug.Log(chicken.Produce());
    }
}
