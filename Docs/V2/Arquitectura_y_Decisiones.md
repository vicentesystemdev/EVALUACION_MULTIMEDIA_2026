# Arquitectura V2

```mermaid
flowchart LR
  JSON[10 definiciones JSON] --> Layout[CGLevelDesignV2]
  Layout --> World[CGWorld: geometría e interacciones]
  Layout --> Preview[CGEditorWorldPreview]
  Layout --> Lab[Laboratorio HTML]
  World --> Missions[CGMissionState: eventos e identificadores]
  Missions --> Save[Migración aditiva CGProgress v3]
  Missions --> Gates[Plataformas y restauración]
  World --> NPC[CGCampusNPC y animación]
  NPC --> Side[Conversaciones y desafíos laterales]
  World --> Combat[Encuentros con anticipación]
  World --> Tools[Herramientas y mochila]
  LAN[CGMultiplayer: pospuesto, sin acceso de menú] --> TCP[CGNetworkTransport]
  LAN --> Ghosts[Avatares sin colisión]
  LAN --> World
```

Las definiciones JSON son editables y compartidas con la vista previa y el catálogo. Se conservan escenas y GUID originales. No se obliga a introducir un paquete de red de terceros: el código LAN se conserva para una sala de 2–4 participantes y una contrarreloj, retiradas del menú por petición del usuario. Los objetivos y enemigos son individuales; no se afirma que exista campaña cooperativa o conexión por Internet.

La interacción usa componentes del mundo con distancia en XY. Los checkpoints tienen posición vertical propia. Los fragmentos son opcionales y la victoria depende de los objetivos de cada zona. Las estrellas antiguas se conservan; la nueva valoración combina finalización y hallazgos, sin penalizar opciones de accesibilidad.

El fondo es una sola composición por nivel. La escala se calibra con el Lobo de 1,88 unidades y puertas de referencia de aproximadamente 2,7 unidades. Es una intención artística que requiere revisión visual; no convierte la escena en una representación arquitectónica exacta. No se amplió globalmente el personaje ni se cambió su salto para ocultar errores del fondo.

Los diálogos y desafíos reservan un panel lateral y un viewport de mapa separado. Las páginas cortan por palabras. El HUD de vida y carga evita la zona de los pies. La reducción de movimiento conserva los controles. Las gradas tienen arte original del proyecto y una rampa de colisión continua para evitar enganches.

Los puzles de Secuencias, IF_ELSE y Core Glitch determinan sus fases; se evita repetir un combate genérico como condición de salida. Las criaturas menores conservan ataques y habilidades, con anticipación visible antes de golpear. Las herramientas recuperan vitalidad, energía o pistas desde la mochila.

La música de V2 es un conjunto de diez bocetos procedurales originales con crossfade. Falta la evaluación de escucha para considerarlos una banda sonora final.

Las pruebas funcionales automatizadas teletransportan la cápsula entre estaciones y utilizan partidas sintéticas. Verifican estados e interacciones, no demuestran que un humano haya recorrido la ruta. La simulación física y el playtesting se registran por separado.

La señal contextual y la acción de interacción comparten FindNearbyInteraction, evitando señalar un NPC y activar otro elemento cercano. El dibujo no registra botones ni zonas de clic; se conserva la entrada real configurada. El indicador se oculta fuera del alcance y se ancla al objetivo, sin sujetarlo a un borde de pantalla.
