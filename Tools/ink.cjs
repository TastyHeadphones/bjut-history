// Original vector artwork for the Unity interface. Run with the Ma Shan Zheng
// regular TTF as argument. See README for the rasterizer and the font source.
const fs=require('node:fs'), path=require('node:path')
const {Resvg}=require('@resvg/resvg-js')
const brush=process.argv[2]
if(!brush)throw Error('Pass MaShanZheng-Regular.ttf')
const dir=path.join(__dirname,'../Assets/Resources/Ink')
fs.mkdirSync(dir,{recursive:true})
const paper='#fff1cd', ivory='#fff6db', gold='#efbc65', dark='#143e3c', teal='#25605a',
      sage='#83a28a', fog='#b6c5a2', red='#b63724', vermilion='#db5031', ink='#182e2b'
let seed=410
const rnd=()=> (seed=seed*16807%2147483647)/2147483647
const repeat=(n,fn)=>Array.from({length:n},(_,i)=>fn(i)).join('')
const pathD=(d,c,edge='none',w=1)=>`<path d="${d}" fill="${c}" stroke="${edge}" stroke-width="${w}"/>`
const stroke=(d,c,w=1)=>pathD(d,'none',c,w)
const rect=(x,y,w,h,c,other='')=>`<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="${c}" ${other}/>`
const circle=(x,y,r,c,b='none',w=1)=>`<circle cx="${x}" cy="${y}" r="${r}" fill="${c}" stroke="${b}" stroke-width="${w}"/>`
const g=(a,items)=>`<g ${a}>${items}</g>`
const at=(x,y,s,items)=>g(`transform="translate(${x} ${y}) scale(${s})"`,items)
const fade=(opacity,items)=>g(`opacity="${opacity}"`,items)
const rot=(a,x,y,items)=>g(`transform="rotate(${a} ${x} ${y})"`,items)
function star(x,y,r,c){
  const d=repeat(10,i=>{
    const a=i*Math.PI/5, m=i%2?r*.434:r
    return (i?'L':'M')+(x+Math.sin(a)*m)+' '+(y-Math.cos(a)*m)
  })
  return pathD(d+'Z',c)
}
const brushText=(x,y,size,color,label)=>`<text x="${x}" y="${y}" font-family="Ma Shan Zheng" font-size="${size}" fill="${color}">${label}</text>`
const patterns=`<defs>
<pattern id="tone" width="4" height="4" patternUnits="userSpaceOnUse"><circle cx="1" cy="1" r="0.75" fill="${dark}"/><circle cx="3" cy="3" r="0.75" fill="${dark}"/></pattern>
<pattern id="lines" width="4.5" height="4.5" patternTransform="rotate(30)" patternUnits="userSpaceOnUse"><path d="M1 0v5" stroke="${dark}" stroke-width=".82"/></pattern>
<pattern id="dots" width="5" height="5" patternUnits="userSpaceOnUse"><circle cx="1.5" cy="1.5" r=".89" fill="${ivory}"/><circle cx="4" cy="4" r=".89" fill="${ivory}"/></pattern>
</defs>`
function print(name,w,h,items,scale=2){
  const source=`<svg xmlns="http://www.w3.org/2000/svg" width="${w*scale}" height="${h*scale}" viewBox="0 0 ${w} ${h}">${patterns}${items}</svg>`
  const art=new Resvg(source,{font:{loadSystemFonts:false,fontFiles:[brush]}})
  fs.writeFileSync(path.join(dir,name+'.png'),art.render().asPng())
}
// Folded crane also appears on tickets, punched marks and postmarks.
function bird(base,light,shade,accent){
  return pathD('M3 27L19 13L48 39L79 1L73 36L117 16L81 54L98 75L58 66L40 52L19 22Z',base)
       +pathD('M3 27L19 13L19 22ZM19 13L48 39L40 52L19 22ZM48 39L79 1L59 49Z',light)
       +pathD('M79 1L73 36L59 49ZM47 38L59 49L40 52L19 18Z',shade)
       +pathD('M40 52L117 16L82 53L69 54L58 66Z',base)
       +pathD('M40 52L117 16L58 57ZM69 54L82 53L98 75Z',light)
       +pathD('M58 57L117 16L69 54L58 66Z',shade)
       +pathD('M58 66L69 54L98 75Z',accent)
}
const folded=bird(paper,'#fffbe6','#e5a955','#c55c38')
print('Flight',120,78,folded,4)
print('Fold',120,78,bird('white','white','white','white'),2)
const white='white'
const sprays=repeat(2,s=>g(`transform="translate(${s?160:0} 0) scale(${s?-1:1} 1)"`,
  stroke('M80 149Q4 137 18 61',white,3)+repeat(10,j=>rot(-j*9.6,80,80,
   pathD('M19 82Q7 77 9 61Q17 66 19 82M21 81Q19 69 31 62Q31 73 21 81',white)))))
