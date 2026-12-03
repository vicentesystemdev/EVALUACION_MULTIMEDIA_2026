"""Update only authored teaching text; never overwrite level geometry or solutions."""
from pathlib import Path
import json

ROOT=Path(__file__).resolve().parents[2]
# id: approach, instruction, conceptual hint, completion explanation
GUIDES=[
{
 'welcome':('Camina a la derecha hasta Uma, junto al acceso.', 'Habla con Uma. Lee su mensaje y elige RECUPERAR ENLACE para completar la bienvenida.', 'Acércate al símbolo de conversación. El mensaje tiene un final que debes confirmar.', 'Ya conoces a Uma. Ahora busca a Dani para recuperar el acceso.'),
 'access':('Continúa a la derecha; Dani te espera después de las gradas.', 'Selecciona los TRES pasos de bienvenida, uno por uno, en el orden en que los realizarías.', 'Primero escuchas la orientación, luego localizas tu destino y finalmente ingresas.', 'Acceso recuperado. El portal de la derecha permite terminar el nivel.'),
},
{
 'orientation':('Sube por los descansos del ala izquierda hasta recepción.', 'Elige UNA respuesta: necesitas información para ingresar a la universidad. ¿Qué servicio corresponde?', 'Admisiones orienta sobre el ingreso. La biblioteca se ocupa de obras y consulta.', 'Primera solicitud orientada. Busca ahora el punto de consulta del ala derecha.'),
 'resources':('Cruza al ala derecha y sube hasta el personaje de consulta.', 'Elige UNA respuesta: necesitas consultar una colección de libros y estudiar. ¿Adónde vas?', 'La biblioteca reúne obras y espacios de lectura.', 'Ya orientaste las dos solicitudes. Regresa al panel central de la planta baja.'),
 'panel':('Baja y vuelve al centro de recepción, entre las dos alas.', 'Con las dos solicitudes resueltas, habla con el personaje del panel central y confirma la restauración.', 'Este enlace se completa conversando; no requiere combatir ni recoger los tres fragmentos.', 'Recepción restaurada. Busca el portal de salida.'),
},
{
 'request':('Asciende por los primeros descansos de la torre.', 'Selecciona los TRES pasos: identifica lo que necesitas, consulta el servicio y verifica la respuesta.', 'Antes de consultar debes saber qué necesitas. Verificar viene después de recibir información.', 'Solicitud ordenada. Continúa ascendiendo para revisar una respuesta.'),
 'review':('Sigue el zigzag hacia los descansos intermedios de la torre.', 'Selecciona TRES acciones para revisar información: leerla, contrastarla y confirmar el resultado.', 'No puedes contrastar una respuesta que todavía no has leído.', 'Respuesta verificada. El siguiente personaje está en el tramo superior.'),
 'lift':('Sube por los últimos descansos y acércate al acceso superior.', 'Habla con el personaje del acceso superior y confirma RECUPERAR ENLACE.', 'Los dos enlaces anteriores deben estar listos. Este último paso es una conversación.', 'Acceso superior recuperado. Dirígete al portal de la parte alta.'),
},
{
 'symbol':('Avanza a la primera cámara y sube hasta su estación.', 'Elige UNA opción: ¿qué objeto representa un monitor? Esta actividad es solo simbólica.', 'Un monitor muestra información en una pantalla.', 'Símbolo asociado. Continúa a la estación de memoria del simulador.'),
 'simulator':('Cruza la cámara intermedia hasta la siguiente estación.', 'Observa la secuencia. Pulsa YA LO RECUERDO y repite los TRES símbolos en el mismo orden.', 'Puedes volver a observar con REINICIAR. Divide la secuencia en símbolos individuales.', 'Secuencia reconstruida. Falta estabilizar la cámara final.'),
 'room':('Continúa por los descansos hasta la cámara del extremo derecho.', 'Habla con el personaje de la cámara final y confirma su restauración.', 'La estación se habilita después del simulador; aquí basta con completar la conversación.', 'Cámaras estabilizadas. El portal ya permite avanzar.'),
},
{
 'power':('Sube a la primera pasarela de alimentación, a la derecha.', 'Selecciona TRES fases para arrancar una red ficticia: alimentación, conexión y transmisión.', 'La energía debe existir antes del enlace; los datos viajan después de conectar.', 'Alimentación recuperada. Busca el puente de conexión en la pasarela central.'),
 'nodes':('Avanza y sube por las pasarelas centrales hasta el puente.', 'Selecciona TRES nodos para ir desde el inicio hasta la meta, pasando por el enlace intermedio.', 'Comienza en Origen, utiliza Puente y termina en Destino.', 'Nodos conectados. Asciende hacia la estación de verificación.'),
 'verify':('Sigue las pasarelas ascendentes hacia el extremo derecho.', 'Selecciona TRES fases: envía una señal, comprueba su llegada y confirma el resultado.', 'La comprobación necesita una señal enviada; la confirmación se hace al final.', 'Transmisión verificada. Continúa hacia el portal superior.'),
 'secret':('Desvío opcional: explora las pasarelas altas del ala izquierda.', 'Habla con el personaje del archivo secreto para registrar este hallazgo opcional.', 'Este desvío no bloquea la salida principal.', 'Archivo descubierto. Puedes retomar la ruta principal.'),
},
{
 'pattern':('Asciende hasta la primera estación de secuencias.', 'El patrón es A, B, A, B. Selecciona sus TRES elementos siguientes, uno por uno.', 'El patrón alterna dos letras: después de B vuelve A.', 'Patrón completado. Sigue subiendo a la estación de memoria.'),
 'memory':('Continúa por la escalera de descansos hasta la estación intermedia.', 'Observa los TRES símbolos. Pulsa YA LO RECUERDO y repítelos sin cambiar el orden.', 'Asocia cada símbolo con una imagen mental. REINICIAR permite observar otra vez.', 'Memoria recuperada. Sube al último desafío de Secuencias.'),
 'sequences':('Sube al tramo superior de la escalera reconfigurable.', 'El patrón es Uno, Dos, Tres, Uno. Selecciona los CINCO elementos siguientes.', 'Es un ciclo de tres: después de Uno viene Dos; después de Tres vuelve Uno.', 'Secuencias restaurado. El portal final ya está disponible.'),
},
{
 'catalog':('Sube al primer punto de consulta de la biblioteca.', 'Elige UNA respuesta: ¿qué dato identifica a quien creó una obra y sirve para buscarla?', 'La persona que crea una obra es su autor.', 'Catálogo consultado. Busca la estación de referencias del sector superior derecho.'),
 'reference':('Asciende por las pasarelas hasta la estación superior derecha.', 'Ordena los TRES campos de esta referencia simplificada: creador, nombre de la obra y fecha.', 'En esta actividad usamos el orden Autor, Título y Año.', 'Referencia reconstruida. Baja a la pasarela de contraste del ala derecha.'),
 'contrast':('Baja al descanso del ala derecha, debajo de referencias.', 'Elige UNA respuesta: ¿qué recurso permite comprobar directamente una afirmación?', 'Consulta la fuente original; una suposición no permite verificar evidencia.', 'Información contrastada. Regresa a la sala central de lectura, abajo.'),
 'reading':('Desciende con cuidado y vuelve a la sala de lectura central.', 'Con las tres consultas resueltas, habla con el personaje de lectura y confirma la restauración.', 'La ruta vuelve al centro. Cada caída consume un corazón; usa los descansos.', 'Biblioteca restaurada. Dirígete al portal de salida.'),
},
{
 'condition':('Avanza por las primeras terrazas hasta el faro.', 'Elige UNA ruta. Regla: si el faro está activo, toma la iluminada. Estado actual: ACTIVO.', 'La condición se cumple: aplica la primera parte de la regla.', 'Primera ruta decidida. Cruza las terrazas hasta la alternativa.'),
 'alternative':('Cruza los descansos hacia la terraza central.', 'Elige UNA opción. SI hay viento fuerte: refugio; EN OTRO CASO: mirador. Viento fuerte: FALSO.', 'La condición es falsa, así que corresponde la alternativa EN OTRO CASO.', 'Alternativa resuelta. Avanza al último desafío de condiciones.'),
 'ifelse':('Continúa hasta las terrazas elevadas del extremo derecho.', 'Elige UNA opción. Si A Y NO B: ruta segura. A es verdadero y B es falso.', 'NO B es verdadero cuando B es falso. A y NO B se cumplen juntos.', 'IF_ELSE estabilizado. Continúa hacia el portal.'),
},
{
 'core1':('Sube a la primera cámara del núcleo.', 'Selecciona TRES fases: carga inicial, conexión del enlace y emisión del pulso.', 'Carga prepara el sistema; Enlace conecta; Pulso se emite al final.', 'Primera fase recuperada. Asciende a la cámara lógica.'),
 'core2':('Sigue ascendiendo hasta la segunda cámara.', 'Elige UNA respuesta: A es verdadero y B es falso. ¿Qué valor tiene A Y B?', 'Y exige que ambos sean verdaderos. Uno de ellos es falso.', 'Segunda fase recuperada. Sube a la cámara de la clave final.'),
 'core3':('Asciende por los últimos descansos hasta la cámara superior.', 'Observa los CUATRO colores, pulsa YA LO RECUERDO y reconstruye la misma secuencia.', 'El primer color vuelve al final. Usa REINICIAR si necesitas observar de nuevo.', 'Núcleo restaurado. El portal superior completa la campaña principal.'),
},
{
 'collection':('Explora el primer ramal hasta el personaje de la colección.', 'Elige UNA forma responsable de consultar una colección didáctica.', 'Solicita orientación y respeta el registro de la colección.', 'Consulta responsable registrada. Busca el archivo de cajones.'),
 'archive':('Continúa por el ramal de los cajones hasta su estación.', 'Observa los CUATRO símbolos. Pulsa YA LO RECUERDO y repite el código en el mismo orden.', 'El primer símbolo aparece también al final. Puedes observar otra vez con REINICIAR.', 'Código reconstruido. Retoma el ramal de retorno.'),
 'return':('Vuelve por el ramal de retorno al último personaje.', 'Habla con el personaje del retorno y confirma RECUPERAR ENLACE para cerrar el recorrido.', 'Este paso termina conversando, después de recuperar el archivo.', 'Archivo recuperado. Busca el portal de regreso.'),
}]

for index, overrides in enumerate(GUIDES,1):
    p=ROOT/f'Assets/CampusGlitch/Resources/CG/LevelDefinitions/Level{index:02}.json'
    d=json.loads(p.read_text(encoding='utf-8'))
    for goal in d['objectives']:
        route,instruction,hint,explanation=overrides[goal['id']]
        goal.update(routeHint=route,instruction=instruction,hint=hint,explanation=explanation)
        goal['stepHints']=[f"Paso {i+1}: {goal['choices'][choice]}." for i,choice in enumerate(goal['solution'])]
    p.write_text(json.dumps(d,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
print('Guías y explicaciones actualizadas en diez niveles; geometría y respuestas conservadas.')
