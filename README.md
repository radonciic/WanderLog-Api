# WonderLog — Backend (API)

Backend deo WonderLog aplikacije za planiranje i beleženje putovanja. Izgrađen kao REST API na ASP.NET Core sa slojnom arhitekturom i CQRS paternom.

## Tehnologije

- **ASP.NET Core (.NET 9)** — backend framework za izgradnju REST API-ja
- **MongoDB** — NoSQL baza podataka za skladištenje podataka
- **MediatR** — implementacija CQRS paterna za razdvajanje komandi i upita
- **FluentValidation** — validacija ulaznih podataka
- **Serilog** — logovanje aplikacije
- **JWT (JSON Web Token)** — autentifikacija i autorizacija korisnika
- **ASP.NET API Versioning** — verzionisanje API-ja

## Zahtevi

- .NET 9.0 SDK
- MongoDB baza podataka (lokalna instanca ili connection string ka postojećoj bazi)
- Docker (opciono, za deployment)

## Instalacija i pokretanje (lokalno)

1. Klonirati repozitorijum i otvoriti solution u Visual Studio-u.
2. Podesiti connection string ka MongoDB bazi u `appsettings.json`:
   ```json
   {
     "MongoDbSettings": {
       "ConnectionString": "mongodb://localhost:27017",
       "DatabaseName": "WanderLogDb"
     }
   }
   ``` 
   kao i ovde
   ```json
   "AllowedHosts": "*",
   "ConnectionStrings": {
   "MongoDb": "mongodb://localhost:27017"
   }
   ```
     
4. Pokrenuti backend projekat (dugme **Start** u Visual Studio-u — https).
5. API će po podrazumevanim podešavanjima biti dostupan na `https://localhost:7007`, a Swagger dokumentacija na `/swagger`.

> Napomena: backend je potrebno pokrenuti pre frontend dela aplikacije.

## Arhitektura

Projekat koristi **slojnu arhitekturu** sa jasno definisanim slojevima koji razdvajaju odgovornosti.

### 1. Domain (`WonderLog.Domain`)
Sadrži osnovne entitete i poslovnu logiku. Definiše modele kao što su `Account`, `Trip`, `Destination`, `DailyEntry`, `ItineraryItems`, `Expenses`, `Comment`, `Like`, `Report`, itd.

### 2. Application (`WonderLog.Application`)
Sadrži poslovnu logiku i implementaciju **CQRS** (Command Query Responsibility Segregation) paterna uz pomoć `MediatR` biblioteke.
- **Komande (Command)** i **upiti (Query)** definišu tokove za kreiranje, ažuriranje, brisanje i čitanje podataka.
- Validacija ulaznih podataka implementirana je pomoću `FluentValidation`.

### 3. Infrastructure (`WonderLog.Infrastructure`)
Implementira pristup bazi podataka koristeći MongoDB. Sadrži repozitorijume (`Repository`) za rad sa entitetima.

### 4. API (`WonderLog-Api`)
Prezentacioni sloj — sadrži kontrolere koji izlažu REST API endpoint-ove i koristi ASP.NET Core za rukovanje HTTP zahtevima.

## Ključne komponente

### CQRS (Command Query Responsibility Segregation)
- **Komande** — koriste se za promene stanja (kreiranje, ažuriranje, brisanje). Primer: `CreateItineraryItemsCommand`.
- **Upiti** — koriste se za čitanje podataka. Primer: `TripQuery`.

### Unit of Work
- Lokacija: `WonderLog.Infrastructure.Repository.UnitOfWork`
- Koordinira rad više repozitorijuma i omogućava transakcije.

### Middleware
- **DeviceInfoMiddleware** — analizira `User-Agent` header i klasifikuje uređaje (Mobile, Tablet, Desktop, Bot). Koristi se za optimizaciju veličine slika i analitiku.

## Baza podataka

- **Tip:** NoSQL (MongoDB)
- **Razlog izbora:**
  - Dokumentno-orijentisan domen sa promenljivom strukturom podataka.
  - Geo-upiti za lokacije (npr. destinacije, GPS podaci).

## ER dijagram

<img width="2669" height="2165" alt="er_diagram" src="https://github.com/user-attachments/assets/5502631d-f82c-497a-997b-d6705180df53" />
