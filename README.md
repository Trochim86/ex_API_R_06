# ex_API_R_06 - Revit Add-in UI Framework z Ribbon Menu

## Opis

Przykład zaawansowanego Revit Add-in demonstrujący tworzenie interfejsu użytkownika z wykorzystaniem Ribbon Menu. Implementacja klasy `App` (IExternalApplication) pokazuje jak budować profesjonalną strukturę przycisków, paneli i tab w Revit.

## Zawartość

- **App.cs** - Główna klasa aplikacji (IExternalApplication)
- **NeededRef.JPG** - Dokumentacja graficzna referencji
- **README.md** - Ten plik
- **.gitignore** - Konfiguracja Git
- **.vscode/** - Konfiguracja Visual Studio Code

## Funkcjonalność

Klasa `App` demonstruje:

1. **Tworzenie Ribbon Interface**
   - `CreateRibbonTab()` - Tworzenie nowej karty w Ribbon
   - `CreateRibbonPanel()` - Tworzenie panelu w Ribbon

2. **Zarządzanie Przyciskami**
   - `PushButtonData` - Definicja przycisków
   - Ikony przycisków (duże i małe)
   - Tooltips i opisy długie

3. **Elementy UI**
   - Separator (`AddSeparator`)
   - Stos przycisków (`AddStackedItems`)
   - Przyciski Split (`SplitButton`)
   - Przyciski Pull-down (`PulldownButton`)

4. **Ikony i Obrazy**
   - `BitmapImage` - Wczytywanie obrazów PNG
   - Ikony zasobów (`Resources/EX_API_R_I1-01.png`)

## Wymagania

- **Revit** - 2019 lub nowsza
- **Visual Studio** - 2015 lub nowsza
- **Revit API SDK** - Zainstalowany
- **.NET Framework** - 4.5 lub nowsza

## Struktura Kodu

```csharp
public class App : IExternalApplication
{
    public Result OnStartup(UIControlledApplication a)
    {
        // 1. Tworzenie Ribbon Tab
        a.CreateRibbonTab("BimGym");

        // 2. Tworzenie Ribbon Panel
        var panel = a.CreateRibbonPanel("BimGym", "BimGym");

        // 3. Tworzenie przycisków
        var btn = new PushButtonData("id", "Label", assembly, "namespace.command");
        btn.LargeImage = bitmapImage;
        btn.ToolTip = "Opis";

        // 4. Dodawanie przycisków do panelu
        panel.AddItem(btn);
        panel.AddStackedItems(btn1, btn2);
        panel.AddSeparator();

        return Result.Succeeded;
    }

    public Result OnShutdown(UIControlledApplication a)
    {
        return Result.Succeeded;
    }
}
```

## Implementacja w Revit

1. Skompiluj projekt do DLL
2. Utwórz plik .addin w folderze Add-ins Revit:
   ```xml
   <RevitAddIn>
     <Name>BimGym</Name>
     <AssemblyName>ex_API_R_06.dll</AssemblyName>
     <FullClassName>ex_API_R_06.App</FullClassName>
     <Text>BimGym</Text>
     <Visibility>AlwaysVisible</Visibility>
     <Type>Application</Type>
   </RevitAddIn>
   ```
3. Uruchom Revit - Add-in załaduje się automatycznie

## Elementy UI

### Tab
- Główna zakładka w Ribbon ("BimGym")
- Organizuje panele i przyciski

### Panel
- Kontener dla przycisków w obrębie Tab
- Może zawierać separator, stos przycisków, Split Button

### Przyciski
- **Push Button** - Standardowy przycisk
- **Split Button** - Przycisk z wysuwającą się listą
- **Stacked Items** - Przyciski ułożone w stos

### Ikony
- **LargeImage** - Ikona duża (32x32px) dla głównego widoku
- **Image** - Ikona mała (16x16px) dla list

## Uwagi Ważne

- Ikony muszą być zasobami projektu
- Command musi być zdefiniowany w atrybucie `PushButtonData`
- `OnStartup` jest wywoływany gdy Revit się uruchamia
- `OnShutdown` jest wywoływany gdy Revit się zamyka
- Ribbon konfiguracja jest globalna dla wszystkich dokumentów

## Zaawansowane Techniki

1. **Multiple Panels** - Kilka paneli w jednym Tab
2. **Combo Boxes** - Listy rozwijane
3. **Text Boxes** - Pola tekstowe
4. **Callbacks** - Akcje na przycisku
5. **Dynamic UI** - UI zmienia się w zależności od kontekstu

## Dokumentacja

Zajrzyj do pliku **NeededRef.JPG** aby zobaczyć wizualną dokumentację i referencje bibliotek.

## Autor

PT (Piotr Trochimiak)

## Licencja

MIT

## Data Utworzenia

2025-11-12

## Powiązane Projekty

- [ex_API_R_07](https://github.com/Trochim86/ex_API_R_07) - Command - Komenda zewnętrzna
- [ex_API_R_08](https://github.com/Trochim86/ex_API_R_08) - BimGymApp - Alternatywna implementacja
- [ex_API_R](https://github.com/Trochim86/ex_API_R) - Główne repozytorium

## Zasoby

- [Revit API Documentation](https://www.revitapidocs.com/)
- [IExternalApplication Interface](https://www.revitapidocs.com/)
- [Ribbon User Interface](https://www.revitapidocs.com/)
