# OnlineStorageSystem - Strategy Pattern

## Översikt

En enkel webbshop-simulator som demonstrerar **Strategy-mönstret** genom att använda utbytbara prisstrategier på en kundvagn. Samma varukorg kan ge olika totalpriser beroende på vilken prisstrategi som är aktiv — utan att kundvagnens kod behöver ändras.

## Vad är Strategy-mönstret?

Strategy-mönstret kapslar in en familj av algoritmer bakom ett gemensamt interface, så att de kan bytas ut under körning. Det gör att klientkoden (i detta fall `ShoppingCart`) inte behöver känna till detaljerna i varje algoritm — den delegerar helt enkelt beräkningen till det strategy-objekt den har fått.

### Fördelar

- **Open/Closed Principle** — nya strategier kan läggas till utan att ändra befintlig kod.
- **Eliminerar villkorslogik** — istället för `if/else`-kedjor för varje pristyp finns varje beräkning i sin egen klass.
- **Strategibyte under körning** — beteendet kan ändras dynamiskt, t.ex. när en kund loggar in.

## Projektstruktur

```
OnlineStorageSystem/
├── Program.cs                       # Startpunkt – visar strategibyten i praktiken
├── Interfaces/
│   └── IPricingStrategy.cs          # Strategy-interface
├── Models/
│   ├── Product.cs                   # Produktmodell (namn + pris)
│   └── ShoppingCart.cs              # Context-klass som använder en IPricingStrategy
└── Strategies/
    ├── RegularPricing.cs            # Ordinarie pris (0 % rabatt)
    ├── MemberPricing.cs             # Medlemsrabatt (10 %)
    └── HolidayDiscountPricing.cs    # Julrabatt (25 %)
```

## Rollerna i mönstret

| Strategy-roll | Klass | Beskrivning |
|---|---|---|
| **Strategy (interface)** | `IPricingStrategy` | Definierar metoden `CalculatePrice(decimal originalPrice)` |
| **Concrete Strategy** | `RegularPricing` | Returnerar ordinarie pris |
| **Concrete Strategy** | `MemberPricing` | Returnerar pris med 10 % rabatt |
| **Concrete Strategy** | `HolidayDiscountPricing` | Returnerar pris med 25 % rabatt |
| **Context** | `ShoppingCart` | Håller en `IPricingStrategy` och delegerar prisberäkningen till den |

## Exempelkörning

```
🛒 Varukorgen innehåller:
  - Ljudbok - C# för Dummies: 200 kr
  - Mekaniskt Tangentbord: 1000 kr

📌 Ordinarie pris:       1 200 kr
📌 Medlemspris (10 %):   1 080 kr
📌 Julrabatt (25 %):       900 kr
```

Samma produkter, samma kundvagn — tre olika resultat tack vare strategibytet.

## Klassdiagram (förenklat)

```
        ┌─────────────────────┐
        │  IPricingStrategy    │
        │─────────────────────│
        │ + CalculatePrice()  │
        └────────┬────────────┘
                 │ implementeras av
       ┌─────────┼──────────┐
       │         │          │
┌──────┴───┐ ┌──┴───────┐ ┌┴──────────────────┐
│ Regular  │ │ Member   │ │ HolidayDiscount   │
│ Pricing  │ │ Pricing  │ │ Pricing           │
└──────────┘ └──────────┘ └───────────────────┘

        ┌─────────────────────┐
        │   ShoppingCart       │  ◆───── IPricingStrategy
        │─────────────────────│
        │ + SetPricingStrategy()│
        │ + PrintTotal()       │
        └─────────────────────┘
```

## Kom igång

```bash
dotnet run
```

Kräver .NET 9.0 SDK.
