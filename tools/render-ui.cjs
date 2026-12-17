// Run with Node and @resvg/resvg-js to regenerate the embedded PNGs.
// Coordinates are in 1920x1080 UI units. The game does not require Node or a font install.
const {Resvg}=require('@resvg/resvg-js'), fs=require('fs'), path=require('path');
const dir=path.join(__dirname,'../src/Art');
fs.mkdirSync(dir,{recursive:true});
const ink='#19142f', gold='#ffdf70', mint='#60f6db', pink='#ff82ac', paper='#fff9eb';
const grad=(id,a,b)=>'<linearGradient id="'+id+'" x2="0.3" y2="1"><stop stop-color="'+a+'"/><stop offset="1" stop-color="'+b+'"/></linearGradient>';
const defs=grad('body','#ffb69e','#fa499d')+grad('rubber','#9cfcff','#34b4cb')+grad('panel','#4c3383','#281f53')+grad('metal','#faf2ff','#9885da')+grad('band','#a996ff','#5c53bd');
const p=(d,fill=ink,stroke='none',w=0)=>'<path d="'+d+'" fill="'+fill+'" stroke="'+stroke+'" stroke-width="'+w+'"/>';
const c=(x,y,r,fill,stroke='none',w=0)=>'<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+fill+'" stroke="'+stroke+'" stroke-width="'+w+'"/>';
const r=(x,y,width,height,rx,fill,stroke='none',sw=0)=>'<rect x="'+x+'" y="'+y+'" rx="'+rx+'" width="'+width+'" height="'+height+'" fill="'+fill+'" stroke="'+stroke+'" stroke-width="'+sw+'"/>';
const at=(transform,inner)=>'<g transform="'+transform+'">'+inner+'</g>';
const star=(x,y,s,col)=>at('translate('+x+' '+y+') scale('+s/20+')',p('M0 -20 Q3 -4 17 0 Q3 3 0 20 Q-3 3 -17 0 Q-3 -4 0 -20',col));
const times=(n,fn)=>Array.from({length:n},(_,i)=>fn(i)).join('');
function draw(name,w,h,body,scale=2) {
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+w*scale+'" height="'+h*scale+'" viewBox="0 0 '+w+' '+h+'" stroke-linecap="round" stroke-linejoin="round"><defs>'+defs+'</defs>'+body+'</svg>';
 fs.writeFileSync(path.join(dir,name+'.png'),new Resvg(svg).render().asPng());
}
// A bubblegum DJ. Headband, earpads and cheeks are separate shapes to retain a
// readable silhouette even at the size of a turn indicator.
const pad=r(-15,-28,30,56,13,'url(#band)',ink,6)+r(-7,-30,18,60,9,'url(#rubber)',ink,5)+p('M0 -21 V-6','none',paper,4);
const dj=at('rotate(-10 106 108)',
 p('M26 115 C7 8 183 -30 184 112','none',ink,22)+p('M26 115 C7 8 183 -30 184 112','none','url(#band)',11)+
 p('M41 54 Q71 9 127 26','none',paper,3)+
 at('translate(181 111) rotate(-11)',pad)+
 p('M22 137 C17 95 52 44 105 43 C155 42 189 91 189 136 C189 176 156 186 106 185 C56 186 26 173 22 137Z','url(#body)',ink,7)+
 p('M31 117 C50 175 165 180 183 115 Q201 182 110 181 Q20 185 31 117','#de3493')+
 p('M50 95 Q71 53 116 53 C127 53 129 62 118 63 Q77 62 50 95','#ffd3bb')+
 at('rotate(-32 73 76)','<ellipse cx="73" cy="76" rx="13" ry="7" fill="#fff4e2"/>')+c(94,64,4,paper)+
 at('translate(32 116) rotate(12)',pad)+c(80,131,9,'#ff538a')+c(164,131,9,'#ff538a')+
 p('M78 114 q9 -17 18 0 M147 114 q8 -17 16 0','none',ink,7)+
 p('M103 121 Q122 127 141 120 Q137 149 122 149 Q106 149 103 121',ink,ink,4)+
 p('M111 137 Q122 130 133 137 Q123 154 111 137','#ff997e')+
 star(155,79,10,paper));
draw('dj',216,212,dj);
const mic=at('rotate(33 50 50)',r(38,38,24,54,8,'url(#rubber)',ink,5)+r(42,79,16,5,2,ink)+r(47,58,6,12,3,ink)+c(50,28,24,'url(#metal)',ink,5)+p('M30 23 Q39 5 54 10','none',paper,4)+times(4,i=>times(3,j=>c(40+i*7,18+j*7,1.65,'#59498b')))+r(23,31,54,9,4,gold,ink,4));
draw('mic',100,100,mic+star(20,32,12,paper)+star(85,63,9,gold));
const wave=(n,colour,sy=1)=>times(n,i=>{let h=(9+Math.pow(Math.sin(0.48*i),2)*44+13*Math.sin(0.85*i+1))*sy;return r(i*10,40-h/2,5,h,2.5,colour)});
const dots=times(13,i=>times(9,j=>c(i*15+(j%2)*7,j*14,Math.max(0,3.2-i*0.14-j*0.2),'#ffffff')));
draw('rail',324,804,r(0,0,324,804,24,'url(#panel)')+
 '<g opacity=".135">'+at('translate(10 14)',dots)+at('translate(313 788) rotate(180)',dots)+'</g>'+
 '<g opacity=".15">'+at('translate(10 590)',wave(31,mint,1.6))+'</g>'+
 '<g opacity=".65">'+p('M0 676 L285 527 L184 615 L324 558 L324 617 L42 760 L134 666 L0 738Z','#7753bf')+'</g>'+
 p('M16 722 L118 656 L77 707 L306 606 L200 685 L286 661 L33 760 L93 709Z',mint)+
 '<ellipse cx="155" cy="748" rx="111" ry="14" fill="#1b1638"/>'+
 at('translate(30 488) scale(1.31)',dj)+at('translate(181 636) scale(1.32)',mic)+
 star(54,555,18,gold)+star(277,539,11,mint)+star(25,645,8,paper)+star(256,747,13,gold)+
 p('M253 591 v-35 l32 9 v31 M255 565 l27 8','none',gold,6)+c(245,590,9,gold)+c(277,597,9,gold));
