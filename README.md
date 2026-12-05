<div align="center">

# 🎬 TeleAndy + — App de Películas (.NET MAUI)

**Segundo Parcial: Catálogo de películas multiplataforma consumiendo la API REST de TMDb con arquitectura MVVM, `CollectionView` y modo oscuro**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![TMDb API](https://img.shields.io/badge/API-TMDb%20REST-01B4E4?style=for-the-badge&logo=themoviedatabase&logoColor=white)](https://www.themoviedb.org/)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-arquitectura-mvvm--api-rest) • [Flujo de Datos](#-flujo-de-carga-y-reproducción) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

**TeleAndy +** es una aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** como **Segundo Parcial** de la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Integra los conceptos principales del segundo período: arquitectura **MVVM** (`INotifyPropertyChanged` y `RelayCommand`), consumo asíncrono de la **API REST de TMDb** mediante `HttpClient`, listado optimizado con `CollectionView` + `DataTemplate` personalizado, diseño en **modo oscuro**, logo propio y una interfaz visual que simula un reproductor multimedia.

---

## 🧭 Arquitectura MVVM + API REST

```mermaid
flowchart TD
    UI[Vistas XAML<br/>Modo Oscuro + CollectionView + Reproductor UI] -->|DataBinding & ICommand| VM[ViewModels<br/>INotifyPropertyChanged]
    VM -->|Enlaza acciones| CMD[Helpers/RelayCommand.cs<br/>ICommand]
    VM -->|Solicita películas async| SVC[Services<br/>TmdbService / HttpClient]
    SVC -->|HTTP GET + API Key| API[(TMDb REST API<br/>The Movie Database)]
    API -->|Respuesta JSON| SVC
    SVC -->|Deserializa| M[Models<br/>Movie / MovieResponse]
    M -->|Actualiza catálogo| VM
```

---

## ⚡ Flujo de Carga y Reproducción

Ciclo de eventos al abrir el catálogo, buscar o seleccionar una película:

```mermaid
sequenceDiagram
    actor Usuario
    participant UI as Vista (CollectionView)
    participant VM as ViewModel (MVVM)
    participant SVC as TmdbService (HttpClient)
    participant API as TMDb API

    Usuario->>UI: Abre TeleAndy + / Busca película
    UI->>VM: Ejecuta Command (RelayCommand)
    VM->>SVC: GetMoviesAsync()
    SVC->>API: GET /3/movie/popular?api_key={API_KEY}
    API-->>SVC: JSON (título, póster, sinopsis, calificación)
    SVC-->>VM: Lista deserializada (ObservableCollection)
    VM-->>UI: OnPropertyChanged (Renderiza DataTemplate)
    Usuario->>UI: Selecciona una película
    UI-->>Usuario: Muestra detalles e interfaz de reproductor multimedia
```

---

## 🧩 Componentes Implementados

| Capa | Carpeta / Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Modelos** | `Models/` | Clases C# para mapear el JSON de TMDb (título, descripción, calificación, fecha de estreno y URL del póster). |
| **Servicios** | `Services/` | Encapsula `HttpClient` y la autenticación con la API Key de TMDb para consultar películas de forma asíncrona (`async`/`await`). |
| **ViewModels** | `ViewModels/` | Implementa `INotifyPropertyChanged`, gestiona la colección de películas y expone los comandos de interacción. |
| **Helpers** | `Helpers/RelayCommand.cs` | Implementación de `ICommand` para desacoplar las acciones de la interfaz del code-behind. |
| **Vistas y Recursos** | `MainPage.xaml` / `Resources/` | Diseño en modo oscuro con `CollectionView`, `DataTemplate` de tarjetas de películas, simulador visual de reproductor y logo personalizado de **TeleAndy +**. |

---

## 📁 Estructura del Proyecto

```text
TeleAndy/
├── Helpers/
│   └── RelayCommand.cs         # Implementación de ICommand
├── Models/                     # Modelos de deserialización JSON (TMDb)
├── Services/                   # Cliente HttpClient para TMDb API
├── ViewModels/                 # Lógica MVVM y estado de la UI
├── Platforms/                  # Configuración nativa (Android, iOS, Windows)
├── Resources/                  # Logo personalizado de TeleAndy +, estilos e íconos
├── App.xaml / AppShell.xaml    # Tema oscuro y navegación
├── MainPage.xaml(.cs)          # Catálogo (CollectionView) e interfaz de reproductor
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Una **API Key** gratuita de [The Movie Database (TMDb)](https://www.themoviedb.org/settings/api).
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico con conexión a internet.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/TeleAndy.git](https://github.com/AnderssonBeltreMorillo/TeleAndy.git)
   cd TeleAndy
   ```
2. Abrir la solución `.sln` en **Visual Studio 2022**.
3. Configurar tu **API Key** de TMDb en el servicio correspondiente (no subir claves reales en repositorios públicos).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)