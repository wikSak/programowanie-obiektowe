using ConsoleApp1;
using ConsoleApp1.lab3;
using ConsoleApp1.Lab3;
using ConsoleApp1.Lab4;
using System.Reflection.Emit;
////Task1 task1 = new Task1();
//////task1.Run();

////Task2 task2 = new Task2();

//////task2.RunTask2();

////Task3 task3 = new Task3();
//////task3.ShowNumbers();
////Task4 task4 = new Task4();
////task4.ShowNumbers();

//Licz pierwsza = new Licz(10);
//Licz druga = new Licz(20);
////pierwsza.Value = 10;
////druga.Value = 20;
////Console.WriteLine($"Wartosc pierwszego:{pierwsza.Value}");
////Console.WriteLine($"Wartosc drugiego:{druga.Value}");
//Console.WriteLine($"Wartosci poczatkowe:");
//pierwsza.WyswietlStan();
//druga.WyswietlStan();
//pierwsza.Dodaj(5);
//druga.Odejmij(3);
//Console.WriteLine("Po wykonaniu operacji:");
////Console.WriteLine($"Wynik pierwszego:{pierwsza.Value}");
////Console.WriteLine($"Wynik drugiego:{druga.Value}");
//pierwsza.WyswietlStan();
//druga.WyswietlStan();

//Osoba osoba_jeden = new Osoba();
//osoba_jeden.Imie = "wika";
//Console.WriteLine(osoba_jeden.Imie);

//Robot[] robots =
//{
//    new Robot("Robot 1", 30),
//    new Robot("Robot 2", 90),
//    new Robot("Robot 3", 100)
//};

//Console.WriteLine("Stan początkowy floty robotów: ");
//foreach (var item in robots)
//{
//    item.WyswietlStan();
//}

//robots[0].Doladuj(100);

//Console.WriteLine("Stan floty robotów: ");
//foreach (var item in robots)
//{
//    item.WyswietlStan();
//}

//robots[0].WykonajAkcje();

//Console.WriteLine("Stan floty robotów: ");
//foreach (var item in robots)
//{
//    item.WyswietlStan();
//}

RobotGasniczy robotGasniczy = new RobotGasniczy("Gasniczy", 60, 80);

robotGasniczy.WykonajAkcje();
robotGasniczy.WyswietlStan();

RobotPoszukiwawczy robotPoszukiwawczy = new RobotPoszukiwawczy("Poszukiwawczy", 80, 20);

robotPoszukiwawczy.WykonajAkcje();
RobotPatrolowy patrol = new RobotPatrolowy("Patrol", 30);
RobotGasniczy strazak = new RobotGasniczy("Strazak", 50, 20);
RobotPoszukiwawczy szukacz = new RobotPoszukiwawczy("Szukacz", 40, 100);
RobotTransportowy transport = new RobotTransportowy("Transportowiec", 60, 100);
Robot[] zespol =
{
    patrol,
    strazak,
    szukacz,
    transport
};

List<Robot> roboty = new List<Robot>();

roboty.Add(patrol);
roboty.Add(strazak);
roboty.Add(szukacz);
roboty.Add(transport);

Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");
foreach (var robot in roboty)
{
    robot.WyswietlStan();
}
//1
Console.WriteLine("\nWYKONANIE AKCJI ZESPOŁU");

foreach (var robot in roboty)
{
    robot.WykonajAkcje();
}
Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");

foreach (var robot in roboty)
{
    robot.WyswietlStan();
}
//2
Console.WriteLine("\nWYKONANIE AKCJI ZESPOŁU");

foreach (var robot in roboty)
{
    robot.WykonajAkcje();
}
Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");

foreach (var robot in roboty)
{
    robot.WyswietlStan();
}
//3
Console.WriteLine("\nWYKONANIE AKCJI ZESPOŁU");

