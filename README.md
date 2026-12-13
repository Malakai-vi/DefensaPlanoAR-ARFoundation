# 🎯 Defensa del Plano AR (Unity + AR Foundation)

Minijuego en Realidad Aumentada desarrollado en Unity 6 con **AR Foundation** y **Google ARCore**, basado en detección de planos horizontales (*Plane Detection*) e interacción táctil con físicas en tiempo real.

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

## 🛠️ Configuración Técnica (Android / URP)

- **Motor:** Unity 6 (`6000.0.x`) con Universal Render Pipeline (URP) y `AR Background Renderer Feature` habilitado.
- **XR:** AR Foundation + Google ARCore XR Plugin.
- **Build Android:** Minimum API Level `Android 8.0 (API 26)`, Scripting Backend `IL2CPP`, Arquitectura `ARM64` y Graphics API `OpenGLES3`.

## 📱 Pruebas en Dispositivo

Validado en dispositivo móvil Android físico verificando detección rápida de superficies horizontales, renderizado limpio sin mallas superpuestas, precisión de disparo táctil y estabilidad de colisiones físicas.