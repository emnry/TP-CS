using CoursSupDeVinci;

#region importCSV

const String path = "../../../CoursSupDeVinci_C#.csv";

Dictionary<int, Person> persons = new Dictionary<int, Person>();

var lignes = File.ReadAllLines(path);

for (int i = 1; i < lignes.Length; i++)
{
    String line = lignes[i];
    Person person = new Person();

    person.Lastname = line.Split(',')[1];
    person.Firstname = line.Split(',')[2];
    person.Birthdate = ConvertToDateTime(line.Split(',')[3]);
    person.Size = Int32.Parse(line.Split(',')[5]);

    List<String> details = line.Split(',')[4].Split(';').ToList();

    person.AdressDetails = new Detail(details[0], int.Parse(details[1]), details[2]);

    persons.Add(int.Parse(line.Split(',')[0]), person);
}

#endregion
#region input

// Person person1 = new Person();
// Person person2 = new Person();
//
// Console.WriteLine("Quelle est le nom de P1 ?");
// person1.Lastname = Console.ReadLine();
// Console.WriteLine("Quelle est le nom de P2 ?");
// person2.Lastname = Console.ReadLine();
//
// Console.WriteLine("Quelle est le prénom de P1 ?");
// person1.Firstname = Console.ReadLine();
// Console.WriteLine("Quelle est le prénom de P2 ?");
// person2.Firstname = Console.ReadLine();
//
// Console.WriteLine("Quelle est votre Date de Naissance de P1 (au format JJ/MM/YYYY) ?");
// String birthDate1 = Console.ReadLine();
// Console.WriteLine("Quelle est votre Date de Naissance P2 (au format JJ/MM/YYYY) ?");
// String birthDate2 = Console.ReadLine();
//
// Console.WriteLine("Quelle est l'adresse de P1 (au format rue,codePostal,Ville) ?");
// String address1 = Console.ReadLine();
// Console.WriteLine("Quelle est l'adresse de P2 (au format rue,codePostal,Ville) ?");
// String address2 = Console.ReadLine();
//
// List<String> listAdress = address1.Split(",").ToList();
// List<String> listAdress2 = address2.Split(",").ToList();
//
// person1.AdressDetails = new Detail(listAdress[0], Int32.Parse(listAdress[1]), listAdress[2]);
// person2.AdressDetails = new Detail(listAdress2[0], Int32.Parse(listAdress2[1]), listAdress2[2]);

#endregion
#region aboveAverageSize

double tailleMoyenne = persons.Average(person => person.Value.Size);
double tailleMoyenneMetre = Math.Floor(tailleMoyenne) / 100;

Dictionary<int, Person> tallerPersons = persons.Where(person => person.Value.Size > tailleMoyenne)
    .ToDictionary(person => person.Key, person => person.Value);

//Console.WriteLine($"Il y a {tallerPersons.Count.ToString()} personnes qui sont plus grandes que la moyenne " + $"de la classe qui est de {tailleMoyenneMetre} mètre");

#endregion
#region classDisplay

// foreach (KeyValuePair<int, Person> person in persons)
// {
// Console.WriteLine($"Bonjour {person.Value.Firstname} {person.Value.Lastname},");
// Console.WriteLine($"tu as {person.Value.getYearsOld().ToString()} ans et tu habites au {person.Value.AdressDetails.Street}" +
//                   $" {person.Value.AdressDetails.ZipCode.ToString()} {person.Value.AdressDetails.City}.");

// }

#endregion
#region whoIsOlder

// if (person1.getYearsOld() > person2.getYearsOld())
// {
//     Console.WriteLine($"{person1.Firstname} {person1.Lastname} est plus agé(e) que {person2.Firstname} {person2.Lastname} de {(person1.getYearsOld() - person2.getYearsOld()).ToString()} an(s)");
// }
// else if (person1.getYearsOld() < person2.getYearsOld())
// {
//     Console.WriteLine($"{person2.Firstname} {person2.Lastname} est plus agé(e) que {person1.Firstname} {person1.Lastname} de {(person2.getYearsOld() - person1.getYearsOld()).ToString()} an(s)");
// }
// else
// {
//     Console.WriteLine($"{person1.Firstname} {person1.Lastname} a le même age que {person2.Firstname} {person2.Lastname}");
// }

#endregion
#region dateTime

DateTime ConvertToDateTime(String date)
{
    if (DateTime.TryParse(date, out DateTime birthdate))
    {
        return birthdate;
    }
    else
    {
        Console.WriteLine($"La date de P1 est mal renseignée");
        return DateTime.Now;
    }
}

#endregion
#region classInput

// string name = "";
// string school = "";
// string level = "";
//
// while (name == "")
// {
//     Console.WriteLine("Enter a class name:");
//     name = Console.ReadLine();
// }
//
// while (school == "")
// {
//     Console.WriteLine("Enter a class school:");
//     school = Console.ReadLine();
// }
//
// while (level == "")
// {
//     Console.WriteLine("Enter a class level:");
//     level = Console.ReadLine();
// }
//
//
// Class classe1 = new Class(persons, level, school, level);

#endregion

#region Ex4

// Création de la classe
Class classe = new Class(persons, "B2", "SDV", "2");

// Calcul de la taille moyenne
double tailleMoy = classe.Eleves.Average(person => person.Value.Size);

// Création de la liste des personnes plus grandes que la moyenne, sur Nantes et ordonnées en décroissant
Dictionary<int, Person> tallerPers = classe.Eleves
    .Where(person => person.Value.Size > tailleMoy)
    .Where(person => person.Value.AdressDetails.City == "Nantes")
    .OrderByDescending(person => person.Value.Size)
    .ToDictionary(person => person.Key, person => person.Value);

// Parcourt de la liste des plus grandes personnes de la classes habitant à Nantes
foreach (KeyValuePair<int, Person> personne in tallerPers)
{
    // Affichage du prénom et de la taille
    double taille = personne.Value.Size / 100.0;
    Console.WriteLine($"{personne.Value.Firstname} - {taille}");
}

#endregion