foreach (var robot in roboty)
{
    try
    {
        robot.WykonajAkcje();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    
}
Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");

foreach (var robot in roboty)
{
        robot.WyswietlStan();
}
//dodanie robota do listy
roboty.Add(new RobotPatrolowy("Rezerwa", 10));

//4
Console.WriteLine("\nWYKONANIE AKCJI ZESPOŁU");

foreach (var robot in roboty)
{
    try
    {
        robot.WykonajAkcje();
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }

}
Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");

foreach (var robot in roboty)
{
    robot.WyswietlStan();
}

List<IUzupelnialnyWoda> woda = new List<IUzupelnialnyWoda>();
woda.Add(strazak);
ZbiornikWody zbiornik = new ZbiornikWody(20);
woda.Add(zbiornik);

foreach (var element in woda)
{
    element.UzupelnijWode(5);
}
strazak.WyswietlStan();
Console.WriteLine($"Zbiornik wody ma {zbiornik.ZapasWody} l zapasu wody.");


try
{
    strazak.UzupelnijWode(0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{strazak.Nazwa}: {ex.Message}");
}

try
{
    strazak.UzupelnijWode(21);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"{strazak.Nazwa}: {ex.Message}");
}

try
{
    zbiornik.UzupelnijWode(0);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Zbiornik: {ex.Message}");
}
try
{
    zbiornik.UzupelnijWode(21);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Zbiornik: {ex.Message}");
}

//woda.Add(partol);

//SPRAWDZENIE
//Console.WriteLine("\nWYKONANIE AKCJI ZESPOŁU");

//foreach (var robot in zespol)
//{
//    try
//    {
//        robot.WykonajAkcje();
//    }
//    catch (ArgumentException ex)
//    {
//        Console.WriteLine(ex.Message);
//    }

//}
//Console.WriteLine("\nSPRAWDZENIE STANU ZESPOŁU");

//foreach (var robot in zespol)
//{
//    robot.WyswietlStan();
//}

//foreach (var robot in zespol)
//{
//    try
//    {
//        robot.Doladuj(1000);
//    }
//    catch (ArgumentOutOfRangeException ex) {
//        Console.WriteLine(ex.Message);

//    }
//}

//Robot[] zespolBledny =
//{
//    new Robot(20, 30),
//    new RobotGasniczy("Strazak", 50,"20"),
//    new RobotPoszukiwawczy("Szukacz", 1.54, 100)
//};

//foreach (var robot in zespol)
//{
//    robot.Energia = 50;
//}
//PYTANIA
// LaB4
//1.Dlaczego można utworzyć List<Robot>, chociaż instrukcja new Robot(...) powoduje błąd kompilacji?
//List<Robot> tworzy jedynie pusty kontener (kolekcję) na referencje do obiektów typu Robot i klas po nim dziedziczących, a nie samą instancję klasy abstrakcyjnej. Klasa abstrakcyjna służy jako wspólny typ bazowy, natomiast tworzenie jej obiektów (new Robot(...)) jest zabronione, ponieważ nie ma ona pełnej implementacji (np. metody WykonajAkcje()).
//2. Dlaczego WykonajAkcje() jest metodą abstrakcyjną, a WyswietlStan() pozostaje metodą wirtualną?
//	• WykonajAkcje() jest metodą abstrakcyjną, ponieważ każdy typ robota ma inną specjalizację i wykonuje inne zadanie – nie ma jednej uniwersalnej akcji dla ogólnego robota, więc każda klasa pochodna musi narzucić własną realizację.
//	• WyswietlStan() jest metodą wirtualną, ponieważ posiada już gotową, domyślną implementację dla wspólnych danych (nazwy, energii, liczby akcji), ale pozwala klasom pochodnym ją nadpisać (override), jeśli chcą dopisać swoje specyficzne informacje (np. zapas wody czy zasięg skanera).
//3. Jakie operacje można wywołać na robocie gaśniczym przez zmienną typu Robot, a jakie przez IUzupelnialnyWoda?
//	• Przez zmienną typu Robot dostępne są wyłącznie składowe zdefiniowane w klasie bazowej Robot, czyli właściwości (Nazwa, Energia, LiczbaAkcji) oraz metody WykonajAkcje(), WyswietlStan() i Doladuj(...).
//	• Przez zmienną typu IUzupelnialnyWoda można wywołać wyłącznie metodę zadeklarowaną w tym interfejsie, czyli UzupelnijWode(int litry) (nie widać wtedy ani ZapasWody, ani metod klasy Robot).
//4. Dlaczego uzupełnienie wody przez listę serwisową zmienia stan robota widocznego także na liście zespołu?
//Ponieważ klasy w C# są typami referencyjnymi – obie listy (List<Robot> oraz List<IUzupelnialnyWoda>) przechowują referencje (adresy) wskazujące na dokładnie ten sam obiekt RobotGasniczy w pamięci. Zmiana właściwości obiektu przez jedną referencję jest od razu widoczna przez każdą inną.
//5. Co daje użycie List<Robot> w scenariuszu, w którym kolejny robot dołącza po trzeciej rundzie?
//List<Robot> jest kolekcją dynamiczną, dzięki czemu potrafi automatycznie powiększać swój rozmiar w trakcie działania programu za pomocą metody Add() (bez konieczności ręcznego tworzenia nowej, większej tablicy i kopiowania elementów, jak w zwykłej tablicy Robot[]).