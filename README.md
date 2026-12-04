# AddisEats Day 54 Exercises

A .NET 8 console application demonstrating the eight Day 54 C# exercises.

## Run

Open PowerShell in this folder and run:

```powershell
dotnet run
```

## Exercise notes

1. `DeliveryFees.DeliveryFee` uses an optional VIP parameter and a switch expression for area rates. Calls demonstrate positional and named arguments and the default value.
2. `Describer` overloads `Describe` for `int`, `string`, and `decimal`. C# does not allow a fourth overload with identical parameter types and a different return type. Uncomment the example in `Describer.cs` to see the compiler error.
3. `Restaurant.Id` is init-only, `Name` and `Area` are settable, and `DisplayName` is computed.
4. `Customer` is a record and compares values. `CustomerClass` is an ordinary class and uses reference equality by default.
5. LINQ chains filter Bole orders over 500 ETB, sort customer names, sum Kazanchis revenue, and select page 3 (10 items per page) ordered newest first.
6. `IDiscountPolicy` is implemented by three policies. `PrintDiscountedAmount` accepts the interface, so it works with each policy without modification.
7. `AmountValidator` throws `ArgumentException` for non-positive amounts. The demonstration shows `finally` running for both valid and invalid calls.
8. Exercises 3–7 use the `AddisEats.Catalog` namespace, with each type in its own file.

All monetary values and calculations use `decimal` and decimal literals with the `m` suffix. No `double` is used.
