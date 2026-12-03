"""Original procedural musical sketches; no sampled or third-party recordings."""
from pathlib import Path
import math,struct,wave
ROOT=Path(__file__).resolve().parents[2]
out=ROOT/'Assets/CampusGlitch/Resources/CG/Sound/V2'
out.mkdir(parents=True,exist_ok=True)
rate=22050;seconds=16
roots=[48,50,45,53,48,55,52,50,45,57]
patterns=[[0,4,7,11,7,4],[0,7,9,4],[0,3,7,10],[0,4,9,7],[0,7,12,4],[0,2,7,9,4,7],[0,4,7,9],[0,5,9,12],[0,3,6,7],[0,7,3,10]]
for level,root in enumerate(roots):
 data=bytearray();pattern=patterns[level];beat=.5+(level%3)*.125
 for sample in range(rate*seconds):
  t=sample/rate;step=int(t/beat);phase=t%beat
  midi=root+pattern[step%len(pattern)];freq=440*2**((midi-69)/12)
  envelope=math.exp(-phase*(4+level%3))*(1-math.exp(-phase*55))
  piano=(math.sin(2*math.pi*freq*t)+.23*math.sin(4*math.pi*freq*t))*envelope*.1
  bass=math.sin(2*math.pi*(440*2**((root-12-69)/12))*t)*.025*(.7+.3*math.sin(t*.5))
  pad=sum(math.sin(2*math.pi*(440*2**((root+n-69)/12))*t) for n in (0,7,12))*.008
  fade=min(1,t/.12,(seconds-t)/.12)
  data.extend(struct.pack('<h',int(max(-1,min(1,(piano+bass+pad)*fade))*32767)))
 with wave.open(str(out/f'Level{level+1:02}.wav'),'wb') as f:f.setparams((1,2,rate,0,'NONE','not compressed'));f.writeframes(data)
print('10 original procedural musical sketches, 16 seconds each; listening QA pending')
