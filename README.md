# Sistema de Navegación GPS - Patrones de comportamiento y Principios SOLID

[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-green.svg)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-Academic-yellow.svg)](LICENSE)

Un sistema de navegación GPS que demuestra la aplicación práctica de **3 Patrones de Comportamiento** (Strategy, Observer, Command) y los **5 Principios SOLID** en arquitectura de software.

---

## Información del Proyecto

**Autores:**
- JUDIE STEPHANY ACEVEDO PINEDA
- CARLOS MOSQUERA COPETE
- JORGE FELIX BANGUERA VILLALOBO
- JHONATAN QUINTERO VARELA

*PROFESOR*
- Carlos Alejandro Ruiz Ramirez


**Institución:** Instituto Tecnológico Metropolitano - ITM  
**Facultad:** Ingenierías  
**Ubicación:** Medellín, Antioquia, Colombia  
**Año:** 2025

---

## Objetivo del Proyecto

Desarrollar un sistema de navegación GPS que demuestre la aplicación de:
- **3 Patrones de Comportamiento:** Strategy, Observer y Command
- **5 Principios SOLID** en arquitectura de software
- **Arquitectura modular y extensible**
- **Código limpio y documentado**

---

## Contexto General

Una aplicación de navegación GPS debe proporcionar rutas personalizadas para los usuarios, permitiéndoles elegir cómo desean llegar a su destino. El sistema debe ser:

- **Flexible**: Permitir cambiar entre diferentes tipos de rutas
- **Dinámico**: Adaptarse a condiciones cambiantes (tráfico, accidentes)
- **Extensible**: Facilitar la adición de nuevas funcionalidades
- **Desacoplado**: Componentes independientes y reutilizables

---

## 📐 Diagrama UML del Sistema

El siguiente diagrama UML muestra la estructura completa del sistema, incluyendo todas las clases, interfaces y sus relaciones, demostrando la aplicación de los **3 Patrones de Comportamiento** y los **5 Principios SOLID**:

### 🎨 Diagrama de Clases Completo

![Diagrama UML - Patrones de Comportamiento](Patrones%20de%20comportamiento.png)

