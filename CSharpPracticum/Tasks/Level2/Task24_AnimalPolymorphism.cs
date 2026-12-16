using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 24: ООП: Animal → Dog/Cat/Bird.</summary>
public sealed class Task24_AnimalPolymorphism : TaskBase
{
    /// <inheritdoc />
    public override string Title => "ООП: Animal → Dog/Cat/Bird";
    /// <inheritdoc />
    public override string Description => "Наследование и полиморфизм животных.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        List<Animal> animals=new(){new Dog("Бобик"),new Cat("Мурка"),new Bird("Кеша")}; foreach(Animal animal in animals){Console.WriteLine(animal);animal.MakeSound();if(animal is Bird bird)bird.Fly();}
    }

    private abstract class Animal(string name){public string Name{get;}=name;public abstract void MakeSound();public override string ToString()=>$"Животное: {Name}";}
    private sealed class Dog(string n):Animal(n){public override void MakeSound()=>Console.WriteLine("Гав!");}
    private sealed class Cat(string n):Animal(n){public override void MakeSound()=>Console.WriteLine("Мяу!");}
    private sealed class Bird(string n):Animal(n){public override void MakeSound()=>Console.WriteLine("Чирик!");public void Fly()=>Console.WriteLine($"{Name} летит.");}
}
