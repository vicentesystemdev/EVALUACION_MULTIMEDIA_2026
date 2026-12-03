# CAMPUS GLITCH 2.0 · diseño de implementación

Se conserva el controlador, controles, habilidades, Lobo Guardián y arte existente. Se sustituye la ruta común por definiciones serializables: límites XY, punto de inicio, superficies, cámaras, estaciones de misión y final. Las interacciones se calculan en dos dimensiones desde componentes del mundo. Los tres fragmentos pasan a descubrimientos opcionales. La restauración deriva de objetivos completados, no de coordenadas X.

| Nivel | Forma | Desafío | Dificultad / duración objetivo |
|---|---|---|---|
| 1 Despertar | Exterior horizontal y miradores | Orientación, encender acceso | 2 / 5–8 min |
| 2 Desconectado | Dos alas con recepción central | Clasificar solicitudes | 3 / 7–10 min |
| 3 Conexiones | Torre vertical de descansos | Ordenar trámites | 4,5 / 8–12 min |
| 4 Laboratorio | Cámaras escalonadas | Asociar símbolos de simulación | 5,5 / 10–14 min |
| 5 Red caída | Red de pasarelas conectadas | Conectar nodos ficticios | 6,5 / 12–16 min |
| 6 Secuencias | Escalera reconfigurable | Completar patrones | 7,5 / 12–18 min |
| 7 Conocimiento | Biblioteca en múltiples alturas | Referencias y clasificación | 8 / 14–20 min |
| 8 Caminos | Terrazas y rutas alternativas | Condiciones IF/ELSE | 9 / 15–20 min |
| 9 Núcleo | Tres cámaras ascendentes | Restaurar tres fases lógicas | 10 / 18–25 min |
| Extra Archivo | Colección ramificada | Memoria y exploración | Opcional / por medir |

Las duraciones son metas sin playtesting aún. Modos asistido/normal/experto modifican pistas y complejidad, sin penalizar accesibilidad. La física existente mantiene salto 14,4, gravedad 3,2 × gravedad global y velocidades 3,5/5,8: se diseña con altura conservadora < 2,8 unidades entre descansos y se valida la ruta mediante una herramienta. No se declara alcanzabilidad real sin simulación Unity.

Multijugador pospuesto y retirado del menú por petición posterior del usuario. Diseño conservado para una fase futura: contrarreloj LAN para 2–4 guardianes, Windows/Android en la misma red. Cada jugador tiene sus objetos y enemigos; comparte avatares y clasificación. Sala con código, selección de nivel y dificultad por anfitrión, todos listos, barrera de carga y cuenta atrás. Sin nube ni infraestructura institucional. No se presenta como cooperativo ni multijugador por Internet.

Persistencia: migración aditiva de objetivos identificados; conservar estrellas antiguas, skins, habilidades y desbloqueos. Las partidas LAN no cambian progreso de campaña. La valoración nueva premia finalización, descubrimientos y resolución sin usar la opción de accesibilidad como penalización.

Estado de verificación: Unity 6000.3.16f1 ya ejecutó los diez niveles en Play. Pasan las pruebas automatizadas de misiones, caída, checkpoint y recuperación, y la simulación de rutas con la cápsula real. No sustituyen un recorrido humano, la escucha ni el perfilado en Windows y teléfono. Los resultados están en Docs/QA/V2.
