# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```powershell
# Run the app
dotnet run --project WinFormsApp1/WinFormsApp1.csproj

# Build only
dotnet build WinFormsApp1/WinFormsApp1.csproj
```

Target framework is `net6.0-windows`. The .NET 10 SDK is installed locally and emits nullability warnings (CS8618, CS8622, CS8625) — these are pre-existing and harmless, do not fix them unless asked.

There are no tests in this project.

## Architecture

Single WinForms solution. Entry point is `Program.cs → Form2 (splash) → Form1 (main canvas)`.

**Data model** — `Node` owns a `List<Edge>`. Edges are stored bidirectionally: creating an A↔B edge produces two `Edge` objects (`A→B` in `A.Edges`, `B→A` in `B.Edges`). `Form1` also maintains a separate top-level `List<Edge> edges` used only by `EdgeExists()` and random graph generation — manual edges created via `CreateEdgeForm` are never added to this list (known bug).

**Rendering** — `Form1` uses a 50ms `Timer` to call `this.Refresh()`, which triggers `OnPaint`. All drawing happens in `Node.DrawNode` and `Edge.DrawEdge` via `Graphics`. MST edges are drawn red by calling `CreateGraphics().DrawLine` directly from `Prim()` outside the paint cycle — this is intentional legacy behavior, not a pattern to follow.

**Prim's algorithm** — implemented in `Form1.Prim()`. Uses `PriorityQueue<Edge, int>` (min-heap on weight). Interleaves a quiz dialog every other edge. There is also a `Primalg()` method that handles disconnected graphs and returns the MST edges without the quiz — it is unused by the UI buttons.

**Form lifecycle** — `Form1.Form1_FormClosing` creates a new `Form2` instance; `Form2` constructor creates a hidden `Form1`. This circular pattern is a known bug that leaks instances on each close cycle.

## Known Bugs (do not silently fix without being asked)

1. `Edge.RemoveEdge` calls `Pen.Dispose()` — `Pen` is never assigned → `NullReferenceException` when deleting a node with edges.
2. `ButtonClear_Click` clears `nodes` but not `edges`.
3. Manual edges from `CreateEdgeForm` are not added to `Form1.edges`, breaking `EdgeExists()` for manual graphs.
4. `Prim()` quiz logic: dialog shows only on even iterations; odd iterations read an unshown `ComboBox`.
5. `Thread.Sleep(1500)` is called on the UI thread inside `Prim()`.
6. "Reiniciar recorrido" only restarts the timer — does not clear red MST edges or reset the score.
7. `Form1` ↔ `Form2` circular instantiation leaks instances on every close.
