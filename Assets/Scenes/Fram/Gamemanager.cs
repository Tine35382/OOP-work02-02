using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public List<Animal> farmAnimals ;


     void Start()
    {

        Debug.Log("**********Welcome to the Farn sim**********");

        Chicken c1 = new Chicken("Live",20,30);
        Cow cow1 = new Cow("Hit", 15, 25);

        farmAnimals.Add(c1);
        farmAnimals.Add(cow1);

        Debug.Log($"Total animals: {farmAnimals.Count}");

        foreach (Animal a in farmAnimals)
        {
            a.GetStatus();
        }

        foreach (Animal b in farmAnimals) 
        {
            b.MakeSound();
        }


        c1.Feed("corn", 5);
        cow1.Feed(10);

        c1.LayEgg();
        cow1.ProduceMilk();
    }

}

    

