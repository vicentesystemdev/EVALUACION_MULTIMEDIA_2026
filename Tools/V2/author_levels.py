"""Authored routes, not random maps. Shared JSON for Unity and visual lab."""
from pathlib import Path
import json
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Assets/CampusGlitch/Resources/CG/LevelDefinitions'
OUT.mkdir(parents=True,exist_ok=True)
def p(x,y,w=5): return dict(x=x,y=y,width=w,height=.28,requires='',moveX=0,moveY=0,period=5,id='')
def v(x,y): return dict(x=x,y=y)
def g(key,title,kind,x,y,choices=(),solution=(),requires='',instruction='',hint='',optional=False):
 return dict(id=key,title=title,kind=kind,point=v(x,y),choices=list(choices),solution=list(solution),requires=requires,instruction=instruction,hint=hint,optional=optional,explanation=title+' · enlace restaurado.')
titles=['El despertar del Guardián','El campus desconectado','Conexiones perdidas','Laboratorio inestable','Red caída','El código de secuencias','El conocimiento perdido','Entre dos caminos','El núcleo de la anomalía','El archivo secreto']
zones=['Acceso · Héroes del Acre','Recepción y servicios estudiantiles','Servicios administrativos · torre ficticia','Health Labs · simulación educativa','Centro de Desarrollo · Sistemas','Aulas dinámicas','Biblioteca · sede La Paz, sexto piso','Terraza, lounge y solarium','Clínica ilustrada y núcleo digital','Archivo educativo · ubicación ficticia']
colors=[(0.8,.43,.18),(.35,.57,.61),(.72,.58,.38),(.4,.65,.58),(.38,.56,.6),(.73,.55,.27),(.66,.48,.29),(.55,.57,.65),(.5,.54,.63),(.67,.54,.37)]
layouts=[]
def level(i,width,height,spawn,exit,checkpoint,platforms,goals,fragments,enemies=()):
 c=colors[i]
 d=dict(schemaVersion=3,index=i,id=f'campus-{i+1:02}',title=titles[i],identity=zones[i],mechanic=goals[0]['title'],introduction='Explora '+zones[i]+'. Cada objetivo transforma el ambiente. Los fragmentos son opcionales.',length=width,height=height,spawn=v(*spawn),exit=v(*exit),checkpointPoint=v(*checkpoint),checkpoint=checkpoint[0],terminal=goals[-1]['point']['x'],portal=exit[0],cameraSize=5.7,parallax=.14 if i in (0,7) else .035,accent=dict(r=c[0],g=c[1],b=c[2],a=1),gaps=[],ground=[dict(x=width/2,y=-.5,width=width,height=1,id='base',requires='',moveX=0,moveY=0,period=5)],platforms=platforms,objectives=goals,fragments=[v(*f) for f in fragments],enemies=list(enemies),background={0:'CG/ArtV2/Level01/AccessDawn',4:'CG/ArtV2/Level05/DevelopmentNetwork',6:'CG/ArtV2/Level07/LibraryAtrium'}.get(i,''))
 for n,s in enumerate(platforms):s['id']=f'{i}-platform-{n}'
 layouts.append(d)
level(0,54,13,(2,.2),(50,.9),(28,.3),[p(12,2),p(17,4),p(33,2),p(38,4)],[
 g('welcome','Conocer a la guía','explore',8,.9),
 g('access','Activar el acceso','order',32,.9,['Escuchar','Orientarse','Ingresar'],[0,1,2],'welcome','Ordena los pasos de bienvenida.',hint='Escucha antes de localizar tu destino.')],[(17,5.2),(38,5.2),(45,1.1)],(21,43))
level(1,46,16,(23,.2),(23,.9),(23,.3),[p(8,2),p(13,4),p(18,6),p(28,2),p(33,4),p(38,6),p(23,8,7)],[
 g('orientation','Orientar una solicitud','classify',13,5,['Admisiones','Biblioteca','Simulación'],[0],instruction='Necesito información para ingresar. ¿A dónde voy?'),
 g('resources','Localizar recursos','classify',38,7,['Clínica','Biblioteca','Recepción'],[1],instruction='Necesito consultar una colección y estudiar.'),
 g('panel','Restaurar el panel central','explore',23,1,requires='orientation,resources')],[(8,3.1),(23,9.1),(38,7.1)])
level(2,27,32,(3,.2),(15,25.2),(20,9.1),[p(x,2.2*(n+1),6) for n,x in enumerate([7,12,17,20,15,10,6,11,16,20,15])],[
 g('request','Ordenar una solicitud','order',12,5.4,['Identificar','Consultar','Verificar'],[0,1,2],instruction='Ordena un proceso ficticio de atención.'),
 g('review','Verificar respuesta','order',10,14.2,['Leer','Contrastar','Confirmar'],[0,1,2],'request'),
 g('lift','Reactivar ascensor','explore',20,23,requires='review')],[(7,3.3),(6,16.5),(15,25.3)])
level(3,62,19,(3,.2),(58,7.4),(30,.3),[p(9,2),p(14,4),p(19,6),p(26,2),p(31,4),p(36,6),p(43,2),p(48,4),p(53,6),p(58,6,6)],[
 g('symbol','Asociar símbolos','match',19,7,['Pantalla','Mesa','Archivo'],[0],instruction='Asocia el monitor con su símbolo. Sin procedimientos clínicos.'),
 g('simulator','Restaurar simulador ficticio','memory',36,7,['Círculo','Triángulo','Cuadrado'],[2,0,1],'symbol','Observa y recuerda el orden.'),
 g('room','Estabilizar la cámara','explore',58,7,requires='simulator')],[(14,5.2),(31,5.2),(53,7.2)],(23,40))
