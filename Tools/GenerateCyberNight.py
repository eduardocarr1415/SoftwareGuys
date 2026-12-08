from pathlib import Path
import numpy as np
import wave
RATE=22050;BPM=96;beat=60/BPM;duration=beat*128
out=np.zeros(int(duration*RATE));rng=np.random.default_rng(7301)
def add(start,length,tone):
 a=int(start*RATE);n=min(int(length*RATE),len(out)-a)
 if n>0:out[a:a+n]+=tone(np.arange(n)/RATE)
def freq(note):return 440*2**((note-69)/12)
# Slow minor chords with soft attack and release.
chords=[(45,52,57,60),(41,48,53,57),(48,55,60,64),(43,50,55,59)]
for bar in range(16):
 notes=chords[bar%4]
 def pad(t,notes=notes):
  env=np.minimum(t/.4,1)*np.minimum((beat*8-t)/.6,1)
  return env*sum(np.sin(2*np.pi*freq(n)*t+.35*np.sin(2*np.pi*.18*t)) for n in notes)*.033
 add(bar*8*beat,8*beat,pad)
for i in range(128):
 root=chords[(i//8)%4][0]-12
 add(i*beat,.43,lambda t,n=root:(np.sin(2*np.pi*freq(n)*t)+.18*np.sin(4*np.pi*freq(n)*t))*np.minimum(t/.008,1)*np.exp(-t*6)*.23)
 if i%4 in (0,2):add(i*beat,.3,lambda t:np.sin(2*np.pi*(43*t+1.3*(1-np.exp(-t*35))))*np.exp(-t*20)*.23)
 if i%4==2:add(i*beat,.16,lambda t:rng.normal(0,1,len(t))*np.exp(-t*38)*.04)
 if i%2==1:add((i+.5)*beat,.07,lambda t:rng.normal(0,1,len(t))*np.exp(-t*90)*.025)
for step in range(256):
 chord=chords[(step//16)%4];note=chord[[0,2,1,3,2,1,3,1][step%8]]+12
 def bell(t,note=note):
  return (np.sin(2*np.pi*freq(note)*t+.6*np.sin(2*np.pi*freq(note)*2*t))+.12*np.sin(6*np.pi*freq(note)*t))*np.minimum(t/.004,1)*np.exp(-t*8)*.065
 add(step*beat/2,.7,bell)
 # Quiet echo gives a spacious digital room without external samples.
 add(step*beat/2+beat*.75,.7,lambda t,bell=bell:bell(t)*.23)
edge=int(.025*RATE);out[:edge]*=np.linspace(0,1,edge);out[-edge:]*=np.linspace(1,0,edge);out*=.8/max(np.max(np.abs(out)),.001)
p=Path('Assets/SoftwareGuys/Audio/Music/MUS_CyberNight.wav')
with wave.open(str(p),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(RATE);w.writeframes((out*32767).astype('<i2').tobytes())
print('CyberNight',duration,'seconds RMS',float(np.sqrt(np.mean(out*out))))
