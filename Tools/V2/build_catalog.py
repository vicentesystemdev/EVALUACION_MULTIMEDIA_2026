from pathlib import Path
import json,csv,subprocess
from PIL import Image
ROOT=Path(__file__).resolve().parents[2]
levels=[json.loads(p.read_text(encoding='utf-8')) for p in sorted((ROOT/'Assets/CampusGlitch/Resources/CG/LevelDefinitions').glob('*.json'))]
images={}
for d in levels:
 d['asset']='Assets/CampusGlitch/Resources/'+d['background']+'.png'
 path=ROOT/d['asset']
 if path.exists():
  with Image.open(path) as im:images[d['asset']]=f'{im.width} × {im.height} px'
assets=list(csv.DictReader((ROOT/'Docs/V2/Inventario_Recursos.csv').open(encoding='utf-8-sig')))
routes=json.loads((ROOT/'Docs/QA/V2/rutas_estaticas.json').read_text(encoding='utf-8'))['results']
missions_path=ROOT/'Docs/QA/V2/misiones_unity.json'
missions=json.loads(missions_path.read_text(encoding='utf-8'))['results'] if missions_path.exists() else []
physics=json.loads((ROOT/"Docs/QA/V2/fisicas_unity.json").read_text(encoding="utf-8"))["results"]
functional=json.loads((ROOT/"Docs/QA/V2/funcional_unity.json").read_text(encoding="utf-8"))["results"]
guidance_path=ROOT/"Docs/QA/V2/guia_unity.json"
guidance=json.loads(guidance_path.read_text(encoding="utf-8"))["results"] if guidance_path.exists() else []
tracked=set(subprocess.check_output(["git","ls-files"],cwd=ROOT).decode().splitlines())
evidence={i:[p.relative_to(ROOT).as_posix() for p in (ROOT/'Docs/QA/V2').glob(f'Level{i+1:02}*.png') if p.relative_to(ROOT).as_posix() in tracked] for i in range(10)}
out=ROOT/'Tools/VisualStudio/catalog.json'
out.write_text(json.dumps(dict(levels=levels,images=images,assets=assets,routes=routes,missions=missions,physics=physics,functional=functional,guidance=guidance,evidence=evidence),ensure_ascii=False),encoding='utf-8')
print(f'{len(levels)} niveles, {len(images)} fondos, {len(assets)} recursos')
