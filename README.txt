================================================================================
EVALUACION SUMATIVA N°4 - INTERACCION E INTERFACES (TILE22)
INACAP Sede Puente Alto - Seccion 102-4D
================================================================================

INTEGRANTES DE LA DUPLA:
- Constanza Victoria Andrea Llaulen Flores (Victor)
- [Nombre y Apellido del segundo integrante]

--------------------------------------------------------------------------------
1. HISTORIA Y OBJETIVO DEL JUEGO
--------------------------------------------------------------------------------
En un bosque ancestral protegido por obeliscos y guardianes hostiles, un pequeno
gato mago debe recuperar los 4 fragmentos de cristal dispersos en el mapa para
restaurar la energia del santuario antes de ser derrotado por las criaturas del
bosque (goblins y la arana jefe).

El jugador debe explorar el entorno 3D, recolectar los 4 fragmentos magicos
(que otorgan energia), defenderse empujando a los enemigos mediante magia y
llevar la energia restaurada hacia el altar/santuario para completar la mision.

--------------------------------------------------------------------------------
2. CONTROLES Y TECLAS DE JUEGO
--------------------------------------------------------------------------------
- W / A / S / D (o Flechas direccionales) : Mover al personaje por el escenario.
- Mouse                                   : Rotar la camara y orientar la vista.
- Barra Espaciadora                       : Saltar.
- Tecla Q                                 : Lanzar onda de empuje magico contra
                                            enemigos cercanos.
- Contacto / Proximidad con cristales     : Recolectar fragmentos de cristal y
                                            acumular energia (0/4 y 0/100).

--------------------------------------------------------------------------------
3. MEJORAS E IMPLEMENTACIONES REALIZADAS DESDE ES3
--------------------------------------------------------------------------------
- Interfaz de Usuario (HUD y Pantallas de Estado):
  * Se implemento un Canvas legible y no invasivo con contadores en tiempo real
    para los fragmentos recolectados (0/4) y la energia acumulada (0/100).
  * Se incorporaron pantallas de retroalimentacion clara para los estados de
    Victoria y Derrota.

- Elementos de Interaccion y Retroalimentacion Visual:
  * Cristales recolectables: Se anadio animacion continua de levitacion y giro
    (CrystalFloat.cs) acompanada de sistemas de particulas en bucle (Looping)
    para destacar su ubicacion e interaccion en el entorno 3D.
  * Combate e interaccion con enemigos: Se ajusto la mecanica de empuje con la
    tecla Q y el comportamiento de dano/cooldown de los goblins y la arana jefe
    (BossEnemy).

- Audio y Ambientacion:
  * Se equilibraron los canales de audio mediante AudioManager y AudioFeedback,
    regulando el volumen de la musica ambiental sin reinicios abruptos y
    destacando efectos de sonido clave (pasos, recoleccion y dano).

- Coherencia 3D y Estabilidad Tecnica:
  * Se ajusto la respuesta de camara, colisionadores del terreno y navegacion
    del personaje en el entorno 3D.
  * Se depuraron advertencias y errores de compilacion en la consola de Unity 6
    (URP) para garantizar una ejecucion limpia al presionar Play.
================================================================================
