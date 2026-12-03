"""Conservative ballistic reachability over authored platforms, not a Unity simulation."""
from pathlib import Path
import json,math
ROOT=Path(__file__).resolve().parents[2]
GRAVITY=9.81*3.2
JUMP=14.4
SPEED=3.5 # main routes must be walk-jump reachable, without dash
def reachable(a,b):
 dy=b['y']+b['height']/2-(a['y']+a['height']/2)
 disc=JUMP*JUMP-2*GRAVITY*dy
 if disc<0:return False
 time=(JUMP+math.sqrt(disc))/GRAVITY
 gap=max(0,abs(a['x']-b['x'])-(a['width']+b['width'])/2+.76)
 return gap<=SPEED*time*.9
def check(d):
 surfaces=d['ground']+d['platforms']
 start={i for i,p in enumerate(surfaces) if abs(p['x']-d['spawn']['x'])<=p['width']/2 and abs(p['y']+p['height']/2-d['spawn']['y'])<1}
 visited=set(start)
 changed=True
 while changed:
  changed=False
  for i,a in enumerate(surfaces):
   if i not in visited:continue
   for j,b in enumerate(surfaces):
    if j not in visited and reachable(a,b):visited.add(j);changed=True
 failures=[]
 targets=[('exit',d['exit'])]+[(o['id'],o['point']) for o in d['objectives'] if not o['optional']]
 for name,point in targets:
  if not any(i in visited and abs(p['x']-point['x'])<=p['width']/2-.2 and -.4<=point['y']-(p['y']+p['height']/2)<=1.8 for i,p in enumerate(surfaces)):failures.append(name)
 ids={o['id'] for o in d['objectives']}
 for o in d['objectives']:
  for parent in filter(None,o['requires'].split(',')):
   if parent not in ids:failures.append('missing dependency '+parent)
 return dict(level=d['id'],result='PASA' if not failures else 'FALLA',failures=failures,surfaces=len(surfaces),reachable_surfaces=len(visited),scope='Modelo balístico estático; no comprueba colisiones intermedias ni sustituye Unity')
results=[check(json.loads(p.read_text(encoding='utf-8'))) for p in sorted((ROOT/'Assets/CampusGlitch/Resources/CG/LevelDefinitions').glob('*.json'))]
out=ROOT/'Docs/QA/V2';out.mkdir(parents=True,exist_ok=True)
(out/'rutas_estaticas.json').write_text(json.dumps(dict(jump_height=JUMP**2/(2*GRAVITY),results=results),indent=2,ensure_ascii=False),encoding='utf-8')
for r in results:print(r['level'],r['result'],r['failures'])
raise SystemExit(any(r['failures'] for r in results))
