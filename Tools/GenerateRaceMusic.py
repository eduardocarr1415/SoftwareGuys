from pathlib import Path
import numpy as np,wave
RATE=22050
for name,bpm,roots,melody,night in [('CloudCode',128,[48,53,55,48],[72,76,79,76,74,76,81,79],False),('NeonWater',110,[38,46,41,45],[62,69,65,72,62,67,65,69],True)]:
 beat=60/bpm;duration=beat*128;t=np.arange(int(duration*RATE))/RATE
 out=np.zeros_like(t);rng=np.random.default_rng(41 if night else 17)
 for step in range(256):
  start=step*beat/2;idx=(t>=start)&(t<start+beat*.85);u=t[idx]-start
  note=melody[step%8]+(0 if (step//32)%2==0 else -12);freq=440*2**((note-69)/12)
  envelope=np.minimum(u/.008,1)*np.exp(-u*(9 if not night else 5))
  tone=np.sin(2*np.pi*freq*u)+(.22 if night else .36)*np.sin(4*np.pi*freq*u)
  out[idx]+=tone*envelope*(.12 if night else .15)
 for step in range(128):
  start=step*beat;idx=(t>=start)&(t<start+beat);u=t[idx]-start
  f=440*2**((roots[(step//16)%4]-69)/12)
  out[idx]+=(np.sin(2*np.pi*f*u)+.23*np.sin(4*np.pi*f*u))*np.exp(-u*4)*.18
  out[idx]+=np.sin(2*np.pi*(48*u+1.8*(1-np.exp(-u*35))))*np.exp(-u*24)*.25
  if step%2==1:out[idx]+=rng.normal(0,1,len(u))*np.exp(-u*27)*.065
 for step in range(256):
  start=(step+.5)*beat/2;idx=(t>=start)&(t<start+.055);u=t[idx]-start
  out[idx]+=rng.normal(0,1,len(u))*np.exp(-u*95)*.035
 edge=int(.025*RATE);out[:edge]*=np.linspace(0,1,edge);out[-edge:]*=np.linspace(1,0,edge)
 out*=.82/max(np.max(np.abs(out)),.001)
 path=Path('Assets/SoftwareGuys/Audio/Music')/f'MUS_{name}.wav'
 with wave.open(str(path),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(RATE);w.writeframes((out*32767).astype('<i2').tobytes())
 print(name,'seconds',round(duration,2),'RMS',round(float(np.sqrt(np.mean(out*out))),4))
