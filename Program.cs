namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "couteau", "AK47", "Bandages", "munitions" };
        int[] itemQuantities = { 1, 1, 7, 400 };
        int[] itemValues = { 100, 1500, 30, 1 };

        int totalItems = 0;
        int totalValue = 0;
        int mostExpensiveItemIndex = 0;

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + " - " + itemQuantities[i].ToString() + " exemplaire(s)" + " - " + itemValues[i].ToString() + " pièces d'or / exemplaire");
            totalItems += itemQuantities[i];
            totalValue += (itemValues[i]* itemQuantities[i]);

            if (itemValues[i] > itemValues[mostExpensiveItemIndex])
            {
                mostExpensiveItemIndex = i; 
            }
        }

        Console.WriteLine("\nnombre total d'éléments : " + totalItems);
        Console.WriteLine("\ntotal de l'inventaire : " + totalValue + " pièces d'or");
        Console.WriteLine("\nl'élément le plus cher est : " + itemNames[mostExpensiveItemIndex]);
        
        
    }
}

