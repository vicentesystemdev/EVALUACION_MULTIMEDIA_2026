from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2]
lines=['# Cómo completar Juego V2','',
 'Sigue el objetivo de la esquina superior derecha. La dirección y el símbolo dorado señalan la siguiente estación disponible. Acércate al personaje: aparece la señal de interacción con tu tecla configurada. Completa su conversación y comienza la actividad o confirma RECUPERAR ENLACE.','',
 'Abre PLAN Y MOCHILA para consultar tareas LISTO, AHORA y DESPUÉS. Los tres fragmentos son hallazgos opcionales: no bloquean el portal. Una vez recuperados los enlaces principales, la guía cambia a la salida.','',
 'En los desafíos seleccionas una opción en cada paso. PISTA muestra el siguiente elemento; REINICIAR permite empezar otra vez. En memoria primero observa y pulsa YA LO RECUERDO. Una respuesta incorrecta vuelve al primer paso y lo indica dentro del panel.','',
 'Activa el checkpoint cuando llegues. Cada caída consume un corazón y te devuelve al último punto guardado; sin corazones puedes reintentar desde Game Over. Los botiquines y celdas se usan en la mochila. Evita o combate a los bugs para avanzar por las plataformas.','']
for p in sorted((ROOT/'Assets/CampusGlitch/Resources/CG/LevelDefinitions').glob('*.json')):
 d=json.loads(p.read_text(encoding='utf-8'))
 lines += [f"## {'Extra' if d['index']==9 else 'Nivel '+str(d['index']+1)} · {d['title']}",'']
 for i,g in enumerate(d['objectives'],1):
  lines += [f"{i}. **{g['title']}{' (opcional)' if g['optional'] else ''}.** {g['routeHint']} {g['instruction']}",'']
 lines += ['Al completar los enlaces principales, sigue la indicación al portal y actívalo para terminar.','']
 (ROOT/'Docs/V2/COMO_COMPLETAR_LOS_NIVELES.md').write_text('\n'.join(lines),encoding='utf-8')
print('Guía de los diez niveles escrita desde sus definiciones activas.')
