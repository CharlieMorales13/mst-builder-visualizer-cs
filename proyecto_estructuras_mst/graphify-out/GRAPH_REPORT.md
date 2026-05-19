# Graph Report - C:\Users\Carlos\Downloads\proyecto_estructuras_mst\proyecto_estructuras_mst  (2026-05-19)

## Corpus Check
- Corpus is ~11,808 words - fits in a single context window. You may not need a graph.

## Summary
- 117 nodes · 133 edges · 16 communities (12 shown, 4 thin omitted)
- Extraction: 92% EXTRACTED · 8% INFERRED · 0% AMBIGUOUS · INFERRED: 10 edges (avg confidence: 0.9)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- [[_COMMUNITY_Form1 Event Handlers|Form1 Event Handlers]]
- [[_COMMUNITY_Form Navigation and Controls|Form Navigation and Controls]]
- [[_COMMUNITY_Edge Management and MST Algorithm|Edge Management and MST Algorithm]]
- [[_COMMUNITY_UI Designer Components|UI Designer Components]]
- [[_COMMUNITY_Node Data Model|Node Data Model]]
- [[_COMMUNITY_Splash Screen Image|Splash Screen Image]]
- [[_COMMUNITY_Edge Data Model|Edge Data Model]]
- [[_COMMUNITY_App Resources|App Resources]]
- [[_COMMUNITY_Title Card Image|Title Card Image]]
- [[_COMMUNITY_Application Entry Point|Application Entry Point]]
- [[_COMMUNITY_Graph Rendering|Graph Rendering]]
- [[_COMMUNITY_Assembly Metadata|Assembly Metadata]]

## God Nodes (most connected - your core abstractions)
1. `Form1` - 27 edges
2. `Form1 (Main Graph Canvas)` - 10 edges
3. `CreateEdgeForm` - 9 edges
4. `Node (Graph Vertex)` - 7 edges
5. `Form1` - 5 edges
6. `Form2` - 5 edges
7. `Form2` - 5 edges
8. `SelectNodeForm` - 5 edges
9. `Edge (Graph Edge)` - 5 edges
10. `Prim Algorithm (MST Interactive Traversal)` - 5 edges

## Surprising Connections (you probably didn't know these)
- `Form1` --references--> `Button`  [EXTRACTED]
  Form1.cs → Form2.Designer.cs
- `CreateEdgeForm` --references--> `Node`  [EXTRACTED]
  CreateEdgeForm.cs → Form1.cs
- `CreateEdgeForm` --references--> `Point`  [EXTRACTED]
  CreateEdgeForm.cs → Form1.cs
- `CreateEdgeForm` --references--> `ComboBox`  [EXTRACTED]
  CreateEdgeForm.cs → SelectNodeForm.cs
- `Form1` --references--> `List`  [EXTRACTED]
  Form1.cs → SelectNodeForm.cs

## Hyperedges (group relationships)
- **Core Graph Data Model** — node_Node, edge_Edge, form1_Form1 [EXTRACTED 1.00]
- **Prim MST Algorithm Subsystem** — form1_Prim, form1_Primalg, form1_DrawEdge, form1_EdgeExists, selectnodeform_SelectNodeForm [EXTRACTED 1.00]
- **Graph Rendering Subsystem** — form1_OnPaint, node_DrawNode, edge_DrawEdge, form1_DrawEdge [EXTRACTED 1.00]
- **Application Form Navigation Flow** — program_Program, form2_Form2, form1_Form1 [EXTRACTED 1.00]
- **Edge Creation Subsystem** — createedgeform_CreateEdgeForm, createedgeform_CreateEdge, node_Node, edge_Edge [EXTRACTED 1.00]
- **MST Simulator Project Authorship at Universidad AnÃ¡huac Oaxaca** — imagen_simulator_project, imagen_author_carlos, imagen_author_hector, imagen_universidad_anahuac [EXTRACTED 1.00]
- **MST Simulator Project Authorship at Universidad AnÃ¡huac Oaxaca** — sin_titulo_1_mst_simulator, sin_titulo_1_author_carlos, sin_titulo_1_author_hector, sin_titulo_1_universidad_anahuac [EXTRACTED 1.00]

## Communities (16 total, 4 thin omitted)

### Community 0 - "Form1 Event Handlers"
Cohesion: 0.11
Nodes (5): bool, int, Timer, Form1, WinFormsApp1

### Community 1 - "Form Navigation and Controls"
Cohesion: 0.11
Nodes (13): ComboBox, Form, Form1, List, Node, Point, TextBox, CreateEdgeForm (+5 more)

### Community 2 - "Edge Management and MST Algorithm"
Cohesion: 0.15
Nodes (20): CreateEdge (Edge Construction Method), CreateEdgeForm (Add Edge Dialog), Edge (Graph Edge), Edge.RemoveEdge (Edge Self-removal), DrawEdge (Thread-safe Edge Renderer), EdgeExists (Duplicate Edge Check), Form1 (Main Graph Canvas), Form1_MouseDown (Node Insert/Delete/Select) (+12 more)

### Community 3 - "UI Designer Components"
Cohesion: 0.15
Nodes (7): Button, IContainer, Label, Form1, WinFormsApp1, Form2, WinFormsApp1

### Community 5 - "Splash Screen Image"
Cohesion: 0.6
Nodes (6): Carlos Antonio Gomez Morales, Hector MartinÃ©z Reyes, Minimum Spanning Tree Algorithm, MST Algorithm Simulator Project, MST Simulator Splash Screen, Universidad AnÃ¡huac Oaxaca

### Community 7 - "App Resources"
Cohesion: 0.4
Nodes (4): CultureInfo, Resources, WinFormsApp1.Properties, ResourceManager

### Community 8 - "Title Card Image"
Cohesion: 0.7
Nodes (5): Carlos Antonio Gomez Morales, Hector MartinÃ©z Reyes, Minimum Spanning Tree Algorithm Simulator, Splash Screen - Minimum Spanning Tree Algorithm Simulator, Universidad AnÃ¡huac Oaxaca

### Community 10 - "Graph Rendering"
Cohesion: 0.67
Nodes (3): Edge.DrawEdge (Edge Visual Renderer), OnPaint (Graph Canvas Renderer), DrawNode (Node Visual Renderer)

## Knowledge Gaps
- **26 isolated node(s):** `WinFormsApp1`, `TextBox`, `WinFormsApp1`, `WinFormsApp1`, `bool` (+21 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **4 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Form1` connect `Form1 Event Handlers` to `Form Navigation and Controls`, `UI Designer Components`?**
  _High betweenness centrality (0.196) - this node is a cross-community bridge._
- **Why does `Button` connect `UI Designer Components` to `Form1 Event Handlers`?**
  _High betweenness centrality (0.081) - this node is a cross-community bridge._
- **What connects `WinFormsApp1`, `TextBox`, `WinFormsApp1` to the rest of the system?**
  _26 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Form1 Event Handlers` be split into smaller, more focused modules?**
  _Cohesion score 0.11 - nodes in this community are weakly interconnected._
- **Should `Form Navigation and Controls` be split into smaller, more focused modules?**
  _Cohesion score 0.11 - nodes in this community are weakly interconnected._