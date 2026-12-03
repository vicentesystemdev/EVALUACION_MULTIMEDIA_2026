"""Author a native, layered Aseprite animation and matching PNG exports.
Format reference: https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md
This creates a code-native UI asset; it does not edit generated backgrounds.
"""
from pathlib import Path
import struct,zlib,math
ROOT=Path(__file__).resolve().parents[2]
SOURCE=ROOT/'Assets/CampusGlitch/ArtSource/V2/InteractionFocus.aseprite'
EXPORT=ROOT/'Assets/CampusGlitch/Resources/CG/ArtV2/Shared'
SOURCE.parent.mkdir(parents=True,exist_ok=True);EXPORT.mkdir(parents=True,exist_ok=True)
W=H=64
def chunk(kind,data):return struct.pack('<IH',len(data)+6,kind)+data
def string(s):b=s.encode();return struct.pack('<H',len(b))+b
def png(path,pixels):
 def block(name,data):return struct.pack('>I',len(data))+name+data+struct.pack('>I',zlib.crc32(name+data)&0xffffffff)
 raw=b''.join(b'\0'+pixels[y*W*4:(y+1)*W*4] for y in range(H))
 path.write_bytes(b'\x89PNG\r\n\x1a\n'+block(b'IHDR',struct.pack('>IIBBBBB',W,H,8,6,0,0,0))+block(b'IDAT',zlib.compress(raw))+block(b'IEND',b''))
frames=[]
for f,duration in enumerate([120,100,80,100,120,160,180,140]):
 pixels=bytearray(W*H*4);inset=3+(1 if f in (2,3,4) else 0)
 def rect(x,y,w,h,color):
  for py in range(max(0,y),min(H,y+h)):
   for px in range(max(0,x),min(W,x+w)):pixels[(py*W+px)*4:(py*W+px)*4+4]=bytes(color)
 brass=(190,139,69,255);light=(250,234,192,255);shadow=(48,57,54,230)
 for sx in (1,-1):
  for sy in (1,-1):
   x=inset if sx==1 else W-inset-3;y=inset if sy==1 else H-inset-3
   rect(x if sx==1 else x-11,y,14,3,shadow);rect(x,y if sy==1 else y-11,3,14,shadow)
   rect(x if sx==1 else x-10,y,13,2,brass);rect(x,y if sy==1 else y-10,2,13,brass)
   rect(x+2 if sx==1 else x-4,y+2 if sy==1 else y-4,4,1,light)
 if f in (1,2,3):rect(29,1,6,2,light)
 data=bytes(pixels);png(EXPORT/f'FocusFrame_{f:02}.png',data)
 chunks=[]
 if f==0:chunks.append(chunk(0x2004,struct.pack('<6HB3x',3,0,0,0,0,0,255)+string('Marco editable')))
 chunks.append(chunk(0x2005,struct.pack('<HhhBHh5xHH',0,0,0,255,2,0,W,H)+zlib.compress(data)))
 payload=b''.join(chunks);frames.append(struct.pack('<IHHH2xI',16+len(payload),0xf1fa,len(chunks),duration,0)+payload)
header=bytearray(128);struct.pack_into('<IHHHHHIHII',header,0,128+sum(map(len,frames)),0xa5e0,len(frames),W,H,32,1,120,0,0)
header[34:36]=bytes([1,1]);struct.pack_into('<HH',header,40,16,16)
SOURCE.write_bytes(header+b''.join(frames))
# Validate every frame and zlib payload independently before Unity imports it.
raw=SOURCE.read_bytes();size,magic,count,width,height,depth=struct.unpack_from('<I5H',raw)
assert (size,magic,count,width,height,depth)==(len(raw),0xa5e0,8,64,64,32)
position=128;verified=0
while position<len(raw):
 frame_size,frame_magic,chunks,duration=struct.unpack_from('<IHHH',raw,position);assert frame_magic==0xf1fa
 cursor=position+16
 for _ in range(chunks):
  chunk_size,kind=struct.unpack_from('<IH',raw,cursor)
  if kind==0x2005:assert len(zlib.decompress(raw[cursor+26:cursor+chunk_size]))==W*H*4;verified+=1
  cursor+=chunk_size
 assert cursor==position+frame_size;position+=frame_size
assert verified==8
print('Aseprite nativo: 8 fotogramas RGBA, capa editable, PNG exportados y estructura validada.')
