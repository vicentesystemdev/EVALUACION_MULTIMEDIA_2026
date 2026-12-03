"""Read-only Unity asset inventory. Never moves/deletes assets or .meta files."""
from pathlib import Path
import collections, csv, hashlib, json, re
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Docs/V2'
OUT.mkdir(parents=True, exist_ok=True)
roots = ['Assets/CampusGlitch', 'Assets/Art', 'ArtSource', 'CAMPUS_GLITCH_ASSETS_2D_COMPLETO', 'Docs/Arte', 'Docs/GDD', 'Docs/QA', 'Packages', 'ProjectSettings']
paths = sorted({p for r in roots for p in (ROOT/r).rglob('*') if p.is_file() and p.suffix != '.meta'})
sources = [(p, p.read_text(encoding='utf-8', errors='replace')) for p in paths if p.suffix in {'.cs','.unity','.prefab','.asset','.json','.mat','.controller','.anim'}]
guid_refs = collections.defaultdict(list)
loads = []
for p, text in sources:
    rel = p.relative_to(ROOT).as_posix()
    for guid in set(re.findall(r'guid: ([0-9a-f]{32})', text)): guid_refs[guid].append(rel)
    if p.suffix == '.cs': loads.append((rel, text))
rows, groups = [], collections.defaultdict(list)
for p in paths:
    if p.suffix.lower() not in {'.png','.jpg','.jpeg','.webp','.aseprite','.wav','.mp3','.ogg','.ttf','.otf','.anim','.controller','.prefab','.unity'}: continue
    rel = p.relative_to(ROOT).as_posix()
    digest = hashlib.sha256(p.read_bytes()).hexdigest()
    groups[digest].append(rel)
    size, alpha = '', ''
    try:
        with Image.open(p) as im: size=f'{im.width}x{im.height}'; alpha='alpha' if 'A' in im.getbands() else 'opaque'
    except (OSError, ValueError): pass
    meta = Path(str(p)+'.meta')
    text = meta.read_text(errors='replace') if meta.exists() else ''
    match = re.search(r'^guid: ([0-9a-f]{32})', text, re.M)
    refs = guid_refs.get(match[1], []) if match else []
    resource = rel.split('/Resources/',1)[1].rsplit('.',1)[0] if '/Resources/' in rel else ''
    mentions = [f for f,t in loads if resource and (resource in t or p.stem in t)]
    usage = 'GUID referenciado' if refs else 'Carga por texto candidata' if mentions else 'Dinámico: requiere ejecución' if resource else 'Sin referencia detectada: no prueba ausencia'
    level = re.search(r'(?:Level|Level_|L|Piso)(\d{1,2})', rel)
    rows.append(dict(path=rel,type=p.suffix,resolution=size,bytes=p.stat().st_size,alpha=alpha,sha256=digest,level=level[1] if level else 'por determinar',usage=usage,dependencies=';'.join(refs+mentions),quality='pendiente revisión visual',provenance='existente; licencia por verificar',action='conservar hasta verificar en Unity'))
with (OUT/'Inventario_Recursos.csv').open('w',encoding='utf-8-sig',newline='') as f:
    writer=csv.DictWriter(f,fieldnames=list(rows[0]) if rows else ['path']);writer.writeheader();writer.writerows(rows)
(OUT/'Duplicados_SHA256.json').write_text(json.dumps({k:v for k,v in groups.items() if len(v)>1},indent=2,ensure_ascii=False),encoding='utf-8')
critical = ['CGWorld','CGGame','CGData','CGEntities','CGCampusDepthStage','CGCampusVisual','CGLevelOneStage','CGCampusActor','CGCampusActors','CGAnimatedProp','CGCamera2DRuntime','CGAbilities','CGAbilityVisual','CGCampusHUD','CGCampusMapUI','CGAudio','CGMobileUI','CGTouch','CGSettingsRuntime','CGEditorWorldPreview']
dependency=[]
for p,t in sources:
    if p.stem not in critical: continue
    dependency.append(f'| {p.relative_to(ROOT).as_posix()} | '+', '.join(sorted(set(re.findall(r"\bCG[A-Z]\w+",t))-{p.stem}))+' |')
(OUT/'Auditoria_Tecnica.md').write_text('# Auditoría de dependencias\n\nInventario estático, no validación de ejecución. No se elimina ningún recurso. Cargas construidas mediante concatenación no pueden descartarse como no utilizadas.\n\n| Archivo | Tipos relacionados |\n|---|---|\n'+'\n'.join(dependency)+f'\n\nArchivos inspeccionados: {len(paths)}. Recursos catalogados: {len(rows)}. Grupos de duplicados: {sum(len(v)>1 for v in groups.values())}.\n\nBloqueos iniciales: funciones de integración LAN ausentes; interacción por X; tres fragmentos obligatorios; cámara sin límites Y; fondos repetidos; licencia/editor no conectado. El checkout CAMPUS_GLITCH es otro repositorio y su build anterior no contiene estos cambios.\n',encoding='utf-8')
print(json.dumps({'files_scanned':len(paths),'assets':len(rows),'duplicate_groups':sum(len(v)>1 for v in groups.values())}))