const emblem=()=>circle(80,80,77,'none',white,2.3)+circle(80,80,72.4,'none',white,1.4)+sprays+
 star(80,27,12,white)+star(53,35,6,white)+star(107,35,6,white)+
 at(33,42,.79,bird(white,white,'none',white))+stroke('M44 109L80 125L117 109M52 117L80 130L110 117',white,3)+
 stroke('M40 40L30 34M120 40L130 34',white,2)
print('Badge',160,160,emblem())
print('Stamp',160,160,circle(80,80,76,'none',white,4)+circle(80,80,69,'none',white,1.8)+
 repeat(6,j=>rot((j-2.5)*21,80,80,brushText(69,35,21,white,'北京校园手记'[j])))+
 at(47,42,.57,bird(white,white,'none',white))+star(28,74,7,white)+star(132,74,7,white)+
 stroke('M15 86H145 M28 118H132',white,2)+brushText(58,113,29,white,'16:10')+star(80,133,10,white))
print('Clock',120,120,circle(60,60,58,dark)+circle(60,60,55,paper,gold,2)+circle(60,60,50,'none',teal,1)+
 repeat(60,i=>rot(i*6,60,60,rect(60-(i%5?.55:1.7),13,i%5?1.1:3.4,i%5?4:10,teal)))+
 star(60,34,7,red)+stroke('M60 60L83 77',dark,6)+stroke('M60 60L95 40',dark,3.5)+
 stroke('M55 52L76 95',vermilion,1.6)+circle(60,60,5,red)+circle(60,60,2,gold))
print('Star',42,42,star(21,22.5,21,white),3)
print('Compass',70,92,stroke('M30 16V3L40 16V3',teal,2)+circle(35,55,24,'none',teal,1.3)
  +circle(35,55,20,'none',teal,.7)+repeat(4,i=>rot(90*i,35,55,
   pathD('M35 22L41 55L35 52L29 55Z',i?dark:red,teal,.8)+pathD('M35 24V51L30 54Z',ivory))))
print('Arrow',46,44,stroke('M3 22H42 M24 5L42 22L24 39',white,3),3)
print('Locate',48,48,pathD('M24 3L40 40L24 33L8 40Z',white),3)
print('Chart',54,48,stroke('M3 10L19 4L35 10L51 4V38L35 44L19 38L3 44ZM19 4V38M35 10V44',white,3))
print('News',54,48,stroke('M3 5H51V37H3ZM11 37V46M43 37V46M9 13H45M11 21H26M11 28H26M31 21H44V28H31Z',white,3))
print('Speaker',64,52,pathD('M5 19H16L41 5V43L16 30H5ZM14 31L21 32L25 47H17Z',white)
  +stroke('M46 14Q55 24 46 34M52 8Q67 24 52 40',white,3))
print('Skip',48,48,pathD('M8 8L32 24L8 40Z',white)+rect(35,8,4,32,white))
for (const [name,word] of Object.entries({School:'北京工业大学',Record:'校园手记',Plan:'校园图',Gazette:'校园板报',Guide:'游园须知',Last:'放学铃',Autumn:'秋',Year:'一九六〇'}))
 print(name,word.length*85,96,repeat(word.length,i=>brushText(85*i-2,78,90,white,word[i])),2)
function cloud(x,y,k){
  const a='M0 0H175M42 -7H154M122 8H218M22 8H102M0 15H58M87 -14H190'
  return at(x,y,k,stroke(a,paper,2.5))
}
// A misregistered sun and a loose downward brush tail behind the lettering.
const sun=at(365,103,1,circle(0,0,96,'#cf3b26')+circle(0,-2,91,'#e05330')+
 fade(.35,circle(0,0,94,'url(#dots)'))+circle(0,0,100,'none',gold,1)+
 repeat(68,i=>rot(i*360/68,0,0,stroke(`M0 -105V-${i%3===0?143:111+12*rnd()}`,gold,i%3===0?1.5:.92))))
