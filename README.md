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
    git clone https://github.com/CesarLey/Sistema-de-Gestion-de-Notas.git
    ```

2.  **Navegar al directorio del proyecto**:
    ```bash
    cd Sistema-de-Gestion-de-Notas
    ```

3.  **Ejecutar la aplicación**:
    
    **Opción A - Usar el script de ejecución (Recomendado)**:
    ```bash
    .\EJECUTAR_APP.bat
    ```
    
    **Opción B - Compilar y ejecutar manualmente**:
    ```bash
    dotnet build
    dotnet run
    ```
    
    **Opción C - Crear acceso directo en el escritorio**:
    ```powershell
    .\crear_acceso_directo.ps1
    ```
    
    *O abrir directamente el archivo `.exe` en la carpeta `bin/Release/net9.0-windows/`.*

---

## 🎮 Guía de Uso

1.  **Agregar Alumno**: Ingrese el nombre y la calificación (0-10) en la sección azul y presione "Agregar".
2.  **Buscar**: Escriba el nombre en la sección verde para ver su nota y estado actual (Aprobado/Reprobado).
3.  **Modificar**: Si necesita corregir una nota, use la sección naranja. El sistema actualizará el registro existente.
4.  **Eliminar**: Para remover un alumno del sistema, use la sección roja indicando el nombre del alumno.
5.  **Estadísticas**: Presione "Calcular Estadísticas" para ver un resumen completo del rendimiento del grupo:
    - Promedio general del grupo
    - Mejor estudiante y su calificación
    - Peor estudiante y su calificación
    - Porcentaje de aprobación
6.  **Ordenar**: Utilice los botones morados para organizar la lista por nombre (A-Z) o por calificación (Mayor a Menor).
7.  **Limpiar**: Utilice el botón "Limpiar Lista" para eliminar todos los registros y comenzar de nuevo.

---

## 📁 Estructura del Proyecto

```
Sistema-de-Gestion-de-Notas/
│
├── Form1.cs                      # Lógica principal de la aplicación
├── Form1.Designer.cs             # Diseño de la interfaz gráfica
├── Program.cs                    # Punto de entrada de la aplicación
├── DiccionarioAppGUI.csproj      # Archivo de configuración del proyecto
├── DiccionarioPrograma.sln       # Solución de Visual Studio
├── EJECUTAR_APP.bat              # Script para ejecutar la aplicación
├── crear_acceso_directo.ps1      # Script para crear acceso directo
├── README.md                     # Documentación del proyecto
├── REPORTE_METODOS_Y_PRUEBAS.md  # Documentación técnica detallada
└── .gitignore                    # Archivos ignorados por Git
```

---

## 📸 Capturas de Pantalla

*(Las capturas de pantalla se pueden agregar ejecutando la aplicación y tomando screenshots)*

---

## 📚 Documentación Adicional

Para información técnica detallada sobre los métodos implementados y las pruebas realizadas, consulte el archivo [REPORTE_METODOS_Y_PRUEBAS.md](REPORTE_METODOS_Y_PRUEBAS.md).

---

## 🤝 Contribuciones

Las contribuciones son bienvenidas. Si deseas mejorar este proyecto:

1. Haz un Fork del repositorio
2. Crea una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -m 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Abre un Pull Request

---

## 👤 Autor

Desarrollado por **César Ley** como proyecto demostrativo de Estructuras de Datos en C#.

- GitHub: [@CesarLey](https://github.com/CesarLey)
- Repositorio: [Sistema-de-Gestion-de-Notas](https://github.com/CesarLey/Sistema-de-Gestion-de-Notas)

---

## 📝 Licencia

Este proyecto es de código abierto y está disponible para uso educativo y demostrativo.

---

## 🏆 Características Destacadas

- ✅ Implementación completa de métodos Dictionary en C#
- ✅ Validación robusta de datos
- ✅ Interfaz gráfica intuitiva y moderna
- ✅ Estadísticas en tiempo real
- ✅ Múltiples opciones de ordenamiento
- ✅ Scripts de instalación y ejecución incluidos
- ✅ Documentación técnica completa

---

*Última actualización: Diciembre 2025*
