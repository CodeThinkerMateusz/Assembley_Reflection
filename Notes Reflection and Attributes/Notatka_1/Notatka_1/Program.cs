using System;
using System.Reflection;

// ============================================================================
// PRZYGOTOWANIE KLAS, INTERFEJSÓW I ATRYBUTÓW DO TESTÓW
// ============================================================================

[AttributeUsage(AttributeTargets.All)]
public class OpisAttribute : Attribute
{
    public string Tekst { get; }
    public OpisAttribute(string tekst) => Tekst = tekst;
}

public interface IWalczacy { void Walcz(); }
public interface IMagiczny { void RzucCzar(); }

[Opis("Główna klasa reprezentująca bohatera w grze")]
public class Bohater : IWalczacy, IMagiczny
{
    [Opis("Imię postaci widoczne nad głową")]
    public string Imie { get; set; }

    public int Poziom { get; set; }

    // Zwykłe pole (nie właściwość, bo nie ma { get; set; })
    public int PunktyZycia;

    // Konstruktor bezparametrowy
    public Bohater()
    {
        Imie = "Bezimienny";
        Poziom = 1;
        PunktyZycia = 100;
    }

    // Konstruktor z parametrami
    public Bohater(string imie, int poziom)
    {
        Imie = imie;
        Poziom = poziom;
        PunktyZycia = poziom * 100;
    }

    [Opis("Metoda wykonująca podstawowy atak")]
    public void Walcz() => Console.WriteLine($"{Imie} atakuje!");

    public void RzucCzar() => Console.WriteLine($"{Imie} rzuca kulę ognia!");

    // Metoda generyczna (przyjmuje dowolny typ T)
    public void UzyjPrzedmiotu<T>(T przedmiot)
    {
        Console.WriteLine($"{Imie} używa: {przedmiot} (Typ: {typeof(T).Name})");
    }
}

// ============================================================================
// GŁÓWNY PROGRAM - NOTATKA ZE WSZYSTKICH 6 OPERACJI REFLEKSJI
// ============================================================================