function logotype(c){
 return rot(-6,260,137,brushText(-9,185,211,c,'平')+brushText(159,200,218,c,'乐')+brushText(344,197,209,c,'园')+
 pathD('M32 215Q242 196 443 218L430 220L470 225Q204 211 80 227L96 224L27 232L39 228L14 229Z',c)+
 stroke('M21 236Q162 210 390 222M67 215Q180 200 310 209',c,1.4))
}
print('Masthead',600,274,at(3,30,.94,sun)+fade(.61,cloud(298,160,1.15)+cloud(61,64,.76))+
 at(3,7,1,logotype('#163934'))+at(3,3,1,logotype('#a63620'))+logotype('#fff0c7')+
 rot(-7,554,193,rect(527,162,53,58,'#bc3824')+rect(530,165,47,52,'none',`stroke="${paper}" stroke-width="1.4"`)+brushText(529,211,48,paper,'秋')),2)


// Fold-out campus plan. The same world-to-page transform positions all
// interactive markers in Atlas.cs. Both sheets share a single drawing.
function plan(east){
 seed=721
 const X=x=>324+x*2.65, Y=z=>303-z*2.65, sea='#73ada3', blue='#396e68', field='#d1ce9c'
 let svg=rect(0,0,720,476,'#f4e2b7')
 function rule(d,c,w){svg+=stroke(d,c,w)}
 function parcel(x,z,w,h,col){svg+=rect(X(x-w/2),Y(z+h/2),w*2.65,h*2.65,col)}
 function plot(x,z,w,h,dir=1){
    parcel(x,z,w,h,field)
    for(let j=1;j<h;j+=1.6){
      const x1=X(x-w/2),z1=Y(z-h/2+j)
      rule(`M${x1} ${z1}h${w*2.65}`,dir? '#b8b98a':'#c1b57e',.85)
    }
    parcel(x,z,w,h,'url(#dots)')
 }
 for(let i=0;i<8;i++){
   plot(-108+i*38,109,35,14,i%2)
   plot(-108+i*38,-61,35,12,i%2)
 }
 for(let i=0;i<3;i++)plot(-114,67-i*43,17,38)
 if(!east)for(let j=0;j<3;j++)for(let i=0;i<2;i++)plot(79+47*i,66-j*22,43,18,(i+j)%2)
 repeat(4,i=>plot(66+23*i,-31,20,38,i%2))
 for(const [x,z,w,h] of [[-47,44,92,13],[-48,-15,62,24],[-48,6,83,11],[27,6,42,17],[76,-10,84,5],[-54,78,90,14],[31,74,28,15]])parcel(x,z,w,h,'#ded5a8')
 if(east)parcel(95,45,90,16,'#ddd4a5')
 for(const [x,z,w,h] of [[3.3,27,7.6,187],[-3,5,250,7.4],[-47,44,100,5.6],[-48,35,5,102],[-48,-15,5.6,44],[27,13,6,15],[27,74,5,20],[-99,37,4,94],[-44,77,91,3.6],[-48,-57,5,18],[-10,-64,105,5],[50,38,4.8,67],[25,65,54,4.5],[1,62,25,4],[1,27,25,4],[1,-40,25,4]]){
    parcel(x,z,w+.9,h+.9,'#c3a779');parcel(x,z,w,h,'#fff0c9')
 }
 // Footpaths and a narrow irrigation canal, dotted along the banks.
 const yy=Y(92.5)
 svg+=rect(0,yy-16,720,32,teal)+rect(0,yy-14.6,720,29.2,sea)
 for(let i=0;i<103;i++){
    let x=rnd()*720,y=yy-13+rnd()*25
    rule(`M${x} ${y}q4 -2 8 0t8 0h${rnd()*15}`,i%3?paper:blue,.69)
 }
 const bx=X(3.3)
 svg+=rect(bx-12,yy-19,24,38,ink)+rect(bx-10,yy-19,20,38,paper)
 for(let i=-17;i<18;i+=4)rule(`M${bx-10} ${yy+i}h20`,teal,1)
 for(let i=0;i<220;i++){
   let x=rnd()*720,y=yy+(i%2?-1:1)*(17+5*rnd())
   if(Math.abs(x-bx)>19)rule(`M${x-2} ${y-4}l2 4l2 -5`,sage,.68)
 }
 function shrub(x,y,k){
   const cap=circle(0,0,4.3,fog,blue,.75)+circle(-1,-.6,3.5,'url(#tone)')+
     pathD('M-3 0Q-1 -4 2 -2L-1 -2Z',paper)+stroke('M0 0L1 6M0 2L-2 1',blue,.8)
   svg+=at(x,y,k,cap)
 }
 for(const [x,z,n,dx,dz] of [[-102,80,12,0,-9],[9,-6,6,0,-8],[12,77,6,6,0],[-81,15,9,9,0],[-53.3,50,6,-6,0],[-90,79,6,7,0],[56,13,13,7,0],[-75,-13,4,0,-4.8],[-20,-13,4,0,-4.8],[45,-6,11,0,-4],[-90,-53,12,11,0],[39,13,4,-6,0],[142,73,13,0,-5]]){
   for(let j=0;j<n;j++)shrub(X(x+j*dx)+rnd()*4,Y(z+j*dz)+rnd()*4,.86+rnd()*.59)
 }
 for(let i=0;i<90;i++){
   let x=X(53+rnd()*84),y=Y(-5-rnd()*9)
   rule(`M${x} ${y}l1 -3m.6 3l2 -2`,sage,.6)
 }
 function house(x,z,w,d,levels,color,rounded=false) {
   let a=X(x-w/2),b=Y(z+d/2),W=2.65*w,D=2.65*d,H=levels*3.72+1
   svg+=at(a,b,1,pathD(`M0 0L${W} 0l10 9v${D}h-${W}Z`,'url(#lines)')+
       rect(0,D-H,W,H,color)+rect(0,D-H,W,H,'url(#tone)')+
       repeat(levels,j=>repeat(Math.floor((W-3)/7),i=>rect(3+7*i,D-3.74*(j+1),4.4,2.12,ivory)))+
       rect(0,-H,W,D,'#d9bc88',`stroke="${dark}" stroke-width="1.55"`)+
       rect(3,3-H,W-6,D-6,'#e9cea0',`stroke="${color}" stroke-width=".83"`)+
       fade(.4,rect(3,3-H,W-6,D-6,'url(#dots)'))+rect(W/2-9,-H-2,18,5,color)+
       stroke(`M0 ${D-H}v${H}h${W}v-${H}`,dark,1.46)+
       rect(W/2-7,D-H,14,H,color)+rect(W/2-4,D-7,8,7,ink)+
       (rounded?pathD(`M0 ${4-H}q-21 ${D/2} 0 ${D-8}Z`,color,dark)+stroke(`M-1 ${8-H}q-15 ${D/2-8} 0 ${D-16}`,paper,2):''))
 }
 house(-48,62,80,16,5,teal,true);house(-48,27,80,16,5,teal,true)
 house(-17,76,20,4,1,blue);house(-107,47,6,8,1,blue)
 house(27,40,35,42,2,'#a24b31')
 house(-88,-19,14,25,4,teal);house(-8,-19,14,25,4,teal)
 house(-48,-40,94.5,18,5,teal)
 if(east){house(94,62,80,16,5,teal,true);house(94,27,80,16,5,teal,true)}
 for(const [x,z] of [[9.6,105.8],[46.8,63]]){
   svg+=circle(X(x),Y(z),7.5,paper,red,1.7)+circle(X(x),Y(z),4,blue)
 }
 svg+=at(X(-39),Y(-19),1,stroke('M0 0v-23',dark,1.4)+pathD('M1 -23h16v10H1Z',red)+star(5,-20,1.9,ivory))
 const grid=repeat(31,i=>stroke(`M${24*i} 0V476M0 ${i*24}H720`,teal,.63))
 const folds=repeat(2,j=>at((j+1)*240,0,1,rect(-5,0,5,476,'#957557')+rect(0,0,5,476,white)))
 svg+=fade(.19,grid)+fade(.19,folds)
 svg+=repeat(72,i=>stroke(`M${i*10} 0v${i%5?4:9}M${i*10} 476v-${i%5?4:9}`,dark,.9))
 return svg
}
print('West',720,476,plan(false))
print('East',720,476,plan(true))


