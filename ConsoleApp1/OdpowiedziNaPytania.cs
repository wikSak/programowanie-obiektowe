using ConsoleApp1.lab3;
using ConsoleApp1.Lab3;
using System.Reflection.Emit;
using System.Xml.Linq;

//LAB 3
//1.Które elementy klas pochodnych zostały odziedziczone, a które dodano?
//	- Odziedziczone z klasy Robot: wspólne właściwości(Nazwa, Energia, LiczbaAkcji) oraz metody(Doladuj, chroniona SprobujWykonacAkcje, a także bazowe wersje WykonajAkcje i WyswietlStan).
//	- Dodane w klasach pochodnych: specyficzne właściwości(np.ZapasWody w RobotGasniczy, ZasiegSkanera w RobotPoszukiwawczy, Ladownosc w RobotTransportowy), własne konstruktory oraz nadpisane (override) wersje metod WykonajAkcje() i WyswietlStan().
//2. Do czego służy base(...) w konstruktorze?
//Służy do wywołania konstruktora klasy bazowej (Robot) przed wykonaniem kodu konstruktora klasy pochodnej. Dzięki temu klasa bazowa sama inicjalizuje i waliduje wspólne pola (nazwę i energię początkową) w jednym miejscu.
//3. Dlaczego energia ma prywatny zapis (private set), mimo że korzystają z niej różne rodzaje robotów?
//Zapewnia to enkapsulację (hermetyzację) i spójność stanu. Dzięki temu żadna klasa pochodna ani kod z zewnątrz nie może przypadkowo ustawić ujemnej lub zbyt dużej wartości energii – wszelkie jej zmiany przechodzą wyłącznie przez kontrolowane metody klasy bazowej (Doladuj oraz SprobujWykonacAkcje).
//4. Dlaczego metoda SprobujWykonacAkcje() jest protected?
//Modyfikator protected sprawia, że metoda jest dostępna wewnątrz klasy Robot oraz we wszystkich jej klasach pochodnych (aby mogły bezpiecznie rozliczać koszt energii swoich akcji), ale pozostaje ukryta i niedostępna dla zewnętrznego kodu (np. w Program.cs).
//5. Czym różni się base.WyswietlStan() od wywołania metody na innym obiekcie?
//base.WyswietlStan() wywołuje bazową implementację metody dla tego samego, bieżącego obiektu (pozwalając rozszerzyć jej działanie bez powielania kodu), a nie tworzy ani nie odwołuje się do żadnego innego obiektu.
//6. Dlaczego tablica typu Robot[] może przechowywać roboty różnych klas pochodnych?
//Wynika to z relacji dziedziczenia („jest rodzajem”) oraz polimorfizmu – każdy RobotGasniczy, RobotPoszukiwawczy czy RobotTransportowy jest jednocześnie obiektem typu Robot, więc zmienna lub element tablicy typu bazowego może przechowywać referencję do dowolnej klasy po nim dziedziczącej.
//7. Co decyduje o wyborze wersji WykonajAkcje()?
//Decyduje o tym rzeczywisty typ obiektu w pamięci w trakcie działania programu (mechanizm virtual i override), a nie typ zmiennej (np. Robot), przez którą wywołujemy metodę.
//8. Dlaczego dodanie nowego rodzaju robota nie wymaga zmiany pętli sterującej zespołem?
//Ponieważ pętla operuje na wspólnym typie bazowym Robot i wywołuje ogólną metodę WykonajAkcje(), nie sprawdzając konkretnego typu obiektu (bez if, is czy GetType()) – polimorfizm automatycznie dopasowuje właściwą implementację dla każdego nowego robota.



//LAB 4

//1.Dlaczego można utworzyć List<Robot>, chociaż instrukcja new Robot(...) powoduje błąd kompilacji?
//List<Robot> tworzy jedynie pusty kontener (kolekcję) na referencje do obiektów typu Robot i klas po nim dziedziczących, a nie samą instancję klasy abstrakcyjnej. Klasa abstrakcyjna służy jako wspólny typ bazowy, natomiast tworzenie jej obiektów (new Robot(...)) jest zabronione, ponieważ nie ma ona pełnej implementacji (np. metody WykonajAkcje()).
//2. Dlaczego WykonajAkcje() jest metodą abstrakcyjną, a WyswietlStan() pozostaje metodą wirtualną?
//	- WykonajAkcje() jest metodą abstrakcyjną, ponieważ każdy typ robota ma inną specjalizację i wykonuje inne zadanie – nie ma jednej uniwersalnej akcji dla ogólnego robota, więc każda klasa pochodna musi narzucić własną realizację.
//	- WyswietlStan() jest metodą wirtualną, ponieważ posiada już gotową, domyślną implementację dla wspólnych danych (nazwy, energii, liczby akcji), ale pozwala klasom pochodnym ją nadpisać (override), jeśli chcą dopisać swoje specyficzne informacje (np. zapas wody czy zasięg skanera).
//3. Jakie operacje można wywołać na robocie gaśniczym przez zmienną typu Robot, a jakie przez IUzupelnialnyWoda?
//	- Przez zmienną typu Robot dostępne są wyłącznie składowe zdefiniowane w klasie bazowej Robot, czyli właściwości (Nazwa, Energia, LiczbaAkcji) oraz metody WykonajAkcje(), WyswietlStan() i Doladuj(...).
//	- Przez zmienną typu IUzupelnialnyWoda można wywołać wyłącznie metodę zadeklarowaną w tym interfejsie, czyli UzupelnijWode(int litry) (nie widać wtedy ani ZapasWody, ani metod klasy Robot).
//4. Dlaczego uzupełnienie wody przez listę serwisową zmienia stan robota widocznego także na liście zespołu?
//Ponieważ klasy w C# są typami referencyjnymi – obie listy (List<Robot> oraz List<IUzupelnialnyWoda>) przechowują referencje (adresy) wskazujące na dokładnie ten sam obiekt RobotGasniczy w pamięci. Zmiana właściwości obiektu przez jedną referencję jest od razu widoczna przez każdą inną.
//5. Co daje użycie List<Robot> w scenariuszu, w którym kolejny robot dołącza po trzeciej rundzie?
//List<Robot> jest kolekcją dynamiczną, dzięki czemu potrafi automatycznie powiększać swój rozmiar w trakcie działania programu za pomocą metody Add() (bez konieczności ręcznego tworzenia nowej, większej tablicy i kopiowania elementów, jak w zwykłej tablicy Robot[]).