public class Program
{
    public static void Main()
    {
        // Obiekt testowy, na którym będziemy pracować
        Bohater mojBohater = new Bohater("Geralt", 5);

        // WERSJA EDUKACYJNA: Znamy klasę Bohater w trakcie pisania kodu:
        Type typ = typeof(Bohater);

        // WERSJA Z ŻYCIA (gdy dostajesz nieznany 'object' z zewnątrz):
        // object nieznanyObiekt = mojBohater;
        // Type typ = nieznanyObiekt.GetType(); // <-- pytamy obiekt w locie, czym jest


        // --------------------------------------------------------------------
        // 1. ODCZYTANIE LISTY WSZYSTKICH WŁAŚCIWOŚCI DLA DANEGO TYPU
        // --------------------------------------------------------------------
        Console.WriteLine("=== 1. LISTA WŁAŚCIWOŚCI (GetProperties) ===");

        // Pobiera tylko publiczne właściwości z { get; set; } (ignoruje zwykłe pola jak PunktyZycia)
        PropertyInfo[] wlasciwosci = typ.GetProperties();

        foreach (PropertyInfo prop in wlasciwosci)
        {
            Console.WriteLine($"- Nazwa: {prop.Name}, Typ: {prop.PropertyType.Name}");
        }


        // --------------------------------------------------------------------
        // 2. ODCZYTANIE I ZAPISANIE WARTOŚCI WŁAŚCIWOŚCI / PÓL
        // --------------------------------------------------------------------
        Console.WriteLine("\n=== 2. ODCZYT I ZAPIS WARTOŚCI (GetValue / SetValue) ===");

        // A) Właściwość (PropertyInfo)
        PropertyInfo propImie = typ.GetProperty("Imie"); // wyciągamy "uchwyt" do właściwości Imie
        Console.WriteLine($"Przed zmianą: {propImie.GetValue(mojBohater)}"); // odczyt z konkretnego obiektu
        propImie.SetValue(mojBohater, "Vesemir");                           // zapis do konkretnego obiektu
        Console.WriteLine($"Po zmianie:   {mojBohater.Imie}");

        // B) Zwykłe pole (FieldInfo)
        FieldInfo poleHp = typ.GetField("PunktyZycia");
        poleHp.SetValue(mojBohater, 999);
        Console.WriteLine($"Nowe HP pola: {poleHp.GetValue(mojBohater)}");

        // GDYBYŚMY NIE ZNALI NAZW PÓL (np. piszesz uniwersalny zapis do pliku dla dowolnego object):
        // foreach (PropertyInfo p in nieznanyObiekt.GetType().GetProperties())
        // {
        //     Console.WriteLine($"{p.Name} = {p.GetValue(nieznanyObiekt)}");
        // }


        // --------------------------------------------------------------------
        // 3. POBRANIE I WYWOŁANIE KONSTRUKTORA (GetConstructor + Invoke)
        // --------------------------------------------------------------------
        Console.WriteLine("\n=== 3. KONSTRUKTORY ===");

        // A) Konstruktor bezparametrowy: Bohater()
        ConstructorInfo ctorPusty = typ.GetConstructor(Type.EmptyTypes);
        Bohater b1 = (Bohater)ctorPusty.Invoke(null); // Invoke działa jak słowo kluczowe 'new'
        Console.WriteLine($"Z konstruktora pustego: {b1.Imie}, lvl {b1.Poziom}");

        // B) Konstruktor wyspecjalizowany: Bohater(string, int)
        // Konstruktory mają tę samą nazwę co klasa, więc odróżniamy je po typach w nawiasie:
        Type[] typyParametrow = new Type[] { typeof(string), typeof(int) };
        ConstructorInfo ctorZParametrami = typ.GetConstructor(typyParametrow);

        object[] argumenty = new object[] { "Yennefer", 10 };
        Bohater b2 = (Bohater)ctorZParametrami.Invoke(argumenty);
        Console.WriteLine($"Z konstruktora z param.: {b2.Imie}, lvl {b2.Poziom}");

        // GDYBYŚMY NIE ZNALI KLASY W KODZIE (nazwa przychodzi np. jako tekst z pliku):
        // Type nieznanyTyp = Type.GetType("Bohater");
        // object nowaInstancja = Activator.CreateInstance(nieznanyTyp, "Yennefer", 10);


        // --------------------------------------------------------------------
        // 4. ODCZYTANIE ATRYBUTÓW (Klasa, Właściwość, Metoda)
        // --------------------------------------------------------------------
        Console.WriteLine("\n=== 4. ATRYBUTY (GetCustomAttribute) ===");

        // Z klasy (Type)
        OpisAttribute attrKlasy = typ.GetCustomAttribute<OpisAttribute>();
        Console.WriteLine($"Klasa:       {attrKlasy?.Tekst}");

        // Z właściwości (PropertyInfo)
        OpisAttribute attrProp = typ.GetProperty("Imie").GetCustomAttribute<OpisAttribute>();
        Console.WriteLine($"Właściwość:  {attrProp?.Tekst}");

        // Z metody (MethodInfo)
        OpisAttribute attrMetoda = typ.GetMethod("Walcz").GetCustomAttribute<OpisAttribute>();
        Console.WriteLine($"Metoda:      {attrMetoda?.Tekst}");

        // GDYBYŚMY NIE WIEDZIELI, JAKICH ATRYBUTÓW SZUKAĆ (pobieramy wszystkie jako object[]):
        // object[] wszystkieAtrybuty = typ.GetCustomAttributes(false);
        // foreach (object a in wszystkieAtrybuty) Console.WriteLine(a.GetType().Name);


        // --------------------------------------------------------------------
        // 5. WYWOŁYWANIE GENERYCZNYCH METOD (MakeGenericMethod + Invoke)
        // --------------------------------------------------------------------
        Console.WriteLine("\n=== 5. METODY GENERYCZNE ===");

        // 1. Pobieramy "otwarty" szablon metody: UzyjPrzedmiotu<T>
        MethodInfo szablonMetody = typ.GetMethod("UzyjPrzedmiotu");

        // 2. Podstawiamy konkretny typ w miejsce <T> (tutaj <string>)
        MethodInfo gotowaMetodaString = szablonMetody.MakeGenericMethod(typeof(string));

        // 3. Wywołujemy metodę na obiekcie mojBohater
        gotowaMetodaString.Invoke(mojBohater, new object[] { "Eliksir Jaskółka" });

        // GDYBYŚMY DOSTALI DANE JAKO 'object' I NIE ZNALI ICH TYPU W CZASIE PISANIA KODU:
        // object losowyPrzedmiot = 500; // nie wiemy, czy to int, string czy inny obiekt
        // MethodInfo gotowaMetodaAuto = szablonMetody.MakeGenericMethod(losowyPrzedmiot.GetType());
        // gotowaMetodaAuto.Invoke(mojBohater, new object[] { losowyPrzedmiot });


        // --------------------------------------------------------------------
        // 6. POBRANIE INTERFEJSÓW, KTÓRE IMPLEMENTUJE KLASA (GetInterfaces)
        // --------------------------------------------------------------------
        Console.WriteLine("\n=== 6. INTERFEJSY KLASY ===");

        Type[] interfejsy = typ.GetInterfaces();
        foreach (Type iface in interfejsy)
        {
            Console.WriteLine($"- Implementuje: {iface.Name}");
        }

        // GDYBYŚMY CHCIELI SPRAWDZIĆ TYLKO JEDEN KONKRETNY INTERFEJS NA NIEZNANYM OBIEKCIE:
        // bool czyMozeWalczyc = typeof(IWalczacy).IsAssignableFrom(nieznanyObiekt.GetType());
    }
}
