using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cow : Animal
{

    public float Milk { get; private set; }

    public Cow(string name, int hunger, int happiness, float milk)
    {
 
        Milk = milk;
    }

    public Cow(string name, int hunger, int happiness)
    {
        Init(name, hunger, happiness);
        Milk = 0f;
    }

    public override void MakeSound()
    {
        Debug.Log($" {Name}said || Moooo!!!!!!!!!");
    }

    public void ProduceMilk()
    {
        Milk += 1.5f;
            Debug.Log(Name + "produced milk || Total milk Is " + Milk );
    }

    public override void GetStatus()
    {
        Debug.Log($"{Name} --> Hunger: {Hunger} || Total Milk: {Milk} || happiness : {Happiness}");
    }

}
