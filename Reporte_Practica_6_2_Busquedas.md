# Práctica 6.2: Implementación y Evaluación Empírica de Algoritmos de Búsqueda

| Campo | Detalle |
| :--- | :--- |
| **Nombre** | Brayan Giovanni Tovar Romo |
| **Materia** | Estructura de Datos |
| **Práctica** | 6.2 — Práctica de Programación: Implementación y evaluación empírica de búsquedas |
| **Entorno** | C# · .NET 10 (`net10.0-windows`, Windows Forms y CLI) |
| **Experimento** | $N \in \{1{,}000;\ 5{,}000;\ 10{,}000;\ 25{,}000;\ 50{,}000;\ 100{,}000\}$ · $Q = 1{,}000$ consultas/escenario |

> **Versión en PDF:** [`Reporte_Practica_6_2_Busquedas.pdf`](./Reporte_Practica_6_2_Busquedas.pdf)

---

## Resumen Ejecutivo ($N = 100{,}000$, Escenario Mixto 50/50)

| Técnica Evaluada | Complejidad Teórica | Comparaciones Promedio | Iteraciones Promedio | Tiempo Promedio | Aceleración vs. Secuencial |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **Búsqueda Secuencial** | $O(N)$ | `76,015.70` | `76,015.70` | `19.7651 µs` | `1×` (base) |
| **Búsqueda Binaria** | $O(\log_2 N)$ | `31.85` | `16.18` | `0.0639 µs` | **`309×` más rápida** |
| **Tabla Hash (Encadenamiento)** | $O(1 + \alpha)$ | **`0.95`** | **`0.95`** | **`0.0039 µs`** | **`5,068×` más rápida** |

---

## 1. Objetivo y Alcance

Implementar desde cero tres estrategias fundamentales de recuperación de información —**búsqueda secuencial**, **búsqueda binaria** y una **tabla hash con función de dispersión modular y encadenamiento separado**— e instrumentar un experimento reproducible que mida empíricamente:

- El número exacto de **comparaciones** de clave requeridas por cada técnica.
- El número de **iteraciones** de ciclo ejecutadas.
- El **tiempo promedio de ejecución** ($\mu\text{s}$) y la calidad de dispersión sobre conjuntos representativos de $N$ enteros generados aleatoriamente.

---

## 2. Marco Teórico e Implementación

| Técnica | Precondición | Mejor Caso | Caso Promedio | Peor Caso | Memoria Extra |
| :--- | :--- | :---: | :---: | :---: | :---: |
| **Búsqueda Secuencial** | Ninguna (arreglo desordenado) | $O(1)$ | $O(N)$ — $\approx N/2$ | $O(N)$ — $N$ comp. | $O(1)$ |
| **Búsqueda Binaria** | Arreglo ordenado ascendente | $O(1)$ | $O(\log_2 N)$ | $O(\log_2 N)$ | $O(1)$ iterativa |
| **Tabla Hash (Encadenamiento)** | Construcción previa $O(N)$ | $O(1)$ | $O(1 + \alpha)$ | $O(N)$ si todas colisionan | $O(N + M)$ |

### Criterios de Instrumentación en Código

