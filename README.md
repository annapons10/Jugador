# Práctica 6.2 - Pruebas Unitarias con Visual Studio

## Descripción
Práctica de la asignatura **Entornos de Desarrollo** del ciclo formativo DAW.  
Construcción de una clase y sus pruebas unitarias en **C# con Visual Studio**.

---

## Estructura del proyecto
---

## Clase Jugador

Clase que representa un jugador con los siguientes atributos:

- `nombre` — nombre del jugador
- `vida` — puntos de vida (100 por defecto)
- `oro` — cantidad de oro (0 por defecto)
- `npc` — indica si es un personaje no jugable (false por defecto)
- `resistencia` — puntos de resistencia (50 por defecto)

### Métodos principales

- `CambiarNombre()` — modifica el nombre del jugador
- `AnyadirOro()` — añade oro al jugador
- `QuitarOro()` — resta oro al jugador
- `AsignarNPC()` — convierte al jugador en NPC
- `DesasignarNPC()` — quita la condición de NPC
- `AnyadirResistencia()` — incrementa la resistencia en 10
- `QuitarResistencia()` — reduce la resistencia en 10

---

## Tests - TestJugador

Se han implementado **11 tests unitarios** que cubren:

| Nº | Test | Resultado |
|----|------|-----------|
| 1 | Crear jugador con nombre "Ash" asigna el nombre correctamente | ✅ |
| 2 | Añadir oro incrementa la cantidad correctamente | ✅ |
| 3 | Quitar resistencia reduce la cantidad correctamente | ✅ |
| 4 | Al crear un jugador, npc es false inicialmente | ✅ |
| 5 | AsignarNPC() pone npc a true | ✅ |
| 6 | AsignarNPC() y DesasignarNPC() devuelve npc a false | ✅ |
| 7 | Quitar más oro del disponible lanza ArgumentOutOfRangeException | ✅ |
| 8 | Quitar resistencia cuando es 0 lanza ArgumentOutOfRangeException | ✅ |
| 9 | Cambiar nombre a null lanza NullReferenceException | ✅ |
| 10 | Crear jugador con nombre null lanza NullReferenceException | ✅ |
| 11 | Añadir resistencia siendo NPC lanza Exception | ✅ |

---

## Tecnologías

- C#
- .NET Framework
- Visual Studio 2022
- MSTest (Microsoft Unit Testing Framework)

---

## Autora

Anna
DAW - Entornos de Desarrollo
IES Mare Nostrum 
