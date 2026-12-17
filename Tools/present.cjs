// Campus plan and eight original linocut-style prints. No external art or fonts.
const fs=require('node:fs'), {Resvg}=require('@resvg/resvg-js')
const root=__dirname+'/../Assets/Resources/'
const {lots,roads,aux}=require(root+'Present.json')
const ink='#113f48',deep='#173343',teal='#2a7c82',aqua='#89c6bc',mint='#bddacd',
      red='#cb4936',orange='#ef773d',gold='#f9b83f',light='#fff1c9',pale='#f6dfa4',sky='#88c7cb'
const rep=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('')
const box=(x,y,w,h,c)=>'<rect x="'+x+'" y="'+y+'" width="'+w+'" height="'+h+'" fill="'+c+'"/>'
const dot=(x,y,r,c)=>'<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+c+'"/>'
const stroke=(d,c,w=1)=>'<path d="'+d+'" fill="none" stroke="'+c+'" stroke-width="'+w+'"/>'
const path=(d,c)=>'<path d="'+d+'" fill="'+c+'"/>'
const rot=(x,y,d,s)=>'<g transform="rotate('+d+' '+x+' '+y+')">'+s+'</g>'
const oval=(x,y,w,h,c)=>'<ellipse cx="'+x+'" cy="'+y+'" rx="'+w+'" ry="'+h+'" fill="'+c+'"/>'
const group=(x,y,k,s)=>'<g transform="translate('+x+' '+y+') scale('+k+')">'+s+'</g>'
const dots='<defs><pattern id="p" width="4" height="4" patternUnits="userSpaceOnUse"><circle cx="2" cy="2" r=".85" fill="'+ink+'" opacity=".28"/></pattern></defs>'
function save(name,s,w=420,h=272){
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w*2+'" height="'+h*2+'" viewBox="0 0 '+w+' '+h+'">'+dots+s+'</svg>'
 fs.writeFileSync(root+'Ink/'+name+'.png',new Resvg(svg).render().asPng())
}
const X=x=>360+(x-1000)*.34, Y=y=>238+(y-765)*.34
let map=box(0,0,720,476,light)+box(0,0,720,476,'url(#p)')+
 path('M39 9H410L516 166L562 197L653 205Q658 388 532 441L528 464H153V210H39Z','#c1cf9e')
for(let [u,v,n,m] of [[510,393,6,5],[471,687,5,4],[1721,737,4,12],[1377,1010,7,5],[585,1311,2,4],[737,1311,2,4]])
 for(let i=0;i<n;i++)for(let j=0;j<m;j++)map+=dot(X(u+23*i),Y(v+24*j),3.8,'#90b080')
