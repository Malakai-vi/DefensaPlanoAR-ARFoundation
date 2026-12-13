# 🎯 Defensa del Plano AR (Unity + AR Foundation)

Minijuego en Realidad Aumentada desarrollado en Unity 6 con **AR Foundation** y **Google ARCore**, basado en detección de planos horizontales (*Plane Detection*) e interacción táctil con físicas en tiempo real. Este proyecto surge como una extracción independiente y migración completa de la escena `PlanoEnemigo` (originalmente implementada con Vuforia Engine) hacia el ecosistema nativo XR de Unity.

## 📋 Descripción del Proyecto

El jugador debe escanear una superficie horizontal real (suelo o mesa) mediante la cámara del dispositivo móvil. Una vez detectado el plano, comienzan a descender objetos desde el aire dentro del campo de visión:

- **Enemigos (`SpikyBall`):** Deben ser interceptados disparando proyectiles táctiles antes de que impacten contra el plano. Si alcanzan la superficie, restan `-1` punto; si son destruidos en el aire, suman `+1` punto.
- **Amigos (`Star`):** Objetos aliados que deben llegar a salvo hasta el plano detectado (`+1` punto). Si el jugador les dispara por error, penalizan con `-1` punto.

## 🎮 Flujo y Mecánicas Implementadas

1. **Pantalla de Inicio (`PanelInicio`):** Interfaz adaptativa con título e instrucciones de juego que mantiene pausados el rastreo de planos (`ARPlaneManager`) y el disparo (`LanzadorProyectiles`) hasta que el usuario pulsa `PLAY`.
2. **Detección de Planos Horizontales (`ARFoundation`):** Uso de `ARSession`, `XR Origin (Mobile AR)` y `ARPlaneManager` configurado en modo `Horizontal` con expansión continua de superficie y malla visual oculta (`ARPlaneMeshVisualizer` desactivado) manteniendo el `MeshCollider` activo (`Tag: Suelo`).
3. **Generación Dinámica en Encuadre (`JuegoSueloControler.cs`):** Instanciación periódica de enemigos y amigos proyectados frente a la cámara (`Camera.main`) a altura calibrada sobre el plano detectado.
4. **Disparo Táctil y Físicas 3D (`LanzadorProyectiles.cs` y `EnemigoControler.cs`):**
   - Proyectiles dirigidos mediante `Physics.Raycast` con cadencia controlada (*cooldown* de `0.25 s`) y efectos de sonido.
   - Caída frenada mediante `Rigidbody` con gravedad activa, detección continua (`Continuous`) y `Linear Damping` ajustado.
   - Capa física dedicada (`Objetos`) con autocolisión desactivada en *Physics 3D* para evitar choques en el aire entre objetivos.
   - Animación procedural de giro/expansión, sistema de partículas auto-destructibles y sonido 3D al destruir un objetivo.
5. **HUD y Reinicio (`PanelHUD`):** Marcador de puntuación/estado en tiempo real (`TextMeshProUGUI`) y botón de reinicio rápido de escena.

## 🔄 Proceso de Migración y Explicación Funcional de los Cambios

Para aislar la escena y sustituir el motor de RA por la arquitectura nativa de Unity se aplicaron cambios estructurales y funcionales clave:

1. **Exportación aislada:** Extracción de `PlanoEnemigo.unity` con sus dependencias propias (scripts, prefabs, materiales URP, audios y UI) excluyendo las librerías y configuraciones de Vuforia.
2. **Configuración de proyecto nuevo (Unity 6 + URP):** Instalación de **AR Foundation** y **Google ARCore XR Plugin** desde *Package Manager*, activación de `Google ARCore` en *XR Plug-in Management*, configuración de Android (`Minimum API Level 26`, `IL2CPP`, `ARM64`, `OpenGLES3`) y adición de `AR Background Renderer Feature` en los *Renderers* de URP (imprescindible para que el pipeline renderice la imagen real de la cámara en el fondo).
3. **Sustitución de jerarquía XR y plano invisible activo (`AR Default Plane`):**
   - **Cambio técnico:** Reemplazo de `ARCamera`, `Plane Finder` y `Ground Plane Stage` por `AR Session`, `XR Origin (Mobile AR)` y el prefab `AR Default Plane` (`Tag: Suelo`, `MeshCollider` en `Convex`) con `ARPlaneMeshVisualizer`, `MeshRenderer` y `LineRenderer` desactivados.
   - **Impacto funcional:** Al ocultar los componentes de renderizado pero mantener activo `ARPlane` y la detección continua en `ARPlaneManager`, el jugador ve la superficie real de la habitación limpia (sin polígonos amarillos superpuestos) mientras el área física de colisión se sigue ampliando dinámicamente si se desplaza por el entorno.
4. **Generación relativa al campo de visión (`JuegoSueloControler.cs`):**
   - **Cambio técnico:** Sustitución de `PlaneFinderBehaviour` por la suscripción al evento `arPlaneManager.trackablesChanged`, calculando el punto de aparición mediante proyección horizontal frente a `Camera.main` (`1.0 m – 1.8 m`) a `0.55 m` por encima de `alturaSueloDetectado`.
   - **Impacto funcional:** Garantiza que los objetivos aparezcan siempre dentro del encuadre visible del jugador tanto si escanea una mesa cercana como el suelo, evitando que nazcan fuera de cámara o fuera del área detectada.
