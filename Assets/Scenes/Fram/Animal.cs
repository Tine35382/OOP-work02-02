using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class  Animal : MonoBehaviour
{
    public string Name { get; private set; }
    public int Hunger { get; private set; }

    public int Happiness { get ; private set ; }

    public void Init(string name, int hunger, int happiness)
    {
        Name = name;
        Hunger = hunger;
        Happiness = happiness;
    }

    public void AdjustHunger(int amount) 
    {

        Hunger = Mathf.Clamp(Hunger + amount, 0, 50);

    }

    public void AdjustHappiness(int amount)
    {
        Happiness = Mathf.Clamp(Happiness + amount, 0, 50);
    }

    public virtual void MakeSound()
    {
        
    }

    public void Feed(int amount)
    {
        Debug.Log($"{Name} got food {amount}");
        AdjustHunger(-amount);
    }

    public void Feed(string food, int amount)  
    {
        Debug.Log($"{Name} got {amount} of {food}");
        AdjustHunger(-amount);
    }

    public virtual void GetStatus()
    {
        Debug.Log($"{Name} --> Hunger: {Hunger}|| Happiness: {Happiness}");
    }
}


