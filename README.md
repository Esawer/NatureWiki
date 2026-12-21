# 🌱 NatureWiki

**NatureWiki** to aplikacja wieloplatformowa w **.NET MAUI**, która pozwala użytkownikom na przeglądanie artykułów, poradników i treści związanych z ogrodnictwem, uprawą roślin oraz naturą – zarówno w ogrodzie, jak i poza nim.

## ✨ Funkcje

- 📖 Przeglądanie poradników i treści ogrodniczych oraz artykułów o roślinach i naturze.
- 🗂️ Podział artykułów na 4 kategorie: **Poradnik**, **Rośliny**, **Wyjaśnienie**, **Wydarzenia**.
- 🗄️ Lokalna baza danych w **SQLite** – przy pierwszym uruchomieniu automatycznie wypełnia się przykładowymi wpisami.
- 🌤️ Widżet pogodowy na stronie głównej z aktualnymi warunkami atmosferycznymi – pobiera lokalizację z urządzenia, a gdy Windows blokuje GPS, używa domyślnie danych dla **Krakowa**.

## 🛠️ Tech Stack

- 💻 **C# (.NET 10 / .NET MAUI)** – logika i interfejs aplikacji
- 🧩 **CommunityToolkit.Mvvm** – wzorzec MVVM i narzędzia pomocnicze
- 🗄️ **SQLite** (`sqlite-net-pcl`) – lokalna baza danych
- 🔀 **Git** – kontrola wersji

### API pogodowe
- [**Open-Meteo API**](https://open-meteo.com/) – główne źródło danych pogodowych dla widżetu na stronie głównej (z obsługą GPS i fallbackiem na Kraków).

## 👨‍💻 Autorzy

- Mateusz Węglarz
- Szymon Tworzyk
- Igor Wróblewski