// Hand-lettered block logotype. No font dependency.
const letters={F:'M0 0H23V7H9V14H21V21H9V34H0Z',R:'M0 0H16Q25 0 25 9V13Q25 18 20 19L26 34H16L11 21H9V34H0Z M9 7V15H13Q16 15 16 11Q16 7 13 7Z',E:'M0 0H23V7H9V13H21V20H9V27H23V34H0Z',S:'M24 11H15V8Q15 5 12 6Q8 7 11 11L21 17Q26 20 24 28Q23 35 12 35Q0 35 0 25V22H9V25Q9 29 13 28Q17 27 14 23L4 17Q-2 13 1 5Q4 -2 16 0Q25 1 24 11Z',T:'M0 0H25V7H17V34H8V7H0Z',Y:'M0 0H10L14 12L18 0H27L18 21V34H9V21Z',L:'M0 0H9V27H23V34H0Z',B:'M0 0H15Q25 0 25 9Q25 15 20 16Q26 17 26 25Q26 34 16 34H0Z M9 6V13H12Q16 13 16 9Q16 6 12 6Z M9 20V28H12Q17 28 17 24Q17 20 12 20Z',A:'M0 34L7 0H21L28 34H18L17 28H11L10 34Z M12 21H16L14 7Z',V:'M0 0H10L14 24L18 0H28L21 34H7Z'};
function word(str,color) {
 const path=times(str.length,i=>at('translate('+i*27+' 0)','<path d="'+letters[str[i]]+'" fill-rule="evenodd"/>'));
 return '<g fill="'+ink+'" stroke="'+ink+'" stroke-width="9">'+at('translate(0 3)',path)+path+'</g><g fill="'+color+'">'+path+'</g>';
}
draw('logo',300,150,at('translate(28 36) rotate(-7) skewX(-13) scale(1.04 1.14)',word('FREESTYLE',paper)+at('translate(29 42) scale(1.21 1.26)',word('BATTLE',gold)))+star(28,109,15,mint)+star(257,89,18,pink)+star(275,66,7,paper));
draw('vs',100,96,p('M53 3L20 54H42L29 93L84 36H58L78 3Z',gold,ink,4)+at('translate(18 31) rotate(-7) skewX(-13) scale(1.34 1.18)',word('VS',paper)));
draw('wave',205,80,wave(21,'white'));
const marks={
 mix:'M5 9H16 M25 9H35 M5 20H9 M19 20H35 M5 31H21 M31 31H35 M20 5a4 4 0 1 1-.01 0 M14 16a4 4 0 1 1-.01 0 M26 27a4 4 0 1 1-.01 0',
 voice:'M14 10a6 6 0 1 1 12 0v9a6 6 0 1 1-12 0z M8 18a12 12 0 0 0 24 0M20 30V36M14 36H26',
 link:'M17 14L24 7A7 7 0 0 1 34 17L27 24 M13 16L6 23A7 7 0 0 0 16 33L23 26M14 26L26 14',
 help:'M20 35Q13 30 4 32V7Q12 5 20 10Q28 5 36 7V32Q27 30 20 35V10',
 close:'M10 10L30 30M30 10L10 30', check:'M6 20L16 30L34 10',
 back:'M24 9L13 20L24 31', next:'M16 9L27 20L16 31',
 disc:'M20 4a16 16 0 1 0 .01 0M20 15a5 5 0 1 0 .01 0M10 19Q11 12 18 10M22 30Q29 28 30 21',
 bolt:'M23 3L6 23H18L16 37L34 16H21Z',
 crown:'M7 26L4 10L13 17L20 5L27 17L36 10L33 26ZM9 33H31',
 dice:'M9 5H31Q35 5 35 9V31Q35 35 31 35H9Q5 35 5 31V9Q5 5 9 5Z',
 sound:'M4 17V24M12 10V31M20 5V35M28 14V26M36 17V23'
};
for(const [key,d] of Object.entries(marks)) draw(key,40,40,p(d,'none','white',3.3)+(key==='dice'?[[12,12],[20,20],[28,28],[12,28],[28,12]].map(([x,y])=>c(x,y,2.6,'white')).join(''):''),3);
draw('orb',40,40,c(20,20,18,gold,ink,3)+c(15,14,5,paper)+p('M9 26Q22 34 33 20Q29 39 9 26','#ffa35b'),3);

