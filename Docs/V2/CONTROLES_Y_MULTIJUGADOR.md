# Probar la versión V2

Proyecto propietario: EVALUACION_MULTIMEDIA_2026. Rama de trabajo: codex/campus-glitch-v2.

- Movimiento, salto, carrera, ataque y habilidades conservan los controles y remapeos existentes.
- La tecla de interacción configurada (E por defecto) aparece una sola vez junto al símbolo del objetivo cercano. Es una señal del mundo, sin relieve, hover ni zona clicable. Habla, abre actividades o activa un checkpoint.
- Los enemigos próximos muestran un símbolo de combate, sin tecla flotante de ataque. Se conservan el ataque y los remapeos del jugador.
- El símbolo cambia según conversación, guardado, salida o combate; la animación se congela con movimiento reducido.
- TAB o PLAN Y MOCHILA: herramientas y lista de tareas LISTO, AHORA, DESPUÉS u OPCIONAL.
- La guía superior indica el objetivo, la dirección y una instrucción de recorrido; el marcador dorado señala la estación pendiente.
- Dentro del desafío, PISTA explica el siguiente paso. En memoria usa YA LO RECUERDO después de observar la secuencia.
- Botiquín: recupera un corazón si falta vitalidad.
- Celda: recupera hasta 45 puntos de energía.
- Lupa: habilita pistas adicionales durante esa zona.
- Las conversaciones y desafíos pueden cerrarse para volver al mapa.
- Dificultad y movimiento reducido se eligen desde el menú.

**Multijugador pospuesto por indicación del usuario:** se retiró el acceso del menú. El código de sala y transporte queda conservado para trabajo posterior. La versión visible actual se centra en la campaña individual; no se entrega multijugador como funcionalidad terminada.

La red del nivel 5 es un puzle simbólico local y no utiliza la conexión del multijugador ni accede a infraestructura de la institución. Una partida LAN no escribe progreso de campaña. Al perder conexión se vuelve a la sala o al menú con un aviso.

Las pruebas de transporte con varios sockets en un equipo no equivalen a verificar una partida PC–Android. Consultar Docs/QA/V2 para conocer el alcance real de cada resultado.

Laboratorio visual: iniciar un servidor local en la raíz del proyecto y abrir Tools/VisualStudio/index.html. El catálogo muestra arte real, geometría configurada, animaciones existentes y evidencias Unity identificadas.