map+=group(X(674),Y(1302),1,path("M-29 0 A29 29 0 1 1 29 0Z",light)+oval(0,0,15.4,12,'#ab896f')+oval(0,0,13,10,pale)+box(-6,11,12,23,pale))
for(const r of roads)map+=stroke('M'+X(r.x)+' '+Y(r.y)+'L'+X(r.a)+' '+Y(r.b),light,r.w*.34)
for(const [i,a] of [...lots,...aux].entries()){
 if(a.kind==='arena'||i===6){
   let rx=a.w*.17,ry=a.d*.17
   map+=oval(X(a.x),Y(a.y),rx,ry,ink)+oval(X(a.x),Y(a.y)-1,rx*.96,ry*.95,orange)+oval(X(a.x),Y(a.y)-2,rx*.78,ry*.78,light)+oval(X(a.x),Y(a.y)-2,rx*.26,ry*.26,aqua)
   continue
 }
 for(const u of [a,...(a.wings||[])]){
  const l=X(u.x-u.w/2),t=Y(u.y-u.d/2),w=u.w*.34,h=u.d*.34
  map+=box(l-.5,t+2,w+1,h,ink)+box(l,t,w,h,a.kind==='dorm'?teal:i<8?red:'#c68451')+box(l+.85,t+.9,w-1.7,h-2,pale)+box(l,t,w,h,'url(#p)')
  for(let k=1;k<w-1;k+=3)map+=box(l+k,t+h,.95,1.34,light)
 }
}
for(let a of [...lots,...aux])for(let face of a.doors||'S'){
 const dx=face==='E'?1:face==='W'?-1:0,dy=face==='S'?1:face==='N'?-1:0
 const x=X(a.x+dx*a.w/2),y=Y(a.y+dy*a.d/2)
 map+=rot(x,y,Math.atan2(-dx,dy)*180/Math.PI,group(x,y,1,path('M0 -1L-2 3H2Z',ink)))
}
for(let [x,y] of [[1097,498],[1152,921]]){
 const track=(r,c)=>box(-r,-22.3,2*r,44.6,c)+dot(0,-22.3,r,c)+dot(0,22.3,r,c)
 let s=track(24.75,red)+track(19.4,'#709869')
 for(let j=0;j<4;j++){
  let r=20.4+j*1.23
  s+=stroke('M-'+r+' 22.3v-44.6a'+r+' '+r+' 0 0 1 '+(2*r)+' 0v44.6a'+r+' '+r+' 0 0 1 -'+(2*r)+' 0Z',pale,.35)
 }
 s+=stroke('M-18 0H18V28H-18V-28H18V0',pale,.57)+dot(0,0,5,pale)+dot(0,0,4.5,'#709869')
 map+=group(X(x),Y(y),1,s)
}
map+=dot(X(1461),Y(1067),14.6,light)+dot(X(1461),Y(1067),12.7,teal)+dot(X(1461),Y(1067),11,sky)
for(let i=0;i<84;i++)for(let k of [-1,1]){
 const u=408+i*13.71,v=657+Math.max(0,u-1197)*9/423+k*16.91
 if([460,672,1014,1197].some(x=>Math.abs(x-u)<14))continue
 map+=dot(X(u),Y(v),1.98,ink)+dot(X(u),Y(v)-.68,1.9,gold)
}
function courts(u,v,n,step=27){
 for(let j=0;j<n;j++)map+=box(X(u+j*step)-3.5,Y(v)-6.7,7,13.4,teal)+box(X(u+j*step)-3.2,Y(v)-.2,6.4,.4,pale)
}
for(let v of [699,745])courts(1048,v,6,23)
for(let v of [1137,1186])courts(1049,v,3)
for(let v of [893,939,985])courts(1248,v,1)
courts(1187,1139,6)
courts(1241,1090,4)
save('Campus24',map,720,476)
const sun=(x,y)=>rep(38,i=>rot(x,y,i*360/38,path('M'+x+' '+y+'l-4 -209h11Z',mint)))+dot(x,y,43,orange)+dot(x,y,43,'url(#p)')
const tree=(x,y,s,c)=>group(x,y,s,box(-3,-78,6,78,ink)+oval(0,-87,26,45,c)+oval(0,-87,26,45,'url(#p)')+stroke('M0 -27V-104M0 -54L-16 -83M0 -75L14 -96',ink,3))
const crane=(x,y,s)=>group(x,y,s,path('M0 18L14 7L32 23L60 1L44 34L29 35L13 13Z',light)+path('M29 35L60 1L44 34ZM13 13L32 23L29 35Z',gold))
function block(x,y,w,h,c,n,f){
 let s=box(x,y,w,h,c)+path('M'+x+' '+y+'l-14 9v'+(h-9)+'h14z',ink)
 for(let j=0;j<f;j++)for(let i=0;i<n;i++)s+=box(x+5+i*(w-7)/n,y+6+j*(h-6)/f,(w-8)/n*.69,(h-8)/f*.61,(j*6+i)%11===2?gold:ink)
 return s
}
function scene(i){
 let x=i===7||i===5?74:311
 let s=box(0,0,420,272,sky)+sun(x,74)+box(0,198,420,84,teal)+path('M58 272L189 198H229L390 272',pale)
 if(i===0)s+=block(109,31,166,173,red,13,11)+box(144,27,80,177,deep)+rep(13,j=>box(147+j*6,27,2,175,teal))+box(102,24,178,6,ink)+dot(181,45,9,orange)
 if(i===1)s+=block(52,73,321,133,light,17,6)+box(93,89,237,118,ink)+rep(32,j=>box(93+j*7.5,89,3.9,97,mint))+box(90,176,237,7,light)+rep(5,j=>box(89-j*6,206+j*5,241+j*12,3,ink))
 if(i===2){
   s+=box(0,173,420,108,ink)+path('M188 173L94 272H330L230 173Z',teal)
   for(let k=0;k<7;k++)for(const sign of [-1,1])s+=tree(210+sign*(34+k*k*4.7),175+2.5*k*k,.36+.38*k,k%2?gold:orange)
   return s+rep(9,j=>box(209-j*.42,173+j*j*1.25,1+j*.84,1+j,light))+crane(167,121,1.5)
 }
 if(i===3||i===4) {
    s=box(0,0,420,272,ink)+box(11,15,398,147,sky)+sun(285,72)+box(0,150,420,128,teal)
    for(let j=0;j<7;j++)s+=box(7+j*67,12,9,146,deep)
    s+=box(0,107,420,6,ink)+box(0,149,420,9,ink)
    if(i===3)s+=box(44,30,243,117,ink)+box(53,36,225,104,mint)+box(53,36,225,12,teal)+path('M130 123L163 59L212 119Z',red)+dot(175,101,21,teal)
    if(i===4)s+=rep(4,j=>box(12+j*101,37,94,61,j%2?red:teal)+dot(59+j*101,69,22,pale)+dot(59+j*101,69,13,orange))+box(0,111,420,46,ink)
    for(let k=0;k<3;k++)s+=group(-k*12,155+k*41,1+k*.15,rep(5,j=>box(j*98,5,6,47,deep)+box(j*98-2,0,93,10,light)+box(j*98+11,21,57,39,ink)))
    return s+(i===4?path('M99 199H221Q210 248 159 248Q116 248 99 199Z',light)+oval(160,199,61,13,red)+oval(160,199,51,9,gold):box(317,12,5,162,ink)+dot(320,77,33,ink)+dot(320,77,27,light)+stroke('M342 65L320 77L336 90',ink,4))+crane(225,133,1.34)
 }
 if(i===5)return box(0,0,420,272,teal)+box(0,197,420,75,pale)+box(155,148,46,63,ink)+box(24,22,310,164,deep)+box(35,31,288,142,sky)+box(35,31,288,12,mint)+dot(180,101,53,red)+crane(101,48,2.53)+path('M72 206H232L261 231H49Z',ink)+rep(4,j=>box(78-j*3,210+j*5,147+j*4,2,light))+path('M333 207L380 12L417 207M318 53L403 53V186L318 186',orange)+box(324,61,73,114,light)+dot(360,105,29,teal)+crane(262,176,1.48)
 if(i===6) {
    let shore=block(10,84,137,66,red,9,5)+block(161,111,81,39,light,6,3)+tree(225,151,.54,ink)+tree(130,151,.72,teal)+tree(338,151,.46,orange)
    return s+box(0,149,420,128,teal)+shore+'<g opacity=".52" transform="translate(0 301) scale(1 -1)">'+shore+'</g>'+rep(29,j=>box(j*53%400,153+j*4,36+j%8,1.5,mint))+crane(231,156,1.04)
 }
 if(i===7)s+=oval(217,172,190,51,ink)+box(27,111,380,66,deep)+rep(43,j=>box(32+j*8.7,111,4.1,70,j%3?teal:gold))+oval(217,103,193,57,light)+oval(217,97,166,44,aqua)+oval(217,90,78,19,teal)+box(147,162,127,46,ink)+box(149,164,123,7,gold)
 return s+tree(43,226,1.11,teal)+tree(382,234,1.17,ink)+tree(344,229,.86,orange)+tree(4,237,1.54,ink)+crane(248,182,1.48)
}
if(!process.argv.includes('--map-only'))for(let i=0;i<8;i++)save('Plate'+(10+i),scene(i)+box(0,0,420,272,'url(#p)')+stroke('M3 3H417V269H3Z',light,3))