// Ten block prints for the left-hand pages. The backgrounds share a skyline,
// the foreground objects are keyed to the station in Archive.json.
const rust='#a53e29', straw='#e5b65d', blue='#548477', pale='#f9e7b7'
function sky(index){
 const x=[301,320,119,134,289,134,207,284,317,162][index]
 return rect(0,0,420,272,blue)+fade(.63,rect(0,0,420,130,'url(#dots)'))+
   repeat(30,i=>rot(12*i,x,76,fade(.2,pathD(`M${x} 76l-25 -383h49Z`,ivory))))+
   circle(x,76,50,vermilion)+circle(x,76,54,'none',pale,1)+
   fade(.86,cloud(62,67,.58)+cloud(230,88,.77)+cloud(-62,40,.8)+cloud(364,42,.64))+
   pathD('M0 146L56 116L134 135L230 98L253 116L344 94L420 134V272H0Z',fog)+
   repeat(9,i=>{
     const a=rnd()*480,h=rnd()*44
     return at(a,161,.86,rect(0,-20,58,24,sage)+rect(12,-38-h,5,38+h,sage)+rect(37,-31,4,33,sage))
   })+rect(0,160,420,130,pale)+
   repeat(6,i=>at((i%3)*25+(x<220?287:37),27+(i%3)*6+Math.floor(i/3)*12,.45+rnd()*.53,
       pathD('M0 2Q5 0 8 3Q15 -2 19 0Q13 0 8 6Q5 3 0 2',dark)))
}
function block(x,y,k,levels=5,columns=15,flag=true){
 const w=columns*12+5,h=16*levels+4
 const shape=rect(0,0,w,h,straw)+rect(0,0,w,h,'url(#dots)')+
   repeat(levels,j=>at(0,3+j*16,1,rect(0,-2,w,1,red)+repeat(columns,i=>at(5+i*12,0,1,
     rect(0,0,7,11,teal)+rect(1,2,5,8,dark)+stroke('M3.5 0V11 M0 3H7',pale,.8)+rect(-1,11,9,1.6,ivory)))))+
   rect(-4,-4,w+9,4,dark)+rect(-3,-1,w+6,1,ivory)+rect(w/2-12,-9,24,6,dark)+
   rect(0,h-3,w,4,dark)+pathD(`M${w} 0l17 13v${h-13}h-17Z`,teal)+
   repeat(levels-1,i=>rect(w+6,i*16+18,6,9,blue))+
   at(w/2,h,1,rect(-16,-22,32,22,paper)+rect(-11,-17,22,17,dark)+
    rect(-20,-24,40,8,red)+repeat(6,i=>rect(-16+i*5.6,-22,3.2,3.8,paper))+
    (flag?stroke('M0 -24V-110',dark,1.4)+pathD('M1 -110Q14 -111 27 -107V-90Q13 -94 1 -93Z',red)+star(7,-105,3.4,pale):''))
 return at(x,y,k,shape)
}
function tree(x,y,k,c=teal){
 const leaves=repeat(53,i=>{let yy=rnd()*104;return circle((rnd()-.5)*Math.sqrt(yy)*5,-34-yy,4+5*rnd(),i%5?c:blue)})
 return at(x,y,k,leaves+pathD('M-3 0L0 -107L4 0Z',dark)+
   repeat(7,j=>stroke(`M1 ${-34-j*8}l${j%2?16:-15} -27`,dark,1.3)))
}
function pole(x,y,k){
 return at(x,y,k,pathD('M-5 0L-3 -184H3L6 0Z',dark)+rect(-32,-170,64,5,dark)+
  repeat(4,i=>rect(-28+i*17,-178,4,9,dark)+rect(-30+i*17,-177,8,3,dark))+
  stroke('M-19 -166L0 -141L20 -166',dark,2))
}
function landscape(index){
 let a=sky(index)
 a+=block(124,109,.76,5,19,false)+block(-5,128,.57,3,17,false)+
    pathD('M140 175L26 272H356L199 175Z',gold)+
    pathD('M154 175L71 272H318L191 175Z',pale)+
    pathD('M0 171L136 178L0 259ZM218 180L420 169V272H347Z',sage)
 if(index===5)a+=block(33,64,1.64,5,16,true)
 if(index===8)a+=block(-8,82,1.24,5,17,false)+block(257,118,.91,5,16,false)
 a+=tree(37,209,1.05)+tree(83,201,.58)+tree(275,186,.48)+tree(369,207,1.09)
 if(index===0){
    a+=rect(0,201,420,71,blue)+repeat(45,i=>rect(rnd()*422,203+rnd()*64,9+rnd()*27,1.4,ivory))+
      pathD('M127 197L44 272H374L221 197Z',gold)+repeat(6,i=>stroke(`M${128-i*i*2.9} ${198+i*i*2.6}h${91+i*i*8.1}`,rust,1.4))+
      pathD('M126 173L0 211V222L126 177ZM224 171L420 206V220L224 176Z',red)+
      repeat(4,i=>rect(122-i*i*12,164+i*i*3,6+i*2,39+5*i*i,rust)+rect(224+i*i*17,164+i*i*3,6+i*2,40+6*i*i,rust))
 }
 if(index===4)a+=bowl()
 if(index===3){
   a+=pathD('M151 209V255Q228 286 322 255V209Z',rust)+pathD('M151 209V255Q228 286 322 255V209Z','url(#lines)')+
     `<ellipse cx="236" cy="209" rx="86" ry="21" stroke="${straw}" stroke-width="7" fill="${dark}"/>`+
     rect(165,57,11,157,dark)+rect(297,57,11,157,dark)+rect(151,64,169,11,dark)+
     rect(156,113,174,9,rust)+rect(314,113,6,34,dark)+rect(314,141,19,7,dark)+
     repeat(12,i=>rect(212+i*3,111,2,13,pale))+stroke('M235 124V176L218 192M235 176L254 192',dark,3)+
     pathD('M214 189H257L251 220H220Z',gold,ink,2)+stroke('M215 196H256M219 211H253',rust,3)
 }
 if(index!==4){
   a+=pole(328,204,.96)+pole(266,180,.51)+pole(232,176,.34)
   for(let j=-1;j<=1;j++)a+=stroke(`M${396+j*20} -10Q366 29 ${328+j*24} 40Q${288+j*18} 83 ${266+j*10} 93L${232+j*7} 119`,dark,1.6)
 }
 a+=repeat(112,i=>{let x=i%2?rnd()*72:420-rnd()*97;return stroke(`M${x} 274l${rnd()*21-12} -${9+rnd()*53}`,i%3?teal:rust,2.32)})
 return a
}
function bowl(){
 return at(93,76,1,rect(-94,110,421,91,teal)+rect(-94,120,421,76,'url(#lines)')+
   rot(12,180,100,stroke('M149 115L244 -31M159 112L257 -25',rust,5))+
   pathD('M-1 80H219Q208 178 147 179H66Q3 156 -1 80Z',paper,dark,4)+
   pathD('M-1 80H63Q55 136 112 178H66Q3 156 -1 80Z','#ddc28c')+
   `<ellipse cx="109" cy="80" rx="110" ry="24" fill="${ivory}" stroke="${dark}" stroke-width="6"/>`+
   `<ellipse cx="109" cy="87" rx="99" ry="13" fill="${gold}"/>`+
   star(123,133,19,red)+stroke('M7 109Q114 144 210 108',red,4)+
   fade(.88,stroke('M58 74C38 55 77 42 52 20M100 83C68 58 130 38 89 3M136 75C107 53 159 35 136 10',ivory,5)))
}
function pane(index){
 return sky(index)+fade(.42,rect(0,0,420,272,'url(#tone)'))+
   at(2,0,1,repeat(6,i=>rect(i*83,0,8,252,dark)+rect(i*83+8,0,2,252,straw)))+
   rect(0,52,420,6,dark)+rect(0,123,420,5,dark)+rect(0,177,420,96,teal)+rect(0,175,420,6,dark)+
   rect(0,220,420,55,straw)+rect(0,222,420,53,'url(#lines)')
}
function lamp(x,y){
 return at(x,y,1,rect(-2,-141,4,132,dark)+circle(0,3,14,ivory)+pathD('M-49 0Q-33 -6 -16 -19H16Q34 -6 50 0Z',teal,dark,2)+rect(-7,-29,14,12,dark))
}
function room(index){
 let a=pane(index)
 if(index===1){
   a+=lamp(264,56)
   for(const x of [-112,333])a+=at(x,0,1,repeat(2,i=>at(0,i*114,1,
     rect(-8,64,206,22,dark)+rect(1,45,190,19,paper)+rect(34,18,144,27,rust)+
     repeat(10,j=>rect(34+j*14,18,2,27,gold))+rect(34,30,144,2,gold)))+
     rect(0,0,8,236,rust)+rect(184,0,9,236,rust)+repeat(7,i=>rect(0,76+i*20,46,5,ink))+rect(41,64,6,170,dark))
   a+=rect(53,224,245,12,dark)+rect(90,232,10,42,dark)+rect(263,232,10,42,dark)+
     at(134,125,.84,pathD('M0 109V33Q0 14 14 12V0H35V12Q48 14 48 33V109Z',red,dark,2)+
       stroke('M46 41Q90 42 46 90',dark,6)+star(24,63,12,gold)+rect(14,-4,21,10,teal))+
     pathD('M188 216L236 196L305 215L243 222Z',pale,red,2)+at(206,154,.44,folded)
 }
 if(index===2){
  a+=lamp(322,33)+rect(0,0,272,272,dark)
  for(let j=0;j<4;j++){
    a+=rect(0,j*69,261,7,straw)
    for(let i=0;i<19;i++){
     let h=32+rnd()*24
     a+=at(i*13.6,68+j*69-h,1,rect(0,0,12,h,[blue,rust,fog,teal,gold][Math.floor(rnd()*5)])+rect(2,h-17,8,9,pale)+rect(1,6,10,2,pale))
    }
  }
  a+=rect(110,214,320,80,straw)+repeat(4,i=>at(171+i%2*12,192-i*22,1,
    rect(0,0,184,22,[dark,red,blue,teal][i])+rect(56,4,128,15,ivory)+rect(17,0,4,22,straw)))+at(228,44,.82,folded)
 }
 if(index===6)a+=lamp(151,44)+rot(-8,220,199,rect(54,104,342,170,rust)+rect(67,112,316,149,pale)+
   circle(167,182,50,'none',teal,2)+circle(167,182,34,'none',teal,1)+circle(167,182,15,'none',teal,3)+
   stroke('M80 182H239M167 117V244 M268 132h70v77h-70Z M260 153h91 M262 196h90',teal,1.4)+
   rect(47,123,23,138,dark)+rect(62,202,312,19,straw)+repeat(36,j=>rect(66+j*8.5,202,1.2,j%5?6:12,rust))+
   pathD('M229 125L303 234H229ZM239 166V224H278Z',teal))+at(297,56,.6,folded)
 if(index===7){
  a+=rect(0,0,296,224,fog)+rect(0,36,262,116,straw)+rect(0,43,256,104,dark)+
    stroke('M8 98H236 M80 56V135 M10 116Q31 147 49 105T90 86T129 95T170 110T213 91',pale,2)+
    brushText(119,73,21,paper,'高等数学')+lamp(371,54)+
    circle(287,41,30,paper,dark,4)+repeat(12,i=>rot(i*30,287,41,rect(286,16,2,5,dark)))+stroke('M301 33L287 41L298 49',red,3)
  for(let j=0;j<3;j++)for(let i=0;i<4;i++)a+=at(-56+i*138-j*31,161+40*j,1,
    rect(8,8,12,50,dark)+rect(105,8,12,50,dark)+rect(0,0,126,14,rust)+rect(0,0,126,4,straw)+rect(25,20,83,21,teal))
 }
 if(index===9)a+=lamp(282,53)+rect(0,0,155,187,pale)+rect(42,63,61,20,teal)+rect(62,42,21,62,teal)+
    rect(21,179,379,55,ivory)+rect(21,213,379,23,fog)+rect(172,170,208,65,blue)+
    stroke('M17 256V142H120V248M42 142V197M69 142V197M97 142V197M18 232H406V153',dark,7)+at(215,108,.7,folded)
 return a
}
for(let i=0;i<10;i++){
 seed=1960+i
 const scene=[0,3,4,5,8].includes(i)?landscape(i):room(i)
 print('Plate'+i,420,272,scene+rect(3,3,414,266,'none',`stroke="${paper}" stroke-width="2"`)+
   rect(0,0,420,272,'none',`stroke="${teal}" stroke-width="3"`),1.5)
}
