from pathlib import Path
import math,wave,struct,random
root=Path('Assets/SoftwareGuys/Audio')
def save(path,values):
 path.parent.mkdir(parents=True,exist_ok=True)
 with wave.open(str(path),'wb') as w:
  w.setnchannels(1); w.setsampwidth(2); w.setframerate(22050)
  w.writeframes(struct.pack('<'+'h'*len(values),*(int(max(-1,min(1,v)) * 24000) for v in values)))
for name,notes,tempo in [('Menu',[60,64,67,71,69,67,64,62],112),('Lobby',[64,67,71,72,71,67,66,62],108),('CloudCode',[62,66,69,74,71,69,66,64],126),('NeonWater',[57,60,64,67,65,64,60,59],118)]:
 beat=60/tempo
 data=[]
 for j in range(int(beat*32*22050)):
  t=j/22050;step=int(t/(beat/2));local=t%(beat/2);n=notes[step%8];f=440*2**((n-69)/12)
  env=min(1,local/.012)*math.exp(-local*8)
  lead=(math.sin(2*math.pi*f*t)+.22*math.sin(4*math.pi*f*t))*env*.12
  bass=math.sin(2*math.pi*(f/4)*t)*.11*math.exp(-(t%beat)*5)
  kick=math.sin(2*math.pi*(48*(t%beat)+2*(1-math.exp(-(t%beat)*30))))*math.exp(-(t%beat)*22)*.13
  data.append(lead+bass+kick)
 save(root/'Music'/f'MUS_{name}.wav',data)
rng=random.Random(3)
for index in range(19):
 duration=.22 if index!=4 else .8
 data=[]
 for j in range(int(duration*22050)):
  t=j/22050;f=[620,880,170,760,1046,210,530,140,200,720,1200,240,110,160,940,280,1320,95,840][index]
  phase=f*t + (300*t*t if index in [0,1,3] else 0)
  signal=math.sin(2*math.pi*phase)*.25
  if index==2:signal=signal*.25+rng.uniform(-.2,.2)
  if index==4:signal+=math.sin(2*math.pi*f*1.25*t)*.15+math.sin(2*math.pi*f*1.5*t)*.12
  data.append(signal*min(1,t/.01)*(1-t/duration)**2)
 save(root/'SoundEffects'/f'SFX_{index}.wav',data)
print('4 pistas musicales y 19 efectos originales generados')