5. **Control de flujo inicial, cadencia de caída y capa física (`EnemigoControler.cs` y `Physics 3D`):**
   - **Cambio técnico:** Pausa inicial de `ARPlaneManager` y `LanzadorProyectiles` hasta pulsar `PLAY`, ajuste de `Linear Damping = 14` y `SphereCollider.Radius = 0.015` (acorde a la escala `20` de los modelos en métrica real ARCore), y creación de la capa `Objetos` sin autocolisión en *Physics 3D*.
   - **Impacto funcional:** Evita disparos o detecciones accidentales mientras se leen las instrucciones, proporciona una velocidad de caída cómoda para apuntar en RA y evita que enemigos y amigos choquen entre sí en el aire desviando su trayectoria.

## 🛠️ Problemas Surgidos Durante la Migración y Soluciones

Durante el traspaso y las pruebas en dispositivo físico Android se resolvieron los siguientes inconvenientes técnicos:

### 1. Bloqueo de compilación y recursos ausentes al importar la escena (`CS0246` y `TextMeshPro`)
- **Problema:** Al importar el paquete de la escena en el proyecto limpio, Unity impedía asignar `JuegoSueloControler` por referencias residuales a `Vuforia` y mostraba errores por la ausencia de los recursos base de `TextMeshPro`, dejando los textos de la interfaz sin renderizar.
- **Solución:** Se eliminaron las directivas `using Vuforia;` y referencias a `PlaneFinderBehaviour` en `JuegoSueloControler.cs`, y se importaron los recursos esenciales mediante **Window > TextMeshPro > Import TMP Essential Resources**.

### 2. Caída excesivamente rápida y colisiones entre objetivos en el aire
- **Problema:** En la escala métrica real de ARCore (`1 unidad = 1 metro`), los prefabs `Enemigo` y `Amigo` descendían demasiado rápido y chocaban entre sí en el aire desviando su trayectoria antes de llegar al suelo (habiendo desmarcado inicialmente la colisión en *Physics 2D* en lugar de 3D).
- **Solución:** Se aumentó el **`Linear Damping`** de los `Rigidbody` a **`14`**, se asignó ambos prefabs a una nueva capa **`Objetos`** y se desactivó la autocolisión **`Objetos / Objetos`** en la matriz de **Project Settings > Physics** (3D).

### 3. Aparición fuera de encuadre y colisión instantánea al nacer (`Puntuación: -27`)
- **Problema:** Al apuntar a superficies cercanas (como una mesa) y tener los prefabs escalados a `20` con un `SphereCollider.Radius` heredado de `0.59` (equivalente a un radio real de más de `11 m`), los enemigos tocaban el suelo en el mismo instante de instanciarse o nacían por encima del campo de visión de la cámara, restando puntos sin llegar a verse caer.
- **Solución:**
  - Se redujo el **`Radius`** del `SphereCollider` de `Enemigo` y `Amigo` a **`0.015`** para ajustarlo exactamente al tamaño visual de la malla escalada.
  - Se actualizó `GenerarObjetos()` en `JuegoSueloControler.cs` para proyectar el punto de aparición frente a la cámara (`1.0 m – 1.8 m`) a **`0.55 m`** sobre la altura del plano detectado (`alturaSueloDetectado`).
  - Se ajustó el límite de autodestrucción en `EnemigoControler.cs` de `localPosition.y < -2f` a coordenadas globales (`transform.position.y < -5f`) y se añadió destrucción temporizada a las partículas de explosión.

### 4. Malla amarilla persistente del `AR Default Plane` sobre la superficie real
- **Problema:** Al desactivar únicamente `MeshRenderer` y `LineRenderer` en el prefab `AR Default Plane`, el componente `ARPlaneMeshVisualizer` volvía a reactivarlos automáticamente en tiempo de ejecución cada vez que ARCore actualizaba el plano, cubriendo la mesa/suelo con polígonos amarillos superpuestos.
- **Solución:** Se desactivó también el componente **`AR Plane Mesh Visualizer`** en el prefab `AR Default Plane`, manteniendo activos **`AR Plane`** y **`Mesh Collider`** (`Convex`, `Tag: Suelo`) junto con la expansión continua de planos en `IniciarJuego()`.

### 5. Advertencia de paquete inmutable (`TestReferenceImageLibrary.asset`) y variables sin uso
- **Problema:** Unity mostraba un aviso sobre un archivo de pruebas interno dentro de `Packages/com.unity.xr.arcore` y una advertencia de compilación `CS0414` por la variable `rangoSpawn` tras cambiar el sistema de spawn.
- **Solución:** Se limpió la variable `rangoSpawn` de `JuegoSueloControler.cs` dejando la compilación a cero advertencias y se verificó mediante `.gitignore` que la carpeta `Packages/` en caché quedara fuera del control de versiones.

## 📱 Pruebas en Dispositivo y Estado Actual

- **Validación inicial:** Probado en dispositivo móvil Android físico verificando detección rápida de superficies horizontales, renderizado limpio sin mallas superpuestas, precisión de disparo táctil y estabilidad de colisiones físicas.
- **Próximos pasos:** Proyecto funcional y publicado; **a la espera de realizar más tests en clase** (pruebas de iluminación variada, distintas superficies y calibración final de jugabilidad).