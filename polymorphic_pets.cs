using System;
using System.Collections.Generic;

// Base class
class Pet
{
    public string mName { get; set; }

    public Pet(string pName)
    {
        mName = pName;
    }

    // Virtual method allows child classes to override behaviour
    public virtual void Talk()
    {
        Console.WriteLine($"Hi. I'm {mName}! ");
    }
}

// Child class Puppy
class Puppy : Pet
{
    public Puppy(string pName) : base(pName) { }

    // Override Talk method
    public override void Talk()
    {
	base.Talk();
        Console.WriteLine($"Woof, woof!");
    }
}

// Child class Kitten
class Kitten : Pet
{
    public Kitten(string pName) : base(pName) { }

    // Override Talk method
    public override void Talk()
    {
	base.Talk();
        Console.WriteLine($"Meow, meow!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create a list of pets
	Pet [] crew = new Pet[8];
        crew[0] = new Puppy("Fido");
        crew[1] = new Kitten("Trix");
        crew[2] = new Kitten("Tammy");
        crew[3] = new Puppy("Rex");
        crew[4] = new Kitten("Jinx");
        crew[5] = new Puppy("Spot");
        crew[6] = new Puppy("Skye");
        crew[7] = new Kitten("Beau");

        // Polymorphism in action: we call Talk on the base type reference
        foreach (Pet pal in crew)
        {
            pal.Talk();
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
