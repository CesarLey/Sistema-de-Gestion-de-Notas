# 🧪 Reporte de Métodos y Casos de Prueba
## Sistema de Gestión de Notas con Diccionarios en C#

Este documento detalla la implementación de los métodos de la clase `Dictionary<TKey, TValue>` y presenta los casos de prueba realizados en la aplicación de escritorio.

---

## 1. Método Agregar (`Add`)

### 📘 Descripción
El método `.Add(clave, valor)` inserta un nuevo par de elementos en el diccionario. Requiere que la clave sea única; si se intenta agregar una clave duplicada, lanzaría una excepción (por eso validamos antes).

### 💻 Código Implementado
```csharp
// Validar que no exista antes de agregar
if (notasAlumnos.ContainsKey(nombre)) {
    MessageBox.Show("El alumno ya existe...");
    return;
}
// Agregar al diccionario
notasAlumnos.Add(nombre, nota);
```

### 🧪 Caso de Prueba
1. Escribir "Maria Gomez" en el campo Nombre.
2. Escribir "9.5" en el campo Nota.
3. Hacer clic en el botón **Agregar**.
4. **Resultado Esperado**: Mensaje de éxito y el alumno aparece en la tabla.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA AGREGANDO UN ALUMNO]**
> *Sugerencia: Toma la foto cuando salga el mensaje de "Alumno agregado".*

---

## 2. Método Buscar / Recuperar (`TryGetValue`)

### 📘 Descripción
El método `.TryGetValue(clave, out valor)` intenta obtener el valor asociado a una clave de manera segura. Si la clave existe, devuelve `true` y asigna el valor a la variable de salida; si no, devuelve `false` sin causar error.

### 💻 Código Implementado
```csharp
if (notasAlumnos.TryGetValue(nombre, out double nota))
{
    lblResultadoBusqueda.Text = $"✓ Encontrado: Nota {nota}";
}
else
{
    lblResultadoBusqueda.Text = "✗ Alumno no encontrado";
}
```

### 🧪 Caso de Prueba
1. Escribir "Maria Gomez" en la sección de Buscar.
2. Hacer clic en el botón **Buscar**.
3. **Resultado Esperado**: Se muestra la nota y el estado (Excelente/Bien) en color verde.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA BUSCANDO UN ALUMNO]**

---

## 3. Método Modificar (`Indexador []`)

### 📘 Descripción
En C#, los diccionarios permiten acceder y modificar valores usando el indexador `diccionario[clave] = nuevoValor`. Si la clave existe, sobrescribe el valor.

### 💻 Código Implementado
```csharp
// Verificar existencia
if (!notasAlumnos.ContainsKey(nombre)) return;

// Modificar el valor directamente
notasAlumnos[nombre] = nuevaNota;
```

### 🧪 Caso de Prueba
1. En la sección Modificar, escribir "Maria Gomez".
2. Escribir una nueva nota, por ejemplo "10".
3. Hacer clic en **Modificar**.
4. **Resultado Esperado**: Mensaje mostrando el cambio (9.5 → 10) y actualización en la tabla.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA MODIFICANDO UNA NOTA]**

---

## 4. Método Eliminar (`Remove`)

### 📘 Descripción
El método `.Remove(clave)` elimina el par clave-valor del diccionario. Devuelve `true` si se eliminó correctamente o `false` si la clave no existía.

### 💻 Código Implementado
```csharp
// Confirmar antes de eliminar
if (MessageBox.Show(...) == DialogResult.Yes)
{
    notasAlumnos.Remove(nombre);
    ActualizarTabla();
}
```

### 🧪 Caso de Prueba
1. En la sección Eliminar, escribir "Maria Gomez".
2. Hacer clic en **Eliminar**.
3. Confirmar "Sí" en el cuadro de diálogo.
4. **Resultado Esperado**: El alumno desaparece de la tabla.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA ELIMINANDO UN ALUMNO]**

---

## 5. Método Contar (`Count`)

### 📘 Descripción
La propiedad `.Count` obtiene el número total de elementos almacenados actualmente en el diccionario.

### 💻 Código Implementado
```csharp
lblContador.Text = $"Total alumnos: {notasAlumnos.Count}";

// Usado también para estadísticas de aprobados
int aprobados = notasAlumnos.Values.Count(n => n >= 6.0);
```

### 🧪 Caso de Prueba
1. Agregar 3 alumnos diferentes.
2. Hacer clic en el botón **Contar** (sección Estadísticas).
3. **Resultado Esperado**: Un mensaje mostrando el total de alumnos, cuántos aprobaron y cuántos reprobaron.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA DEL CONTADOR]**

---

## 6. Método Mostrar Todos (`foreach`)

### 📘 Descripción
Para mostrar todos los elementos, se recorre el diccionario usando un bucle `foreach`. Cada elemento es un `KeyValuePair<TKey, TValue>`.

### 💻 Código Implementado
```csharp
foreach (var alumno in notasAlumnos)
{
    // Agregar fila a la tabla visual
    dt.Rows.Add(alumno.Key, alumno.Value, ObtenerEstado(alumno.Value));
}
```

### 🧪 Caso de Prueba
1. Asegurarse de tener varios alumnos registrados.
2. Hacer clic en **Mostrar Todos**.
3. **Resultado Esperado**: La tabla muestra la lista completa de alumnos.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA DE LA TABLA COMPLETA]**

---

## 7. Método Ordenar (`OrderBy` LINQ)

### 📘 Descripción
Los diccionarios no están ordenados por defecto. Usamos LINQ (`.OrderBy` o `.OrderByDescending`) para ordenarlos por Clave (Nombre) o Valor (Nota) antes de mostrarlos.

### 💻 Código Implementado
```csharp
// Ordenar por Nombre (Clave)
var ordenadoNombre = notasAlumnos.OrderBy(x => x.Key);

// Ordenar por Nota (Valor) descendente
var ordenadoNota = notasAlumnos.OrderByDescending(x => x.Value);
```

### 🧪 Caso de Prueba
1. Tener alumnos con nombres variados (Ana, Beto, Carlos).
2. Hacer clic en **Ordenar por Nombre**.
3. **Resultado Esperado**: La tabla se reordena alfabéticamente.

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA DE LA TABLA ORDENADA]**

---

## 8. Estadísticas (Métodos Extra)

### 📘 Descripción
Uso de métodos de extensión de LINQ sobre la colección de valores (`.Values`) para obtener información útil del grupo.

### 💻 Código Implementado
```csharp
double promedio = notasAlumnos.Values.Average();
double max = notasAlumnos.Values.Max();
double min = notasAlumnos.Values.Min();
```

### 🧪 Caso de Prueba
1. Hacer clic en **Calcular Estadísticas**.
2. **Resultado Esperado**: Se muestra el promedio, el mejor alumno (⭐) y el peor alumno (⭐).

> **[PEGAR AQUÍ TU CAPTURA DE PANTALLA DE LAS ESTADÍSTICAS]**
