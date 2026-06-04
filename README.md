# Colección de Aplicaciones MAUI

Colección de 5 aplicaciones móviles desarrolladas con **.NET MAUI** (Multi-platform App UI). Cada proyecto demuestra diferentes conceptos y técnicas de desarrollo de aplicaciones multiplataforma.

---

## 📋 Contenido

1. [Calculadora](#1-calculadora)
2. [Clima](#2-clima)
3. [Mi Primer App](#3-mi-primer-app)
4. [Punto 5 Raul](#4-punto-5-raul)
5. [TO-DO App](#5-to-do-app)

---

## 1. 🧮 Calculadora

**Ubicación:** `./Calculadora`

### Descripción
Aplicación calculadora básica que realiza operaciones matemáticas fundamentales. Permite al usuario ingresar dos números, seleccionar una operación y obtener el resultado en tiempo real.

### Características
- ✅ Operaciones básicas: **Suma**, **Resta**, **Multiplicación**, **División**
- ✅ Validación de entrada de datos
- ✅ Manejo de errores (división entre cero)
- ✅ Interfaz intuitiva con Entry fields y Picker
- ✅ Visualización de resultados con formato de dos decimales

### Componentes principales
- **MainPage.xaml.cs**: Lógica de cálculo
  - Validación de campos vacíos
  - Switch para seleccionar operación
  - Manejo de excepciones
  - Cambio de color de resultado (verde)

### Requisitos técnicos
- .NET MAUI
- Compatible con: Android, iOS, Windows, macOS

### Uso
1. Ingresa el primer número en el campo "Número 1"
2. Ingresa el segundo número en el campo "Número 2"
3. Selecciona la operación deseada del Picker
4. Presiona el botón "Calcular"
5. Visualiza el resultado

---

## 2. 🌤️ Clima

**Ubicación:** `./Clima`

### Descripción
Aplicación que simula la visualización de datos meteorológicos. Muestra temperatura, humedad y condiciones climáticas con la posibilidad de actualizar los datos.

### Características
- ✅ Visualización de **Temperatura** (en °C)
- ✅ Visualización de **Humedad** (en %)
- ✅ Visualización de **Condición climática**
- ✅ Botón de actualización que genera datos aleatorios
- ✅ Data binding con INotifyPropertyChanged
- ✅ Interfaz reactiva

### Componentes principales
- **MainPage.xaml.cs**: Gestión de la página
  - Inicialización de datos de ejemplo
  - BindingContext configurado
- **WeatherData.cs**: Modelo de datos
  - Propiedades: Temperature, Humidity, Condition
  - Implementa INotifyPropertyChanged
  - Actualización reactiva de UI

### Requisitos técnicos
- .NET MAUI
- MVVM Binding
- Compatible con: Android, iOS, Windows, macOS

### Uso
1. Abre la aplicación para ver los datos de clima iniciales
2. Presiona el botón "Actualizar" para generar nuevos datos meteorológicos
3. Los valores se actualizarán automáticamente en la interfaz

### Posibles mejoras
- Integración con API de clima real
- Geolocalización automática
- Histórico de datos
- Múltiples ciudades

---

## 3. 👋 Mi Primer App

**Ubicación:** `./MiPrimerApp`

### Descripción
Aplicación introductoria simple que demuestra conceptos básicos de MAUI. Permite al usuario ingresar su nombre y recibir un saludo personalizado.

### Características
- ✅ Campo de entrada de **texto** (Entry)
- ✅ Saludo personalizado
- ✅ Validación de entrada vacía
- ✅ Cambio de color de mensajes
- ✅ Interfaz minimalista y clara

### Componentes principales
- **MainPage.xaml.cs**: Lógica principal
  - Validación de campo de entrada
  - Cambio dinámico de color (verde para éxito, rojo para error)
  - Manejo de eventos de botón

### Requisitos técnicos
- .NET MAUI (versión básica)
- Compatible con: Android, iOS, Windows, macOS

### Uso
1. Ingresa tu nombre en el campo de texto
2. Presiona el botón "Saludar"
3. Recibirás un saludo personalizado
4. Si no ingresas nada, recibirás un mensaje de error

### Propósito educativo
- Introducción a eventos en MAUI
- Validación básica de datos
- Cambios dinámicos de UI
- Estructura simple de MainPage

---

## 4. 🔢 Punto 5 Raul

**Ubicación:** `./Punto5Raul`

### Descripción
Aplicación contador que incrementa un valor cada vez que se presiona un botón. Demuestra la estructura MVVM con Models, ViewModels y Services.

### Características
- ✅ Botón contador que incrementa con cada clic
- ✅ Visualización dinámica del texto del botón
- ✅ Anuncio de pantalla (Accessibility)
- ✅ Estructura MVVM organizada
- ✅ Modularidad y separación de responsabilidades

### Estructura del proyecto
```
Punto5Raul/
├── Models/           # Modelos de datos
├── ViewModels/       # Lógica de negocio
├── Views/            # Páginas XAML
├── Services/         # Servicios
├── MainPage.xaml.cs  # Página principal con lógica de contador
└── App.xaml         # Configuración de aplicación
```

### Componentes principales
- **MainPage.xaml.cs**: Lógica del contador
  - Variable count para rastrear clics
  - Actualización dinámica de texto del botón
  - Soporte para Screen Reader (accessibility)

### Requisitos técnicos
- .NET MAUI
- Soporte MVVM Pattern
- Accessibility features
- Compatible con: Android, iOS, Windows, macOS

### Uso
1. Abre la aplicación
2. Presiona el botón para incrementar el contador
3. El texto del botón se actualizará mostrando el número de clics

### Accesibilidad
- La aplicación anuncia los cambios a través de SemanticScreenReader
- Compatible con lectores de pantalla

---

## 5. ✅ TO-DO App

**Ubicación:** `./TO-DO_APP`

### Descripción
Aplicación de gestión de tareas completa que implementa el patrón **MVVM** con MVVM Toolkit. Permite crear, visualizar, completar y eliminar tareas.

### Características
- ✅ **CRUD completo**: Crear, Leer, Actualizar, Eliminar tareas
- ✅ Marcación de tareas como completadas
- ✅ Visualización de lista de tareas
- ✅ MVVM con MVVM Toolkit de Community
- ✅ ObservableCollection para actualizaciones reactivas
- ✅ Tareas de ejemplo precargadas

### Componentes principales
- **MainViewModel.cs**: Lógica MVVM
  - ObservableProperty: Tasks, NewTaskName
  - RelayCommand: AddTask, DeleteTask
  - Método CargarTareasEjemplo
  
- **TaskItem.cs**: Modelo de datos
  - Propiedades: Id, Name, IsCompleted, CreatedAt
  
- **MainPage.xaml**: Interfaz de usuario
  - ListView para mostrar tareas
  - Entry para entrada de nueva tarea
  - Botón para agregar tarea

### Requisitos técnicos
- .NET MAUI
- Microsoft.Toolkit.Mvvm (Community Toolkit)
- ObservableCollection
- Compatible con: Android, iOS, Windows, macOS

### Uso
1. **Ver tareas**: La aplicación carga tareas de ejemplo al iniciar
2. **Agregar tarea**: Escribe el nombre en el campo y presiona el botón "Agregar"
3. **Completar tarea**: Marca el checkbox de la tarea
4. **Eliminar tarea**: Presiona el botón de eliminar

### Datos de ejemplo (precargados)
- "Hacer mercado en el D1 de Belmonte" - No completada
- "Estudiar MAUI para RaulSaurio" - Completada

### Estructura del ViewModel
```csharp
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] ObservableCollection<TaskItem> tasks;
    [ObservableProperty] string newTaskName;
    
    [RelayCommand] AddTask()       // Agregar nueva tarea
    [RelayCommand] DeleteTask()    // Eliminar tarea
    CargarTareasEjemplo()          // Cargar datos iniciales
}
```

### Posibles mejoras
- Persistencia en base de datos local (SQLite)
- Categorías de tareas
- Fechas de vencimiento
- Prioridades
- Búsqueda y filtrado
- Sincronización con cloud

---

## 🛠️ Requisitos Generales

### Software requerido
- **.NET 8.0** o superior
- **Visual Studio 2022** (Community, Professional o Enterprise)
- **MAUI Workload** instalado
- **Emulador de Android** o **Simulador de iOS** (opcional)

### Instalación de MAUI
```bash
dotnet workload restore
dotnet workload install maui
```

### Verificar instalación
```bash
dotnet maui --version
```

---

## 📱 Construcción y Ejecución

### Construcción del proyecto
```bash
cd <nombre-proyecto>
dotnet build
```

### Ejecución en Windows
```bash
dotnet build -t run -f net8.0-windows
```

### Ejecución en Android
```bash
dotnet build -t run -f net8.0-android
```

### Ejecución en iOS
```bash
dotnet build -t run -f net8.0-ios
```

---

## 📚 Conceptos Aprendidos

Estos proyectos demuestran:

| Concepto | Proyecto | Nivel |
|----------|----------|-------|
| Validación de entrada | Calculadora, Mi Primer App | Básico |
| Data Binding | Clima, TO-DO App | Intermedio |
| MVVM Pattern | TO-DO App, Punto 5 Raul | Intermedio |
| Operaciones matemáticas | Calculadora | Básico |
| Colecciones observables | TO-DO App | Intermedio |
| INotifyPropertyChanged | Clima | Intermedio |
| Accessibility | Punto 5 Raul | Avanzado |
| Community Toolkit MVVM | TO-DO App | Avanzado |

---

## 🏗️ Estructura General de un Proyecto MAUI

```
ProyectoMAUI/
├── MainPage.xaml           # Interfaz de usuario (XML)
├── MainPage.xaml.cs        # Código-behind
├── App.xaml                # Estilos globales
├── AppShell.xaml           # Navegación
├── MauiProgram.cs          # Configuración de la app
├── Models/                 # Modelos de datos
├── ViewModels/             # Lógica de negocio (MVVM)
├── Views/                  # Páginas adicionales
├── Services/               # Servicios de lógica
├── Resources/              # Imágenes, fuentes, estilos
│   ├── Styles/
│   ├── Fonts/
│   ├── Images/
│   └── AppIcon/
├── Platforms/              # Código específico por plataforma
│   ├── Android/
│   ├── iOS/
│   ├── MacCatalyst/
│   └── Windows/
└── Properties/             # Configuración del proyecto
```

---

## 🌐 Plataformas Soportadas

Todas las aplicaciones están configuradas para ejecutarse en:
- 📱 **Android** (API 21+)
- 🍎 **iOS** (12.0+)
- 🪟 **Windows** (10.0.17763+)
- 🖥️ **macOS** (11.0+)

---

## 🔗 Recursos Útiles

- [Documentación oficial de .NET MAUI](https://learn.microsoft.com/es-es/dotnet/maui/)
- [MVVM Toolkit by Community](https://learn.microsoft.com/en-us/community/content/toolkit-mvvm-overview)
- [XAML en MAUI](https://learn.microsoft.com/es-es/dotnet/maui/xaml/)
- [Data Binding](https://learn.microsoft.com/es-es/dotnet/maui/fundamentals/data-binding)

---

## 📝 Notas Finales

Estos proyectos forman parte de un trabajo académico de desarrollo de aplicaciones móviles. Cada uno progresa en complejidad:

1. **Mi Primer App** → Introducción
2. **Calculadora** → Lógica básica
3. **Clima** → Data Binding
4. **Punto 5 Raul** → Estructura MVVM
5. **TO-DO App** → MVVM completo con operaciones CRUD

---

**Autor:** Estudiante de Desarrollo Móvil  
**Fecha:** 2024-2025  
**Framework:** .NET MAUI  
**Lenguaje:** C#
