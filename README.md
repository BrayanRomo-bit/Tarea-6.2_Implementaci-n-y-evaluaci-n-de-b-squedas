# Tarea 6.2: Implementación y Evaluación Empírica de Búsquedas

![.NET 10](https://img.shields.io/badge/.NET-10.0--windows-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-WinForms%20%2B%20CLI-239120?style=flat-square&logo=csharp)
![Algoritmos](https://img.shields.io/badge/Algoritmos-Secuencial%20%7C%20Binaria%20%7C%20Tabla%20Hash-1E5EAF?style=flat-square)
![Reporte PDF](https://img.shields.io/badge/Reporte-PDF%20Disponible-D64541?style=flat-square&logo=adobeacrobatreader)

> **Alumno:** Brayan Giovanni Tovar Romo · **Materia:** Estructura de Datos  
> **Reporte completo:** [`Reporte_Practica_6_2_Busquedas.md`](./Reporte_Practica_6_2_Busquedas.md) | [`Reporte_Practica_6_2_Busquedas.pdf`](./Reporte_Practica_6_2_Busquedas.pdf)

---

## 1. Objetivo de la Práctica

Implementar desde cero los algoritmos de **búsqueda secuencial**, **búsqueda binaria** y una **tabla hash con su función de dispersión**, y diseñar un experimento reproducible sobre conjuntos representativos de $N$ datos generados aleatoriamente para evaluar empíricamente:

- El **número de comparaciones** de clave requeridas por cada técnica.
- El **número de iteraciones** de ciclo ejecutadas en cada búsqueda.
- El **tiempo promedio de ejecución** ($\mu\text{s}$) y el comportamiento de dispersión bajo distintos tamaños $N$ y escenarios de consulta.

---

## 2. Resumen Ejecutivo de Hallazgos ($N = 100{,}000$, Escenario Mixto 50/50)

| Técnica Evaluada | Complejidad Teórica | Comparaciones Promedio | Iteraciones Promedio | Tiempo Promedio ($\mu\text{s}$) | Aceleración vs. Secuencial |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Búsqueda Secuencial** | $O(N)$ | `76,015.70` | `76,015.70` | `19.7651 µs` | `1×` (base) |
| **Búsqueda Binaria** | $O(\log_2 N)$ | `31.85` | `16.18` | `0.0639 µs` | **`309×` más rápida** |
| **Tabla Hash (Encadenamiento)** | $O(1 + \alpha)$ | **`0.95`** | **`0.95`** | **`0.0039 µs`** | **`5,068×` más rápida** |

---

## 3. Implementación y Arquitectura del Programa

La solución está desarrollada en **C# (.NET 10, Windows Forms)** con un motor experimental desacoplado que permite tanto la exploración interactiva con gráficas GDI+ en tiempo real como la exportación automatizada de métricas por línea de comandos (`--benchmark`).

```mermaid
flowchart LR
    A["Generador Aleatorio<br/>N enteros únicos (seed = 42)"] --> B["Arreglo Original<br/>O(1) preparación"]
    A --> C["Copia Ordenada<br/>Array.Sort · O(N log N)"]
    A --> D["Tabla Hash Propia<br/>h(k) = (k & 0x7FFFFFFF) % M<br/>M primo, α = 0.75"]
    B --> E["Búsqueda Secuencial"]
    C --> F["Búsqueda Binaria"]
    D --> G["Búsqueda Hash<br/>(Encadenamiento Separado)"]
    E & F & G --> H["Evaluación: Hits, Misses, Mixtas<br/>Comparaciones · Iteraciones · µs"]
```

### Estructura del Código Fuente

| Módulo | Responsabilidad |
| :--- | :--- |
| [`SearchAlgorithms.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Algorithms/SearchAlgorithms.cs) | Implementación instrumentada de `SequentialSearch` y `BinarySearch` iterativa. |
| [`HashTable.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Algorithms/HashTable.cs) | Tabla Hash propia (sin `Dictionary`) con **capacidad prima** $M \ge \lceil N / \alpha \rceil$, función de dispersión modular `h(k) = (k & 0x7FFFFFFF) % M` y **encadenamiento separado**. |
| [`ExperimentRunner.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Experiments/ExperimentRunner.cs) | Generación de datos aleatorios únicos, calentamiento JIT, evaluación multi-$N$ en 3 escenarios y exportación CSV. |
| [`SearchResult.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Models/SearchResult.cs) | Modelos de métricas individuales (`SearchResult`), agregadas (`ScenarioMetrics`) y de dispersión (`HashTableStats`). |
| [`Form1.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Form1.cs) | Interfaz gráfica WinForms con pestaña de búsqueda individual, histograma de cadenas hash y gráficas comparativas GDI+. |

### Criterios Exactos de Conteo (Comparaciones e Iteraciones)

1. **Búsqueda Secuencial:** Cada paso del ciclo `for` incrementa `iterations++` y evalúa `data[i] == target` (`comparisons++`).
2. **Búsqueda Binaria:** Cada iteración del ciclo `while (low <= high)` incrementa `iterations++`, calcula `mid` y realiza hasta 2 comparaciones de clave: primero `midValue == target` (`comparisons++`) y, si no coincide, `midValue < target` (`comparisons++`).
3. **Tabla Hash:** Se calcula la cubeta mediante `h(target)`. Luego se recorre la lista enlazada de la cubeta; cada nodo inspeccionado suma `iterations++` y `comparisons++` (`node.Key == target`). Si la cubeta está vacía, la ausencia se confirma con **0 comparaciones de clave**.

---

## 4. Diseño del Experimento Empírico

- **Tamaños evaluados ($N$):** `1,000`, `5,000`, `10,000`, `25,000`, `50,000` y `100,000` enteros únicos generados aleatoriamente en $[1, 10N]$ con semilla fija `42`.
- **Consultas por escenario ($Q$):** `1,000` consultas por tamaño y algoritmo.
- **Escenarios evaluados:**
  - **Exitosas (Hits):** `1,000` claves presentes elegidas aleatoriamente del conjunto.
  - **Fallidas (Misses):** `1,000` claves verificadas como inexistentes en el conjunto.
  - **Mixtas (50/50):** `500` claves existentes y `500` inexistentes mezcladas aleatoriamente (Fisher–Yates).
- **Entorno de medición:** Binario compilado en **.NET 10 Release** con calentamiento previo de JIT y múltiples repeticiones normalizadas para aislar jitter del temporizador. Los datos crudos generados se encuentran en [`docs/data/benchmark_results.csv`](./docs/data/benchmark_results.csv) y [`docs/data/hash_stats.csv`](./docs/data/hash_stats.csv).

---

## 5. Resultados Empíricos

### 5.1 Comparaciones Promedio y Tiempo por Tamaño $N$ (Escenario Mixto 50/50)

| $N$ | Secuencial Comp. | Secuencial Tiempo | Binaria Comp. | Binaria Iter. | Binaria Tiempo | Hash Comp. | Hash Tiempo |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1,000** | `750.21` | `0.3738 µs` | `18.43` | `9.46` | `0.0334 µs` | `0.996` | `0.0040 µs` |
| **5,000** | `3,774.36` | `1.4000 µs` | `23.23` | `11.87` | `0.0444 µs` | `1.006` | `0.0049 µs` |
| **10,000** | `7,529.14` | `2.4439 µs` | `25.13` | `12.81` | `0.0538 µs` | `0.963` | `0.0041 µs` |
| **25,000** | `18,902.74` | `5.0618 µs` | `27.96` | `14.23` | `0.0528 µs` | `0.975` | `0.0037 µs` |
| **50,000** | `37,472.81` | `9.6447 µs` | `29.86` | `15.18` | `0.0595 µs` | `0.994` | `0.0038 µs` |
| **100,000** | `76,015.70` | `19.7651 µs` | `31.85` | `16.18` | `0.0639 µs` | `0.953` | `0.0039 µs` |

<p align="center">
  <img src="./docs/charts/comparaciones_vs_n.png" alt="Comparaciones Promedio vs N" width="880" />
</p>

<p align="center">
  <img src="./docs/charts/tiempo_vs_n.png" alt="Tiempo Promedio vs N" width="880" />
</p>

### 5.2 Comparativa por Escenario para $N = 100{,}000$

| Escenario | Algoritmo | Comp. Mín | Comp. Promedio | Comp. Máx | Iter. Promedio | Tiempo Promedio |
| :--- | :--- | :---: | :---: | :---: | :---: | :---: |
| **Exitosas (Hits)** | Búsqueda Secuencial | `1` | `51,372.43` | `99,941` | `51,372.43` | `13.0315 µs` |
| **Exitosas (Hits)** | Búsqueda Binaria | `13` | `30.42` | `33` | `15.71` | `0.0670 µs` |
| **Exitosas (Hits)** | Tabla Hash | `1` | `1.33` | `5` | `1.33` | `0.0038 µs` |
| **Fallidas (Misses)** | Búsqueda Secuencial | `100,000` | `100,000.00` | `100,000` | `100,000.00` | `25.7238 µs` |
| **Fallidas (Misses)** | Búsqueda Binaria | `32` | `33.34` | `34` | `16.67` | `0.0706 µs` |
| **Fallidas (Misses)** | Tabla Hash | `0` | `0.63` | `4` | `0.63` | `0.0038 µs` |
| **Mixtas (50/50)** | Búsqueda Secuencial | `1` | `76,015.70` | `100,000` | `76,015.70` | `19.7651 µs` |
| **Mixtas (50/50)** | Búsqueda Binaria | `15` | `31.85` | `34` | `16.18` | `0.0639 µs` |
| **Mixtas (50/50)** | Tabla Hash | `0` | `0.95` | `5` | `0.95` | `0.0039 µs` |

<p align="center">
  <img src="./docs/charts/escenarios_n100k.png" alt="Comparaciones por Escenario N=100,000" width="880" />
</p>

### 5.3 Calidad de Dispersión de la Tabla Hash ($\alpha \approx 0.75$)

| $N$ | Capacidad Prima $M$ | $\alpha$ Real | Colisiones al Insertar | Cubetas Vacías | Longitud Máx. Cadena | Longitud Prom. Cadena | Build Hash | Sort Binaria |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1,000** | `1,361` | `0.7348` | `256` | `45.33%` | `4` | `1.344` | `0.05 ms` | `0.03 ms` |
| **5,000** | `6,673` | `0.7493` | `1,350` | `45.30%` | `5` | `1.370` | `0.20 ms` | `0.19 ms` |
| **10,000** | `13,337` | `0.7498` | `2,734` | `45.52%` | `5` | `1.376` | `0.39 ms` | `0.41 ms` |
| **25,000** | `33,343` | `0.7498` | `6,833` | `45.51%` | `6` | `1.376` | `3.16 ms` | `1.12 ms` |
| **50,000** | `66,683` | `0.7498` | `13,682` | `45.54%` | `6` | `1.377` | `1.17 ms` | `2.38 ms` |
| **100,000** | `133,337` | `0.7500` | `27,233` | `45.43%` | `6` | `1.374` | `5.05 ms` | `14.91 ms` |

---

## 6. Conclusiones Empíricas

1. **Confirmación experimental de las cotas asintóticas:** Al escalar $N$ en un factor de **100×** (de `1,000` a `100,000`), las comparaciones promedio en escenario mixto aumentaron **101.3×** en búsqueda secuencial (`750.21` $\rightarrow$ `76,015.70`), apenas **1.73×** en búsqueda binaria (`18.43` $\rightarrow$ `31.85`), y se mantuvieron prácticamente invariantes alrededor de **~0.95–1.01** en la tabla hash.
2. **Ventaja decisiva en búsquedas fallidas:** En `Misses` con $N = 100{,}000$, la búsqueda secuencial siempre recorre la totalidad del arreglo (`100,000` comparaciones) y la binaria alcanza el fondo del árbol de decisión (`33.34` comparaciones promedio). La tabla hash promedió **0.627 comparaciones**, ya que el `45.43%` de las cubetas se encontraban vacías y descartaron la clave inmediatamente sin recorrer nodos.
3. **Dispersión uniforme verificada:** Para $\alpha = 0.75$, el modelo teórico de Poisson predice $e^{-0.75} \approx 47.24\%$ de cubetas vacías y una longitud esperada en cubetas ocupadas de $\alpha / (1 - e^{-\alpha}) \approx 1.422$. Los valores medidos (`45.43%` vacías, promedio `1.374` y máximo absoluto de `6` nodos sobre `100,000` elementos) demuestran que la función modular sobre capacidad prima evita agrupamientos (*clustering*).
4. **Criterio práctico de selección:**
   - **Búsqueda Secuencial:** Adecuada únicamente para conjuntos pequeños ($N \le 1{,}000$) o arreglos que se consultan una sola vez sin amortizar ordenamiento.
   - **Búsqueda Binaria:** Óptima cuando se requiere bajo uso de memoria adicional ($O(1)$) o consultas por rango/ordenamiento, logrando ~`16` iteraciones incluso para `100,000` registros (con `14.91 ms` de ordenamiento previo).
   - **Tabla Hash:** La mejor alternativa para búsquedas exactas frecuentes de baja latencia ($O(1)$), superando en **5,068×** el tiempo de la búsqueda secuencial y en **16.4×** el de la búsqueda binaria a costa de memoria adicional para las cubetas y nodos.

---

## 7. Cómo Compilar y Ejecutar

```powershell
# Compilar en modo Release
dotnet build -c Release

# Ejecutar la aplicación gráfica (Windows Forms)
dotnet run --project "Tarea 6.2_Implementación y evaluación de búsquedas\Tarea 6.2_Implementación y evaluación de búsquedas.csproj" -c Release

# Reproducir los CSV del experimento empírico desde consola
dotnet run --project "Tarea 6.2_Implementación y evaluación de búsquedas\Tarea 6.2_Implementación y evaluación de búsquedas.csproj" -c Release -- --benchmark --out "docs\data"
```
