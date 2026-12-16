# Inheritance, Association, DateTime, TimeSpan

C# dərs tapşırıqları. Hər tapşırıq öz qovluğunda ayrıca konsol proqramıdır.

| Qovluq | Mövzu | Class-lar |
|---|---|---|
| [Task](Task) | Kitabların siyahısı, menyu və qiymətə görə filter | `Product`, `Book` |
| [Task2](Task2) | Fiqurların sahəsi | `Shape`, `Circle`, `Rectangle` |

## Task: kitablar

- `Product`: ad, qiymət və say. `Detail()` məlumatları qaytarır, `Discount(faiz)` endirimli qiyməti hesablayır.
- `Book`: `Product`-dan miras alır, əlavə olaraq janrı var.
- Proqram kitabların sayını soruşur, onları array-ə yığır və menyu göstərir:

```
1.Kitablari qiymete gore filterle
2.Butun kitablari goster
0.Proqrami bagla
```

## Task2: fiqurlar

- `Shape`: rəng və sahə. `GetInfo()` onları ekrana yazır.
- `Circle`: sahəni radiusa görə hesablayır.
- `Rectangle`: tapşırıqda yalnız bir uzunluq verildiyi üçün sahə `length * length` kimi hesablanır.

## İşə salmaq

[.NET 10 SDK](https://dotnet.microsoft.com/download) lazımdır.

```bash
dotnet run --project Task
dotnet run --project Task2
```

Visual Studio-da `Task/Task.slnx` və ya `Task2/Task2.slnx` faylını açmaq olar.
