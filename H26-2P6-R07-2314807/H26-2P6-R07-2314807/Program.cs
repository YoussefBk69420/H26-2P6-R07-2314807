


internal class Program
{
    private static void Main(string[] args)
    {
        int x = 10;
        int y = 20;

        x = y;
        x++;
        Console.WriteLine(x);
    }
}


//lignes exéctuée      effet                                                             valeur de x         valeur de y
// int x = 10          Création de la variable x et assignation de la valeur 10.         10                  --
// int y = 20          Création de la variable x et assignation de la valeur 20.         --                  20
// x = y               Permutation de la valeur de x par y. X devient Y.                 20                  20                           
// x++                 

//public class 


