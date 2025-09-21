using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chicken : Animal
{

    public int Eggs { get; private set; }

    public Chicken(string name, int hunger, int happiness)
    {
        Init(name, hunger, happiness);
        Eggs = 0; 
    }

    public override void MakeSound()
    {
        Debug.Log($" {Name}said ||  Cluck!!!!!!!");
    }
    public void Sleep()
    {
        Debug.Log(Name + " slept and feels happy ");
        AdjustHappiness(10);
        AdjustHunger(2);
    }
    public void LayEgg()
    {
        Eggs++;
        Debug.Log($"{Name} laid an egg!|| egg = {Eggs}");

    }

    public override void GetStatus()
    {
        Debug.Log($"{Name} -> Hunger: {Hunger}, Happiness: {Happiness}, Eggs: {Eggs}");
    }
}

