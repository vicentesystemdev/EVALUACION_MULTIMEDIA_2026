# Juego V2 · verificación para revisión

Fecha: 2026-12-03. Unity 6000.3.16f1. Rama codex/campus-glitch-v2. Seguimiento: #42.

| Comprobación | Resultado y alcance |
|---|---|
| Compilación C# runtime/editor en Unity | PASA; las compilaciones externas también detectan errores de fuente, sin sustituir Unity |
| Misiones, eventos, respuestas y persistencia | PASA 10/10; misiones_unity.json |
| Guía, dependencias y pistas de cada paso | PASA 10/10; guia_unity.json |
| Rutas con cápsula, salto y gravedad reales | PASA 10/10; fisicas_unity.json; geometría estática |
| Interacción, diálogo, actividad, restauración y salida | PASA 10/10; funcional_unity.json; estaciones alcanzadas por teletransporte |
| Caídas, checkpoint XY y recuperación Game Over | PASA 10/10 dentro de la prueba funcional |
| Windows base V2 preview.1 | Succeeded, 0 errores, 2 avisos; ejecutable abierto con render real |
| Android base V2 preview.1 | Succeeded; APK 170.880.377 bytes; informe registra 1 error y 21 avisos; Unity Connect informó 403. No equivale a prueba de teléfono |
| Entrega al Escritorio | Windows-preview.1 con carpeta completa y acceso directo; CAMPUS_GLITCH_V2-preview.1.apk |
| Guía final preview.2 | Fuente incluida en PR; los paquetes entregados preview.1 son anteriores a esta última actualización |
| Adaptación de viewport a ventanas anchas | Fuente corregida y compilada; revisión visual final pendiente |
| Recorrido humano completo, duración y dificultad | NO EJECUTADO por el agente |
| Android físico | NO EJECUTADO; adb sin dispositivos conectados |
| Perfilado de rendimiento por plataforma | NO EJECUTADO |
| Evaluación de escucha y comprensión con estudiantes | NO EJECUTADO |

Los textos, fondos y geometría son interpretaciones de juego. Las capturas de Unity son evidencia de ejecución; los PNG generados son recursos artísticos. El multijugador está retirado del menú y no se presenta como terminado.

La actualización de guía incorpora instrucciones por actividad, PISTA, progreso por pasos, feedback de error en el panel, fase de observación de memoria y PLAN Y MOCHILA. Se corrigió además la alineación entre mapa y panel para distintas proporciones de ventana. La aprobación e integración corresponden a Vicente; no se fusiona develop ni main.

## Reproducir

Abrir el proyecto con Unity 6000.3.16f1. En Play, CGV2QA.Validate y CGV2GuidanceQA.Run comprueban datos y progresión. CGV2PhysicsQA.Run simula rutas en escenas Physics2D aisladas. CGV2FunctionalQA.StartRun recorre estaciones con partida sintética y restaura la original; no usar como sustituto de un recorrido humano. Para jugar, consultar Docs/V2/COMO_COMPLETAR_LOS_NIVELES.md.

## Entorno e integración

La validación se ejecutó en el checkout de trabajo con ajustes gráficos y de importación preexistentes, conservados y no incluidos en el commit de V2. Repetir QA de render en un clon limpio al revisar el PR. Los ejecutables y el APK permanecen fuera de GitHub por indicación del usuario. Los archivos de prueba y capturas aquí identificados no equivalen a aprobación de Vicente.
