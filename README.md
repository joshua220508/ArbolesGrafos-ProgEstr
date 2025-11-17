Innovatec
Descripción del Proyecto

Innovatec es una aplicación de escritorio desarrollada en C# con Windows Forms que permite gestionar un árbol jerárquico de nodos y un sistema de rutas de edificios usando grafos ponderados y no dirigidos. El proyecto tiene dos partes principales:

Gestión de nodos (Árbol/TreeView):
Permite agregar, eliminar y recorrer nodos jerárquicos dentro de un TreeView, representando la estructura de un parque o sistema jerárquico de elementos.

Sistema de rutas (Grafo de edificios):
Permite gestionar edificios y sus conexiones, calcular rutas más cortas, validar la conexidad y mostrar gráficamente las conexiones entre ellos.

Funcionalidades
Parte A: Árbol de Nodos

Agregar nodos con Enter: Permite agregar nodos hijos a un nodo seleccionado sin usar botones adicionales.

Eliminar nodos: Se puede eliminar cualquier nodo que no sea el nodo raíz mediante un ContextMenuStrip.

Recorridos del árbol:

Preorden: Se recorre primero el nodo padre y luego sus hijos.

Postorden: Se recorren primero los hijos y luego el nodo padre.

Nivel: Muestra los nodos junto a su nivel en la jerarquía.

Contar nodos: Devuelve el número total de nodos en el árbol.

Buscador: Resalta nodos que contienen un texto específico en amarillo.

Parte B: Grafo — Sistema de Rutas del Parque

Agregar edificios: Se pueden crear nuevos edificios y automáticamente se agregan a todos los ComboBox relacionados.

Agregar conexiones: Se agregan distancias entre edificios, representando un grafo no dirigido y ponderado.

Mostrar conexiones: Se visualizan todas las rutas con su respectiva distancia.

Validar conexiones: Indica si el grafo es conexo, es decir, si todos los edificios están conectados.

Buscar ruta más corta: Calcula la ruta más corta entre dos edificios usando Dijkstra.

Ejemplo de grafo:

Edificios: A, B, C

Conexiones:

A ↔ B (50 m)

A ↔ C (30 m)

B ↔ C (20 m)
