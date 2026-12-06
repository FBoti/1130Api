# GymApi – edzőterem nyilvántartó

ASP.NET Core Web API (.NET 10), Entity Framework Core (Database First), MySQL.

## Indítás

1. Importáld a `gymdb_export.sql` fájlt phpMyAdmin-ban (ez létrehozza a `gymdb` adatbázist a `members`, `lessons` és `memberlesson` táblákkal, mintaadatokkal).
2. Ellenőrizd az `GymApi/appsettings.json` fájlban a `ConnectionStrings:Mysql` értékét.
3. Indítsd a projektet (Visual Studio: F5, vagy `dotnet run` a `GymApi` mappából).
4. A Scalar felület: `http://localhost:5000/scalar`

## Végpontok

Óra (`/lessons`):
- POST `/lessons/newLesson` – új óra (201)
- GET `/lessons/allLesson` – összes óra (404, ha üres)
- GET `/lessons/byId?id=` – egy óra (404, ha nincs)
- PUT `/lessons/update?id=` – óra módosítása (404, ha nincs)
- DELETE `/lessons/deleteLesson?id=` – óra törlése (404, ha nincs)

Tag–óra kapcsolat (`/memberlesson`):
- POST `/memberlesson/assignLesson` – tag jelentkeztetése órára (404 hibás azonosító, 409 már létezik)
- DELETE `/memberlesson/deleteLesson` – jelentkezés törlése (404 hibás azonosító, 409 nem létezik)
- GET `/memberlesson/allMembersAllLessons` – összes tag az óráival
- GET `/memberlesson/memberAndLessons?id=` – egy tag óráinak listája (404, ha nincs a tag)

Minden válasz `{ "message": "...", "result": ... }` alakú.
