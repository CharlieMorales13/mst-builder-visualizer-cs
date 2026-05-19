# MST Visualizer — Graph Builder & Prim's Algorithm Simulator

Aplicación de escritorio para construir grafos ponderados y visualizar el recorrido del árbol de expansión mínima (MST) usando el algoritmo de Prim, con un modo de quiz interactivo para validar el aprendizaje.

---

## Stack técnico

| Componente | Detalle |
|---|---|
| Lenguaje | C# 10 |
| Framework | .NET 6 (Windows) |
| UI | Windows Forms (WinForms) |
| IDE | Visual Studio 2022 |
| Target OS | Windows |

---

## Estructura del proyecto

```
WinFormsApp1/
├── Program.cs              # Entry point — inicia Form2
├── Form2.cs / .Designer.cs # Pantalla de inicio (splash)
├── Form1.cs / .Designer.cs # Canvas principal del grafo
├── Node.cs                 # Modelo de vértice
├── Edge.cs                 # Modelo de arista
├── CreateEdgeForm.cs       # Diálogo: crear arista entre dos nodos
├── SelectNodeForm.cs       # Diálogo: seleccionar nodo inicial de Prim
└── Resources/
    ├── imagen.jpg          # Imagen splash
    └── Sin título-1.png    # Imagen título
```

---

## Funcionalidades

### Constructor de grafo

| Acción | Control |
|---|---|
| Activar modo inserción | Botón "Insertar nodos" |
| Insertar nodo | Click izquierdo en el canvas (en modo inserción) |
| Mover nodo | Click izquierdo + arrastrar (fuera de modo inserción) |
| Activar modo eliminación | Botón "Eliminar nodos" |
| Eliminar nodo | Click izquierdo sobre un nodo (en modo eliminación) |
| Crear arista | Click derecho sobre un nodo → diálogo de arista |
| Limpiar canvas | Botón "Limpiar todo" |
| Generar grafo aleatorio | Botón "Generar grafo aleatorio" |

El diálogo de arista (`CreateEdgeForm`) permite elegir el nodo destino de una lista y asignar un peso entero.

### Algoritmo de Prim (MST)

- Botón **"Generar MST"** abre `SelectNodeForm` para elegir el nodo inicial.
- El algoritmo recorre el grafo con una cola de prioridad (min-heap sobre el peso de la arista).
- Cada arista del MST se dibuja en **rojo** sobre el canvas.
- Cada cierto número de pasos el quiz interrumpe el recorrido y pregunta al usuario cuál será el siguiente nodo visitado.
- Las respuestas correctas suman **+10 puntos** al marcador visible en la parte inferior.
- Botón **"Reiniciar recorrido"** reanuda el temporizador de refresco del canvas.

### Grafo aleatorio

Genera entre 5 y 7 nodos en posiciones aleatorias dentro del canvas, conectados con `n-1` aristas de peso entre 1 y 9, y ejecuta Prim automáticamente desde el primer nodo.

---

## Modelo de datos

### `Node`

```
Label     : string   — nombre del nodo ("Node 1", "Node 2", …)
Location  : Point    — posición en píxeles dentro del canvas
Edges     : List<Edge> — aristas adyacentes (incluye ambas direcciones)
Size      : Size     — tamaño del círculo (30×30 px por defecto)
Color     : Color    — color de relleno del círculo
```

### `Edge`

```
Node1   : Node  — nodo origen
Node2   : Node  — nodo destino
Weight  : int   — peso de la arista
```

Las aristas son lógicamente **no dirigidas**: al crear una arista A→B se generan dos objetos `Edge` (A→B en `A.Edges` y B→A en `B.Edges`) para que Prim pueda recorrer en ambas direcciones.

---

## Implementación del algoritmo de Prim

```
Entrada : nodo inicial (startNode)
Salida  : lista de aristas que forman el MST

1. Marcar startNode como visitado
2. Encolar todas las aristas de startNode en la cola de prioridad (clave = peso)
3. Mientras la cola no esté vacía:
   a. Extraer la arista de menor peso
   b. Si Node2 no fue visitado:
      - Agregar arista al MST
      - Marcar Node2 como visitado
      - Encolar las aristas de Node2 cuyo Node2 no esté visitado
4. Retornar lista de aristas MST
```

Usa `PriorityQueue<Edge, int>` de .NET 6 (min-heap nativo).

---

## Bugs conocidos

| # | Descripción | Ubicación |
|---|---|---|
| 1 | `Pen.Dispose()` en `RemoveEdge` lanza `NullReferenceException` porque `Pen` nunca se asigna | `Edge.cs` |
| 2 | `ButtonClear_Click` borra `nodes` pero no `edges`, dejando referencias colgantes | `Form1.cs` |
| 3 | Las aristas creadas manualmente nunca se agregan a la lista `edges` de `Form1`, por lo que `EdgeExists` no las detecta | `CreateEdgeForm.cs` |
| 4 | El quiz de Prim muestra el diálogo solo en iteraciones pares; en las impares lee un `ComboBox` no inicializado | `Form1.cs – Prim()` |
| 5 | `Thread.Sleep(1500)` bloquea el hilo UI durante la animación del MST | `Form1.cs – Prim()` |
| 6 | "Reiniciar recorrido" solo reactiva el timer; no limpia las aristas rojas ni resetea el puntaje | `Form1.cs` |
| 7 | Al cerrar `Form1` se crea una nueva instancia de `Form2`, y `Form2` crea una nueva instancia oculta de `Form1`; cada ciclo acumula instancias en memoria | `Form1.cs / Form2.cs` |

---

## Cómo ejecutar

1. Abrir `WinFormsApp1.sln` en Visual Studio 2022.
2. Seleccionar configuración **Debug** o **Release**.
3. Ejecutar con `F5` o el botón "Start".
4. La aplicación inicia en la pantalla de splash (`Form2`); presionar **"Empezar"** para acceder al canvas.

Requiere **.NET 6 Desktop Runtime** instalado en el sistema.