1. **Búsqueda Secuencial ([`SearchAlgorithms.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Algorithms/SearchAlgorithms.cs)):** Recorre el arreglo original desde el índice `0` hasta `N - 1`. Cada elemento inspeccionado suma `1` iteración y `1` comparación (`data[i] == target`).
2. **Búsqueda Binaria ([`SearchAlgorithms.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Algorithms/SearchAlgorithms.cs)):** Opera sobre una copia ordenada (`Array.Sort`). Cada paso del ciclo `while (low <= high)` suma `1` iteración y hasta `2` comparaciones de clave: primero igualdad (`midValue == target`) y, si no coincide, orden relativo (`midValue < target`).
3. **Tabla Hash ([`HashTable.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Algorithms/HashTable.cs)):** Implementación propia con resolución de colisiones por listas enlazadas (*encadenamiento separado*) sin usar `Dictionary<K,V>`. La capacidad $M$ se calcula como el siguiente **número primo** $\ge \lceil N / \alpha \rceil$ con $\alpha = 0.75$, y la función de dispersión utiliza el método de la división: `h(k) = (k & 0x7FFFFFFF) % M`. Cada nodo visitado en la cubeta suma `1` iteración y `1` comparación; si la cubeta está vacía, registra `0` comparaciones.

```mermaid
flowchart LR
    A["Generador Aleatorio<br/>N enteros únicos (seed = 42)"] --> B["Arreglo Original<br/>O(1) preparación"]
    A --> C["Copia Ordenada<br/>Array.Sort · O(N log N)"]
    A --> D["Tabla Hash Propia<br/>h(k) = (k & 0x7FFFFFFF) % M<br/>M primo, α = 0.75"]
    B --> E["Búsqueda Secuencial"]
    C --> F["Búsqueda Binaria"]
    D --> G["Búsqueda Hash<br/>(Encadenamiento Separado)"]
    E & F & G --> H["Métricas: Comparaciones · Iteraciones · µs"]
```

---

## 3. Diseño del Experimento Empírico

Se ejecutó el módulo [`ExperimentRunner.cs`](./Tarea%206.2_Implementación%20y%20evaluación%20de%20búsquedas/Experiments/ExperimentRunner.cs) compilado en modo **.NET 10 Release** (con calentamiento previo del compilador JIT) utilizando una semilla determinista (`seed = 42`) para generar $N$ enteros únicos aleatorios en $[1, 10N]$ a través de seis tamaños representativos: **`1,000`**, **`5,000`**, **`10,000`**, **`25,000`**, **`50,000`** y **`100,000`**. Para cada $N$ se evaluaron $Q = 1{,}000$ consultas en tres escenarios:

- **Exitosas (Hits):** `1,000` claves seleccionadas aleatoriamente dentro del conjunto generado.
- **Fallidas (Misses):** `1,000` claves verificadas como ausentes del conjunto (peor caso para búsqueda secuencial y binaria).
- **Mixtas (50/50):** `500` consultas exitosas y `500` fallidas mezcladas aleatoriamente mediante Fisher–Yates.

Datos crudos exportados en [`docs/data/benchmark_results.csv`](./docs/data/benchmark_results.csv) y [`docs/data/hash_stats.csv`](./docs/data/hash_stats.csv).

---

## 4. Resultados Empíricos (Escenario Mixto 50/50)

| $N$ | Sec. Comp. | Sec. Tiempo | Bin. Comp. | Bin. Iter. | Bin. Tiempo | Hash Comp. | Hash Tiempo |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1,000** | `750.21` | `0.3738 µs` | `18.43` | `9.46` | `0.0334 µs` | `0.996` | `0.0040 µs` |
| **5,000** | `3,774.36` | `1.4000 µs` | `23.23` | `11.87` | `0.0444 µs` | `1.006` | `0.0049 µs` |
| **10,000** | `7,529.14` | `2.4439 µs` | `25.13` | `12.81` | `0.0538 µs` | `0.963` | `0.0041 µs` |
| **25,000** | `18,902.74` | `5.0618 µs` | `27.96` | `14.23` | `0.0528 µs` | `0.975` | `0.0037 µs` |
| **50,000** | `37,472.81` | `9.6447 µs` | `29.86` | `15.18` | `0.0595 µs` | `0.994` | `0.0038 µs` |
| **100,000** | `76,015.70` | `19.7651 µs` | `31.85` | `16.18` | `0.0639 µs` | `0.953` | `0.0039 µs` |

<p align="center">
  <img src="./docs/charts/comparaciones_vs_n.png" alt="Comparaciones Promedio vs Tamaño N" width="880" />
</p>

<p align="center">
  <img src="./docs/charts/tiempo_vs_n.png" alt="Tiempo Promedio por Búsqueda vs Tamaño N" width="880" />
</p>

---

## 5. Desglose por Escenario para $N = 100{,}000$

| Escenario | Algoritmo | Comp. Mín | Comp. Prom | Comp. Máx | Iter. Prom | Tiempo Prom |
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
  <img src="./docs/charts/escenarios_n100k.png" alt="Comparaciones Promedio por Escenario N=100,000" width="880" />
</p>

---

## 6. Evaluación de la Función de Dispersión (Tabla Hash, $\alpha = 0.75$)

| $N$ | Capacidad $M$ | $\alpha$ Real | Colisiones | Cubetas Vacías | Cadena Máx | Cadena Prom | Build Hash | Sort Binaria |
| :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **1,000** | `1,361` | `0.7348` | `256` | `45.33%` | `4` | `1.344` | `0.05 ms` | `0.03 ms` |
| **5,000** | `6,673` | `0.7493` | `1,350` | `45.30%` | `5` | `1.370` | `0.20 ms` | `0.19 ms` |
| **10,000** | `13,337` | `0.7498` | `2,734` | `45.52%` | `5` | `1.376` | `0.39 ms` | `0.41 ms` |
| **25,000** | `33,343` | `0.7498` | `6,833` | `45.51%` | `6` | `1.376` | `3.16 ms` | `1.12 ms` |
| **50,000** | `66,683` | `0.7498` | `13,682` | `45.54%` | `6` | `1.377` | `1.17 ms` | `2.38 ms` |
| **100,000** | `133,337` | `0.7500` | `27,233` | `45.43%` | `6` | `1.374` | `5.05 ms` | `14.91 ms` |

> **Validación estadística de la dispersión:** Bajo una función de dispersión uniforme con factor de carga $\alpha = 0.75$, la distribución de Poisson predice $e^{-0.75} \approx 47.24\%$ de cubetas vacías y una longitud promedio de cadena no vacía de $\alpha / (1 - e^{-\alpha}) \approx 1.422$. Los datos medidos (`45.43%` cubetas vacías, longitud promedio `1.374` y cadena máxima de solo `6` nodos en $N = 100{,}000$) confirman que el módulo sobre capacidad prima distribuyó las claves de forma casi óptima.

---

## 7. Conclusiones Empíricas

1. **Crecimiento lineal vs. logarítmico vs. constante:** Al incrementar $N$ de `1,000` a `100,000` (`100×` más datos), las comparaciones promedio en escenario mixto crecieron **`101.3×`** en búsqueda secuencial (de `750.2` a `76,015.7`), apenas **`1.73×`** en búsqueda binaria (de `18.43` a `31.85`) y permanecieron constantes (**`~0.95–1.01`**) en la tabla hash.
2. **Impacto en tiempo real de ejecución:** Para $N = 100{,}000$ en búsquedas mixtas, la búsqueda binaria resultó **`309×`** más rápida que la secuencial (`0.0639 µs` vs `19.7651 µs`), y la tabla hash fue **`5,068×`** más rápida que la secuencial y **`16.4×`** más rápida que la binaria (`0.0039 µs`).
3. **Comportamiento en búsquedas fallidas:** La búsqueda secuencial siempre inspecciona los $N$ elementos (`100,000` comparaciones en $N = 100{,}000$). En cambio, la tabla hash redujo sus comparaciones promedio en fallidas a **`0.627`** (menor incluso que en exitosas, `1.331`), porque aproximadamente `45.4%` de las cubetas están vacías y descartan la presencia en `0` comparaciones.
4. **Costo de preparación y criterio de uso:** Para pocas búsquedas sobre arreglos pequeños ($N \le 1{,}000$) que cambian constantemente, la búsqueda secuencial evita costos de ordenamiento o memoria extra. Cuando se requieren búsquedas por rango o mínimo consumo de memoria, la búsqueda binaria ofrece $O(\log N)$ con bajo costo de ordenamiento (`14.91 ms` para `100,000` datos). Para búsquedas exactas frecuentes de alta velocidad, la tabla hash es indiscutiblemente superior.
