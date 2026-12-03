"""Direct authenticated localhost client for the installed Unity Pipeline package.
Tokens are read from the ignored descriptor, never printed or persisted.
Alternative to CLI when its process discovery is unavailable.
"""
import json,sys,urllib.request
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
def request(route,payload=None,timeout=25):
 d=json.loads((ROOT/'Library/Pipeline/.unity-pipeline-port').read_text(encoding='utf-8-sig'))
 port=int(d['port'])
 if not 7800<=port<=7849: raise ValueError('Unexpected editor port')
 req=urllib.request.Request(f'http://127.0.0.1:{port}{route}',data=None if payload is None else json.dumps(payload).encode(),headers={'Authorization':'Bearer '+d['evalToken'],'Content-Type':'application/json'})
 with urllib.request.urlopen(req,timeout=timeout) as response:return json.load(response)
if __name__=='__main__':
 try:print(json.dumps(request(sys.argv[1],json.loads(sys.argv[2]) if len(sys.argv)>2 else None),ensure_ascii=True))
 except Exception as e: print(type(e).__name__+': '+str(e));sys.exit(1)