level(4,56,23,(3,.2),(48,17),(28,8.3),[p(8,2),p(13,4),p(18,6),p(23,8),p(28,8,6),p(33,10),p(38,12),p(43,14),p(48,16,8),p(8,8),p(8,5),p(18,12,6),p(23,14)],[
 g('power','Reconectar alimentación','order',13,5,['Energía','Enlace','Datos'],[0,1,2],instruction='Ordena el arranque de una red completamente ficticia.'),
 g('nodes','Conectar nodos','connect',28,9,['Origen','Puente','Destino'],[0,1,2],'power','Traza la ruta pasando por el enlace.'),
 g('verify','Verificar transmisión','order',48,17,['Enviar','Comprobar','Confirmar'],[0,1,2],'nodes'),
 g('secret','Descubrir archivo secreto','explore',8,9,optional=True)],[(18,13.2),(23,15.2),(43,15.2)],(20,40))
level(5,44,30,(3,.2),(36,23),(19,10.3),[p(7,2),p(12,4),p(17,6),p(22,8),p(19,10),p(14,12),p(19,14),p(24,16),p(29,18),p(34,20),p(36,22,8),p(9,8)],[
 g('pattern','Deducir el patrón','sequence',17,7,['A','B','C'],[0,1,0],instruction='Continúa A, B, A, B...'),
 g('memory','Recuperar memoria visual','memory',19,15,['Sol','Luna','Estrella'],[1,2,0],'pattern','Recuerda la secuencia antes de ejecutarla.'),
 g('sequences','Resolver a Secuencias','sequence',36,23,['Uno','Dos','Tres'],[1,2,0,1,2],'memory','Continúa: uno, dos, tres, uno...')],[(9,9.2),(29,19.2),(36,23.2)])
level(6,52,26,(24,.2),(24,1),(23,8.3),[p(18,2),p(13,4),p(8,6),p(13,8),p(18,10),p(23,12),p(28,14),p(33,16),p(38,18),p(43,20),p(33,4),p(38,6),p(33,8),p(28,10),p(23,8,6),p(43,10)],[
 g('catalog','Consultar catálogo','classify',8,7,['Autor','Color del lomo','Altura del libro'],[0],instruction='¿Qué dato permite buscar una obra por su creador?'),
 g('reference','Reconstruir referencia','order',38,19,['Autor','Título','Año'],[0,1,2],'catalog','Ordena una referencia simplificada.'),
 g('contrast','Contrastar información','match',43,11,['La fuente original','Una suposición','El color'],[0],'reference','¿Qué debes consultar para verificar una afirmación?'),
 g('reading','Restaurar sala de lectura','explore',24,1,requires='catalog,reference,contrast')],[(13,9.2),(43,21.2),(33,9.2)])
level(7,86,26,(3,.2),(80,15),(42,8.3),[p(9,2,6),p(15,4,6),p(21,6,6),p(27,8,6),p(33,10,6),p(39,8,7),p(45,8,7),p(51,10,6),p(57,12,6),p(63,14,6),p(69,16,6),p(75,14,6),p(80,14,7),p(33,4,6),p(39,2,6),p(45,4,6),p(51,6,6)],[
 g('condition','Elegir condición','conditional',21,7,['Iluminada','Oscura','Ninguna'],[0],instruction='Si el faro está activo, usa la ruta iluminada. Faro: ACTIVO.'),
 g('alternative','Resolver alternativa','conditional',45,9,['Refugio','Mirador','Esperar siempre'],[1],'condition','IF viento fuerte: refugio; ELSE: mirador. Viento fuerte=FALSO.'),
 g('ifelse','Estabilizar IF_ELSE','conditional',75,15,['Segura','Bloqueada','Reinicio'],[0],'alternative','Si A y NO B: salida segura. A=true; B=false.')],[(33,11.2),(39,3.2),(69,17.2)])
level(8,60,34,(3,.2),(54,27),(29,12.3),[p(8,2),p(13,4),p(18,6),p(23,8),p(28,10),p(29,12,8),p(24,14),p(29,16),p(34,18),p(39,20),p(44,22),p(49,24),p(54,26,8)],[
 g('core1','Núcleo · fase secuencial','order',18,7,['Carga','Enlace','Pulso'],[0,1,2],instruction='Ordena el pulso del núcleo.'),
 g('core2','Núcleo · fase lógica','conditional',29,17,['Verdadero','Falso','Ambos'],[1],'core1','A=true, B=false. ¿Cuál es A Y B?'),
 g('core3','Núcleo · restauración final','memory',54,27,['Cian','Ámbar','Violeta'],[0,2,1,0],'core2','Reconstruye la clave simbólica.')],[(13,5.2),(39,21.2),(49,25.2)])
level(9,40,23,(19,.2),(19,1),(18,8.3),[p(13,2),p(8,4),p(13,6),p(18,8),p(23,10),p(28,12),p(33,14),p(28,16),p(23,18),p(8,10),p(8,7),p(18,12)],[
 g('collection','Reconocer la colección','match',8,5,['Con orientación','Sin registro','Alterando piezas'],[0],instruction='¿Cómo se consulta responsablemente una colección didáctica?'),
 g('archive','Recordar el archivo','memory',23,19,['Círculo','Rombo','Estrella'],[2,1,0,2],'collection','Repite el código de los cajones.'),
 g('return','Cerrar la exploración','explore',19,1,requires='archive')],[(8,11.2),(33,15.2),(18,13.2)])
for d in layouts:
 path=OUT/f"Level{d['index']+1:02}.json"
 if path.exists():continue # authored JSON edits are authoritative; never overwrite evolved layouts
 path.write_text(json.dumps(d,ensure_ascii=False,indent=2),encoding='utf-8')
print(f'Authored {len(layouts)} independent routes')