> 📝 **Nota:** También puedes editar el diagrama abriendo el archivo `Patrones de comportamiento.drawio` en [Draw.io](https://app.diagrams.net/) o con cualquier visor compatible.

### 🔍 Elementos Clave del Diagrama

El diagrama UML ilustra:

1. **🎯 Interfaces (Contratos)**:
   - `IModoRuta` - Contrato para estrategias de ruta
   - `IObservadorRuta` - Contrato para observadores
   - `IComandoRuta` - Contrato para comandos

2. **🗺️ Strategy Pattern**:
   - `RutaMasRapida`, `RutaMasCorta`, `RutaSinPeajes` implementan `IModoRuta`
   - Relación de **implementación** (línea punteada con triángulo)

3. **👀 Observer Pattern**:
   - `VistaUsuario` y `SistemaAudio` implementan `IObservadorRuta`
   - `Navegador` mantiene lista de observadores
   - Relación de **agregación** (línea con diamante vacío)

4. **⚡ Command Pattern**:
   - `EjecutarRuta` implementa `IComandoRuta`
   - `Invocador` ejecuta comandos
   - Relación de **composición** (línea con diamante lleno)

5. **🧭 Navegador (Core)**:
   - Coordinador central del sistema
   - Depende de abstracciones (`IModoRuta`, `IObservadorRuta`)
   - Aplica **Dependency Inversion Principle (D)**

### 📊 Leyenda de Relaciones UML

| Símbolo | Relación | Significado en el Sistema |
|---------|----------|---------------------------|
| `◁───` | Implementación | Las clases concretas implementan interfaces |
| `◇───` | Agregación | El Navegador usa observadores (relación débil) |
| `◆───` | Composición | El Invocador contiene comandos (relación fuerte) |
| `───>` | Asociación | Relaciones de uso entre clases |
| `----->` | Dependencia | Una clase depende de otra para funcionar |

---

## 🏗️ Arquitectura del Sistema

### 📁 Estructura de Directorios

```
PatronesDeComportamiento/
│
├── 🎯 Interfaces/     # Contratos de los patrones
│   ├── IModoRuta.cs         # Strategy Pattern Interface
│   ├── IObservadorRuta.cs   # Observer Pattern Interface
│   └── IComandoRuta.cs      # Command Pattern Interface
│
├── 🗺️ Strategy/       # Estrategias de ruta
│   ├── RutaMasCorta.cs    ⚡ Menor distancia
│   ├── RutaMasRapida.cs   🏃 Menor tiempo
│   └── RutaSinPeajes.cs   💰 Sin peajes
│
├── 👀 Observer/         # Observadores
│   ├── VistaUsuario.cs    📱 Interfaz visual
│   └── SistemaAudio.cs    🔊 Sistema de voz
│
├── ⚡ Command/          # Comandos
│ ├── EjecutarRuta.cs    🚀 Comando concreto
│   └── Invocador.cs     🎮 Ejecutor de comandos
│
├── 🎯 Core/           # Lógica principal
│   └── Navegador.cs   🧭 Coordinador del sistema
│
├── 📄 Program.cs     🚪 Punto de entrada
│
└── 📄 README.md      📖 Este archivo
```

### 🗂️ Organización por Responsabilidad

| Carpeta | Emoji | Propósito | Patrón Relacionado | Archivos |
|---------|-------|-----------|-------------------|----------|
| **Interfaces/** | 🎯 | Define contratos y abstracciones | Todos los patrones | 3 interfaces |
| **Strategy/** | 🗺️ | Algoritmos de cálculo de rutas | Strategy Pattern | 3 estrategias |
| **Observer/** | 👀 | Componentes que reciben notificaciones | Observer Pattern | 2 observadores |
| **Command/** | ⚡ | Encapsulación de operaciones | Command Pattern | 2 comandos |
| **Core/** | 🎯 | Lógica de coordinación central | Hub de patrones | 1 navegador |

### 🎨 Leyenda de Emojis

| Emoji | Significado | Uso |
|-------|-------------|-----|
| 🎯 | **Interfaces/Core** | Contratos y núcleo del sistema |
| 🗺️ | **Strategy** | Estrategias de navegación |
| ⚡ | **Rápido/Command** | Ruta rápida o comandos de acción |
| 🏃 | **Velocidad** | Menor tiempo de viaje |
| 💰 | **Economía** | Rutas sin peajes |
| 👀 | **Observer** | Componentes observadores |
| 📱 | **Visual** | Interfaz de usuario |
| 🔊 | **Audio** | Sistema de voz |
| 🚀 | **Ejecución** | Comandos que ejecutan acciones |
| 🎮 | **Control** | Invocador de comandos |
| 🧭 | **Navegación** | Coordinador principal |
| 📄 | **Archivo** | Archivos del proyecto |
| 🚪 | **Entrada** | Punto de inicio |
| 📖 | **Documentación** | Archivo de lectura |
| 📚 | **Guía** | Documentación técnica |

---

## Patrones de Diseño Implementados

### 1 **Strategy Pattern (Patrón Estrategia)**

**Propósito:** Encapsular diferentes algoritmos de cálculo de rutas y hacerlos intercambiables.

```csharp
// Interfaz común
public interface IModoRuta
{
    string CalcularRuta(string origen, string destino);
}

// Estrategias concretas
public class RutaMasRapida : IModoRuta { ... }
public class RutaMasCorta : IModoRuta { ... }
public class RutaSinPeajes : IModoRuta { ... }

// Uso
navegador.SetModoRuta(new RutaMasRapida());
```

**Beneficios:**
- Facilita la extensión sin modificar código existente
- Sigue el principio **Open/Closed**
- Permite cambiar algoritmos en tiempo de ejecución

---

### 2 **Observer Pattern (Patrón Observador)**

**Propósito:** Notificar automáticamente a múltiples componentes cuando cambia el estado de las rutas.

```csharp
// Interfaz del observador
public interface IObservadorRuta
{
    void Actualizar(string mensaje);
}

// Observadores concretos
public class VistaUsuario : IObservadorRuta { ... }
public class SistemaAudio : IObservadorRuta { ... }

// Uso
navegador.AgregarObservador(new VistaUsuario("Móvil"));
navegador.AgregarObservador(new SistemaAudio(70, "Español"));
```

**Beneficios:**
- Desacopla el emisor de los receptores
- Permite escalar agregando observadores sin modificar el navegador
- Fomenta una arquitectura reactiva

---

### 3 **Command Pattern (Patrón Comando)**

**Propósito:** Encapsular una solicitud como un objeto, permitiendo parametrizar y registrar operaciones.

```csharp
// Interfaz del comando
public interface IComandoRuta
{
    void Ejecutar();
}

// Comando concreto
public class EjecutarRuta : IComandoRuta
{
    public void Ejecutar() => _navegador.Navegar(_origen, _destino);
}

// Uso
IComandoRuta comando = new EjecutarRuta(navegador, "Medellín", "Envigado");
invocador.EstablecerComando(comando);
invocador.EjecutarComando();
```

**Beneficios:**
- Separa la solicitud de su ejecución
- Facilita almacenamiento y repetición de comandos
- Posibilita implementar deshacer/rehacer

---

## Principios SOLID Aplicados

### **S - Single Responsibility Principle**
Cada clase tiene una **única responsabilidad**:
- `RutaMasCorta` Solo calcula rutas cortas
- `VistaUsuario` Solo muestra información en pantalla
- `SistemaAudio` Solo reproduce instrucciones de voz
- `Navegador` Solo coordina la navegación

### **O - Open/Closed Principle**
El sistema está **abierto a extensión, cerrado a modificación**:
```csharp
// Agregar nueva estrategia SIN modificar código existente
public class RutaEcologica : IModoRuta
{
    public string CalcularRuta(string origen, string destino)
    {
    return "Ruta ecológica con menor emisión de CO2";
    }
}
```

### **L - Liskov Substitution Principle**
Las implementaciones son **intercambiables**:
```csharp
navegador.SetModoRuta(new RutaMasCorta());    //  Funciona
navegador.SetModoRuta(new RutaMasRapida());   //  Funciona
navegador.SetModoRuta(new RutaSinPeajes());   //  Funciona
```

### **I - Interface Segregation Principle**
Interfaces **específicas y cohesivas**:
- `IModoRuta`  Solo tiene `CalcularRuta()`
- `IObservadorRuta`  Solo tiene `Actualizar()`
- `IComandoRuta`  Solo tiene `Ejecutar()`

### **D - Dependency Inversion Principle**
Dependencia de **abstracciones**, no de concreciones:
```csharp
public class Navegador
{
    private IModoRuta _modoRuta;  //  Abstracción
  private List<IObservadorRuta> _observadores;  //  Abstracción
}
```

---

## Requisitos del Sistema

- **.NET SDK 8.0** o superior
- **Visual Studio 2022** o **Visual Studio Code**

---

## Instalación y Ejecución

### Paso 1: Restaurar Dependencias

```bash
dotnet restore
```

### Paso 2: Compilar el Proyecto

```bash
dotnet build
```

### Paso 3: Ejecutar la Aplicación

```bash
dotnet run
```

---

## 📸 Capturas de Pantalla de la Ejecución

### 🖥️ **Pantalla de Inicio del Sistema**

```
╔══════════════════════════════════════════════════════════╗
║    SISTEMA DE NAVEGACIÓN GPS - PATRONES DE DISEÑO        ║
║            Strategy + Observer + Command                 ║
║                                                          ║
║     Instituto Tecnológico Metropolitano - ITM            ║
║        Medellín, Antioquia, Colombia - 2025              ║
╚══════════════════════════════════════════════════════════╝
```

**🔍 Qué hace:**
- ✅ Muestra el **encabezado del sistema** con información institucional
- ✅ Presenta los **3 patrones de diseño** implementados (Strategy, Observer, Command)
- ✅ Establece el contexto académico del proyecto
- ✅ Inicializa la interfaz de usuario

---

### ⚙️ **Configuración Inicial del Sistema**

```
📋 CONFIGURACIÓN INICIAL:

✓ Observador agregado: VistaUsuario
✓ Observador agregado: SistemaAudio

════════════════════════════════════════════════════════════
```
**🔍 Qué hace:**

1. **🧭 Instancia el Navegador**: 
   - Crea el objeto principal que coordinará todo el sistema
   - Inicializa la lista de observadores vacía
   - Prepara el contexto para las estrategias de ruta

2. **🎮 Instancia el Invocador**: 
   - Crea el ejecutor de comandos (Command Pattern)
   - Prepara el sistema para recibir y ejecutar comandos

3. **📡 Registra Observadores** (Observer Pattern):
   - 📱 `VistaUsuario("Móvil")`: Componente visual para dispositivo móvil
   - 🔊 `SistemaAudio(70, "Español")`: Sistema de voz con volumen 70% en español

**💡 Patrón Demostrado:** **Observer Pattern** - Los observadores se registran al navegador para recibir notificaciones automáticas cuando la ruta cambie.

---

### ⚡ **ESCENARIO 1: Ruta Más Rápida**

```
╔══════════════════════════════════════════════════════════╗
║          ESCENARIO 1: Usando Ruta Más Rápida             ║
╚══════════════════════════════════════════════════════════╝

✓ Modo de ruta establecido: RutaMasRapida

📡 Notificando a observadores...
📱 [VISTA Móvil] Mostrando en pantalla: ⚡ Ruta más RÁPIDA 
   de Medellín Centro a Aeropuerto José María Córdova: 
   18.2 km - 18 min (vía autopista)

🔊 [AUDIO] Reproduciendo en Español (Vol: 70%): 
   "⚡ Ruta más RÁPIDA de Medellín Centro a Aeropuerto 
   José María Córdova: 18.2 km - 18 min (vía autopista)"

════════════════════════════════════════════════════════════
```
**🔍 Qué hace:**

1. **🗺️ Strategy Pattern en Acción**:
   - Se establece la estrategia `RutaMasRapida` en el navegador
   - El navegador usa esta estrategia para calcular la ruta óptima en tiempo
   - Demuestra el principio de **intercambiabilidad** de algoritmos

2. **⚡ Command Pattern en Acción**:
   - Se crea el comando: `new EjecutarRuta(navegador, "Medellín Centro", "Aeropuerto JMC")`
   - El invocador ejecuta el comando sin conocer su lógica interna
   - El comando encapsula la acción de navegar

3. **👀 Observer Pattern en Acción**:
   - El navegador calcula la ruta usando la estrategia actual
   - **Notifica automáticamente** a todos los observadores registrados:
     - 📱 `VistaUsuario`: Muestra la ruta en la pantalla del móvil
     - 🔊 `SistemaAudio`: Reproduce las instrucciones por voz

**💡 Patrones Demostrados:** Los **3 patrones trabajan juntos** de forma coordinada y armoniosa.

---

### 🔄 **ESCENARIO 2: Cambio Dinámico de Estrategia**

```
╔══════════════════════════════════════════════════════════╗
║       ESCENARIO 2: Cambio Dinámico a Ruta Más Corta      ║
╚══════════════════════════════════════════════════════════╝

✓ Modo de ruta establecido: RutaMasCorta

📡 Notificando a observadores...
📱 [VISTA Móvil] Mostrando en pantalla: 🚗 Ruta más CORTA 
   de Envigado a Sabaneta: 12.5 km - 25 min (vía directa)

🔊 [AUDIO] Reproduciendo en Español (Vol: 70%): 
   "🚗 Ruta más CORTA de Envigado a Sabaneta: 
   12.5 km - 25 min (vía directa)"

════════════════════════════════════════════════════════════
```

**🔍 Qué hace:**

1. **🔄 Cambio de Estrategia en Tiempo de Ejecución**:
   - Se cambia la estrategia de `RutaMasRapida` a `RutaMasCorta`
   - El navegador **no necesita modificarse** para usar la nueva estrategia
   - Demuestra el principio **Liskov Substitution** (L de SOLID)

2. **🎯 Cálculo de Ruta Diferente**:
   - La estrategia `RutaMasCorta` calcula la ruta con **menor distancia**
   - Resultado: 12.5 km - 25 min (puede ser más lenta pero más corta)
   - Prioriza el ahorro de combustible

3. **📡 Notificación Automática**:
   - Los **mismos observadores** reciben la nueva información
   - No se requiere reconfiguración del sistema

**💡 Principios Demostrados:**
- **Open/Closed (O)**: Nueva funcionalidad sin modificar código existente
- **Liskov Substitution (L)**: Las estrategias son completamente intercambiables

---

### 💰 **ESCENARIO 3: Ruta Sin Peajes**

```
╔══════════════════════════════════════════════════════════╗
║        ESCENARIO 3: Ruta Sin Peajes (Economía)           ║
╚══════════════════════════════════════════════════════════╝

✓ Modo de ruta establecido: RutaSinPeajes

📡 Notificando a observadores...
📱 [VISTA Móvil] Mostrando en pantalla: 💰 Ruta SIN PEAJES 
   de Bello a Itagüí: 15.8 km - 28 min (vías alternas)

🔊 [AUDIO] Reproduciendo en Español (Vol: 70%): 
   "💰 Ruta SIN PEAJES de Bello a Itagüí: 
   15.8 km - 28 min (vías alternas)"

════════════════════════════════════════════════════════════
```

**🔍 Qué hace:**

1. **💰 Tercera Estrategia de Ruta**:
   - Se establece la estrategia `RutaSinPeajes`
   - Calcula rutas evitando carreteras con peajes
   - Útil para usuarios que buscan **economizar dinero**

2. **🎯 Flexibilidad del Sistema**:
   - El sistema soporta **múltiples algoritmos** sin afectar su estructura
   - Cada estrategia tiene **lógica independiente**
   - Fácil agregar nuevas estrategias (ej: RutaEcologica, RutaPanoramica)

3. **✅ Consistencia en Notificaciones**:
 - Los observadores siguen funcionando de manera idéntica
   - La arquitectura es **robusta y desacoplada**

**💡 Principio Demostrado:**
- **Single Responsibility (S)**: Cada estrategia tiene una única responsabilidad clara

---

### 🆕 **ESCENARIO 4: Agregar Observador Dinámicamente**

```
╔══════════════════════════════════════════════════════════╗
║ ESCENARIO 4: Agregar Observador Dinámicamente           ║
╚══════════════════════════════════════════════════════════╝

✓ Observador agregado: VistaUsuario (Tablet)
✓ Modo de ruta establecido: RutaMasRapida

📡 Notificando a observadores...
📱 [VISTA Móvil] Mostrando en pantalla: ⚡ Ruta más RÁPIDA 
 de Rionegro a La Ceja: 18.2 km - 18 min (vía autopista)

🔊 [AUDIO] Reproduciendo en Español (Vol: 70%): 
   "⚡ Ruta más RÁPIDA de Rionegro a La Ceja: 
   18.2 km - 18 min (vía autopista)"

📱 [VISTA Tablet] Mostrando en pantalla: ⚡ Ruta más RÁPIDA 
   de Rionegro a La Ceja: 18.2 km - 18 min (vía autopista)

════════════════════════════════════════════════════════════
```

**🔍 Qué hace:**

1. **🆕 Extensibilidad en Tiempo de Ejecución**:
   - Se agrega un **tercer observador**: `VistaUsuario("Tablet")`
   - Se hace **dinámicamente** sin reiniciar el sistema
   - Demuestra el principio **Open/Closed** en acción

2. **📡 Notificación a 3 Observadores**:
   - 📱 `[VISTA Móvil]`: Pantalla de teléfono móvil
   - 🔊 `[AUDIO]`: Sistema de instrucciones de voz
 - 📱 `[VISTA Tablet]`: Pantalla de tablet (agregado dinámicamente)

3. **✅ Sin Modificación del Navegador**:
   - El `Navegador` **no fue modificado** para soportar el tercer observador
   - La arquitectura es **abierta a extensión**, cerrada a modificación

**💡 Principio Demostrado:**
- **Open/Closed (O)**: El sistema es extensible sin modificar código existente

---

### 📊 **Resumen Final de Patrones y Principios**


```
╔══════════════════════════════════════════════════════════╗
║            RESUMEN DE PATRONES APLICADOS                 ║
╚══════════════════════════════════════════════════════════╝

✅ PATRONES DE COMPORTAMIENTO IMPLEMENTADOS:
   
   🎨 Strategy Pattern (Patrón Estrategia)
      → Algoritmos de rutas intercambiables
      → Permite cambiar estrategias en tiempo de ejecución
      → Implementado en: RutaMasRapida, RutaMasCorta, RutaSinPeajes
   
   👀 Observer Pattern (Patrón Observador)
      → Notificación automática a múltiples componentes
      → Desacopla el emisor de los receptores
      → Implementado en: VistaUsuario, SistemaAudio
   
   ⚡ Command Pattern (Patrón Comando)
      → Encapsulación de solicitudes como objetos
      → Separa la solicitud de su ejecución
      → Implementado en: EjecutarRuta, Invocador

════════════════════════════════════════════════════════════

✅ PRINCIPIOS SOLID APLICADOS:

 S - Single Responsibility Principle (Responsabilidad Única)
     → Cada clase tiene una única responsabilidad bien definida
       → Ejemplo: RutaMasCorta solo calcula rutas cortas
   
   O - Open/Closed Principle (Abierto/Cerrado)
       → Abierto a extensión, cerrado a modificación
       → Ejemplo: Agregar nueva estrategia sin modificar código existente
   
   L - Liskov Substitution Principle (Sustitución de Liskov)
       → Las estrategias son completamente intercambiables
       → Ejemplo: Cualquier IModoRuta puede sustituir a otra
   
   I - Interface Segregation Principle (Segregación de Interfaces)
       → Interfaces específicas y cohesivas
       → Ejemplo: IModoRuta, IObservadorRuta, IComandoRuta
   
   D - Dependency Inversion Principle (Inversión de Dependencias)
       → Dependencia de abstracciones, no de concreciones
       → Ejemplo: Navegador depende de IModoRuta, no de RutaMasRapida

════════════════════════════════════════════════════════════

✅ Demostración completada exitosamente.
   Presiona cualquier tecla para salir...
```

---

## Explicación Detallada de Cada Componente

### **Interfaces/** - Contratos del Sistema

#### `IModoRuta.cs` (Strategy Pattern Interface)

```csharp
public interface IModoRuta
{
    string CalcularRuta(string origen, string destino);
}
```

**Qué hace:**
- Define el **contrato** que todas las estrategias de ruta deben cumplir
- Garantiza que cualquier estrategia tenga el método `CalcularRuta()`
- Permite que el `Navegador` trabaje con **cualquier estrategia** sin conocer los detalles

**Principio SOLID:** Interface Segregation (I) - Interface específica y cohesiva

---

#### `IObservadorRuta.cs` (Observer Pattern Interface)

```csharp
public interface IObservadorRuta
{
    void Actualizar(string mensaje);
}
```

**Qué hace:**
- Define el **contrato** para todos los observadores
- Garantiza que cualquier observador pueda recibir notificaciones
- Permite al `Navegador` notificar sin conocer el tipo específico de observador

**Principio SOLID:** Interface Segregation (I) + Dependency Inversion (D)

---

#### `IComandoRuta.cs` (Command Pattern Interface)

```csharp
public interface IComandoRuta
{
    void Ejecutar();
}
```

**Qué hace:**
- Define el **contrato** para todos los comandos
- Permite al `Invocador` ejecutar cualquier comando sin conocer su lógica
- Facilita la **parametrización** y **almacenamiento** de operaciones

**Principio SOLID:** Single Responsibility (S) - Solo define ejecución

---

### **Strategy/** - Estrategias de Cálculo de Rutas

#### `RutaMasRapida.cs`

```csharp
public class RutaMasRapida : IModoRuta
{
    public string CalcularRuta(string origen, string destino)
    {
        return $" Ruta más RÁPIDA de {origen} a {destino}: 18.2 km - 18 min (vía autopista)";
    }
}
```

**Qué hace:**
- Implementa el algoritmo de **ruta más rápida en tiempo**
- Prioriza autopistas y vías rápidas
- Puede ser más larga en distancia pero más rápida en tiempo

**Caso de Uso:** Usuario con prisa que necesita llegar rápido

---

#### `RutaMasCorta.cs`

```csharp
public class RutaMasCorta : IModoRuta
{
    public string CalcularRuta(string origen, string destino)
    {
        return $"Ruta más CORTA de {origen} a {destino}: 12.5 km - 25 min (vía directa)";
    }
}
```

**Qué hace:**
- Implementa el algoritmo de **ruta más corta en distancia**
- Prioriza la menor cantidad de kilómetros
- Puede tomar más tiempo pero ahorra combustible

**Caso de Uso:** Usuario que quiere ahorrar combustible

---

#### `RutaSinPeajes.cs`

```csharp
public class RutaSinPeajes : IModoRuta
{
    public string CalcularRuta(string origen, string destino)
    {
        return $"Ruta SIN PEAJES de {origen} a {destino}: 15.8 km - 28 min (vías alternas)";
    }
}
```

**Qué hace:**
- Implementa el algoritmo de **ruta evitando peajes**
- Usa vías alternas gratuitas
- Puede ser más larga y lenta pero sin costos de peaje

**Caso de Uso:** Usuario que quiere economizar dinero

---

### **Observer/** - Observadores del Sistema

#### `VistaUsuario.cs`

```csharp
public class VistaUsuario : IObservadorRuta
{
    private readonly string _tipoDispositivo;

    public VistaUsuario(string tipoDispositivo)
    {
     _tipoDispositivo = tipoDispositivo;
    }

    public void Actualizar(string mensaje)
    {
        Console.WriteLine($"[VISTA {_tipoDispositivo}] Mostrando en pantalla: {mensaje}");
    }
}
```

**Qué hace:**
- Representa la **interfaz visual** del usuario (móvil, tablet, desktop)
- Recibe notificaciones del navegador y las **muestra en pantalla**
- Puede tener múltiples instancias para diferentes dispositivos

**Responsabilidad:** Solo mostrar información visual (Single Responsibility)

---

#### `SistemaAudio.cs`

```csharp
public class SistemaAudio : IObservadorRuta
{
    private readonly int _volumen;
    private readonly string _idioma;

    public SistemaAudio(int volumen, string idioma)
    {
        _volumen = volumen;
        _idioma = idioma;
    }

    public void Actualizar(string mensaje)
    {
        Console.WriteLine($"[AUDIO] Reproduciendo en {_idioma} (Vol: {_volumen}%): \"{mensaje}\"");
    }
}
```

**Qué hace:**
- Representa el **sistema de instrucciones de voz**
- Recibe notificaciones y las **reproduce como audio**
- Configurable en volumen e idioma

**Responsabilidad:** Solo gestionar audio/voz (Single Responsibility)

---

### **Command/** - Comandos de Navegación

#### `EjecutarRuta.cs`

```csharp
public class EjecutarRuta : IComandoRuta
{
    private readonly Navegador _navegador;
    private readonly string _origen;
    private readonly string _destino;

    public EjecutarRuta(Navegador navegador, string origen, string destino)
    {
        _navegador = navegador;
        _origen = origen;
      _destino = destino;
    }

  public void Ejecutar()
    {
        _navegador.Navegar(_origen, _destino);
    }
}
```

**Qué hace:**
- **Encapsula** una solicitud de navegación como un objeto
- Almacena los parámetros: navegador, origen y destino
- Cuando se ejecuta, delega al navegador la acción real

**Ventajas:**
- Permite **parametrizar** solicitudes
- Facilita **almacenar** y **registrar** comandos
- Posibilita implementar **deshacer/rehacer**
