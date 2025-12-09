# 🎓 Sistema de Gestión de Notas Escolares

![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-0078D7?style=for-the-badge&logo=windows&logoColor=white)

Una aplicación de escritorio robusta y moderna desarrollada en **C# (Windows Forms)** para la gestión eficiente de calificaciones escolares. Este proyecto demuestra la implementación práctica y completa de la estructura de datos `Dictionary<TKey, TValue>`.

---

## 📋 Tabla de Contenidos
- [Descripción](#-descripción)
- [Características Principales](#-características-principales)
- [Tecnologías Utilizadas](#-tecnologías-utilizadas)
- [Implementación Técnica](#-implementación-técnica)
- [Instalación y Ejecución](#-instalación-y-ejecución)
- [Guía de Uso](#-guía-de-uso)
- [Capturas de Pantalla](#-capturas-de-pantalla)
- [Autor](#-autor)

---

## 📖 Descripción

El **Sistema de Gestión de Notas** permite a los docentes administrar el rendimiento académico de sus alumnos de manera intuitiva. A diferencia de las listas tradicionales, este sistema utiliza un **Diccionario** donde la clave es el nombre del alumno (único) y el valor es su calificación, garantizando la integridad de los datos y permitiendo búsquedas instantáneas.

El objetivo principal es proporcionar una herramienta que no solo almacene datos, sino que ofrezca análisis estadísticos inmediatos sobre el desempeño del grupo.

---

## ✨ Características Principales

*   **🎨 Interfaz Gráfica Moderna**: Diseño limpio con secciones codificadas por colores para una experiencia de usuario intuitiva.
*   **⚡ Gestión Completa (CRUD)**: Agregar, Consultar, Modificar y Eliminar alumnos fácilmente.
*   **🔍 Búsqueda Instantánea**: Recuperación de datos en tiempo real por nombre del alumno.
*   **📊 Estadísticas Automáticas**: Cálculo inmediato de:
    *   Promedio del grupo.
    *   Mejor y Peor rendimiento (⭐).
    *   Porcentaje de aprobación.
*   **🔄 Ordenamiento Dinámico**: Visualización de datos ordenada alfabéticamente (A-Z) o por mérito académico (Nota).
*   **🛡️ Validaciones Robustas**: Prevención de duplicados, validación de rangos de notas (0-10) y manejo de errores.

---

## 🛠 Tecnologías Utilizadas

*   **Lenguaje**: C# 10.0+
*   **Framework**: .NET 6.0 / .NET 9.0
*   **Tipo de Aplicación**: Windows Forms (WinForms)
*   **Estructura de Datos**: `Dictionary<string, double>`
*   **Consultas**: LINQ (Language Integrated Query)

---

## 💻 Implementación Técnica

Este proyecto implementa todos los métodos esenciales de la clase `Dictionary`:

| Método | Descripción | Implementación en App |
|--------|-------------|-----------------------|
| `Add(key, value)` | Agrega un nuevo elemento. | Botón **Agregar** |
| `[key] = value` | Actualiza el valor de una clave. | Botón **Modificar** |
| `Remove(key)` | Elimina un elemento por su clave. | Botón **Eliminar** |
| `TryGetValue()` | Busca un valor de forma segura. | Botón **Buscar** |
| `ContainsKey()` | Verifica si una clave existe. | Validaciones internas |
| `Count` | Obtiene el total de elementos. | Contador y Estadísticas |
| `Values` | Colección de todos los valores. | Cálculo de Promedios |
| `OrderBy()` | Ordenamiento (LINQ). | Botones de Ordenar |

---

## 🚀 Instalación y Ejecución

### Prerrequisitos
*   Sistema Operativo Windows (10/11).
*   [.NET SDK](https://dotnet.microsoft.com/download) instalado (opcional si se usa el ejecutable autocontenido).

### Pasos para Ejecutar

1.  **Clonar el repositorio** (o descargar el código):
    ```bash
    git clone https://github.com/tu-usuario/Sistema-Gestion-Notas.git
    ```

2.  **Navegar al directorio del proyecto**:
    ```bash
    cd Sistema-Gestion-Notas
    ```

3.  **Ejecutar la aplicación**:
    ```bash
    dotnet run
    ```
    *O abrir directamente el archivo `.exe` en la carpeta `bin/Release`.*

---

## 🎮 Guía de Uso

1.  **Agregar Alumno**: Ingrese el nombre y la calificación (0-10) en la sección azul y presione "Agregar".
2.  **Buscar**: Escriba el nombre en la sección verde para ver su nota y estado actual.
3.  **Modificar**: Si necesita corregir una nota, use la sección naranja. El sistema actualizará el registro existente.
4.  **Estadísticas**: Presione "Calcular Estadísticas" para ver un resumen del rendimiento del grupo.
5.  **Ordenar**: Utilice los botones morados para organizar la lista por nombre o por calificación.

---

## 📸 Capturas de Pantalla

*(Espacio reservado para capturas de pantalla de la aplicación en funcionamiento)*

| Pantalla Principal | Estadísticas |
|:------------------:|:------------:|
| ![Main](https://via.placeholder.com/400x300?text=Interfaz+Principal) | ![Stats](https://via.placeholder.com/400x300?text=Estadisticas) |

---

## 👤 Autor

Desarrollado por **[Tu Nombre]** como proyecto demostrativo de Estructuras de Datos en C#.

---

*Este proyecto es de código abierto y está disponible bajo la Licencia [MIT](LICENSE).*
