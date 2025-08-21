using System;

public class Dog
{
    string name;
    string breed;
    int age;
    public Dog(string name, string breed, int age)
    {
        this.name = name;
        this.breed = breed;
        this.age = age;
    }
    public override string ToString()
    {
        return "My name is  " + name + "breed is " + age;
    }
}