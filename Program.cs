using System;

abstract class Demonio
{
    public abstract void Ataque_Magico();
     public abstract void Ataque_Fisico();
      public abstract void Ataque_Magatsuhi();
      public void Subir_Nivel()
    {
        Console.WriteLine("Toma este abalorio.");
    }
}

class BlackFrost : Demonio
{
    public override Ataque_Magico()
    {
        Console.WriteLine("Black Frost utilizo Ice Dracostrike");
    }
    public override Ataque_Fisico()
    {
        Console.WriteLine("Black Frost utilizo Blinding Strike.");
    }
    public override Ataque_Magatsuhi()
    {
        Console.WriteLine("Black Frost utilizo Frost Storm.");
    }
}

class Sati : Demonio
{
    public override Ataque_Magico()
    {
        Console.WriteLine("Sati utilizo Maragidyne");
    }
    public override Ataque_Fisico()
    {
        Console.WriteLine("Sati utilizo ataque norma");
    }
    public override Ataque_Magatsuhi()
    {
        Console.WriteLine("Sati utilizo Eternal Prayer.");
    }
}

class Program