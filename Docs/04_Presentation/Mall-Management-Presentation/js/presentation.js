let cur=0;const S=[...document.querySelectorAll('.slide')],V=vid;
function go(n){cur=Math.max(0,Math.min(S.length-1,n));S.forEach((s,i)=>s.classList.toggle('on',i==cur));num.textContent=` ${cur+1} / ${S.length} `;bar.style.width=(cur+1)/S.length*100+'%';notes.textContent=S[cur].dataset.note;menu.hidden=true;V.pause();if(dlg.open)dlg.close();S.forEach(x=>x.api?.leave?.());S[cur].api?.enter?.();if(S[cur].contains(V))restart()}
function restart(){ty.hidden=true;V.currentTime=0;V.play().catch(()=>{})}
V.onplay=()=>fly.classList.add('go');V.onpause=V.onended=()=>fly.classList.remove('go');V.addEventListener('ended',()=>ty.hidden=false);
play.onclick=()=>V.play();again.onclick=restart;mute.onclick=()=>{V.muted=!V.muted;mute.textContent=V.muted?'Unmute':'Mute'};
function full_(){document.fullscreenElement?document.exitFullscreen():document.documentElement.requestFullscreen()}
S.forEach((s,i)=>{const b=document.createElement('button');b.textContent=s.dataset.t;b.onclick=()=>go(i);menu.append(b)});
const keys=document.createElement('div');keys.id='keys';keys.hidden=true;keys.textContent='Space: الجزئية التالية\n← →: السلايد\n↑ ↓: الدالة أو الجدول\nP: إيقاف/تشغيل الكود\nC: الملف كامل\nN: Notes\nM: الأقسام\nF: ملء الشاشة\nR: إعادة الفيديو\nU: الصوت\nH: المساعدة';document.body.append(keys);
addEventListener('keydown',e=>{if(e.ctrlKey||e.metaKey||e.altKey)return;const k=e.code,a=S[cur].api;
if(dlg.open){if(k=='KeyC')dlg.close();return}
const act={Space:()=>{if(S[cur].contains(V)){V.paused?V.play():V.pause()}else if(!a?.next?.())go(cur+1)},ArrowLeft:()=>go(cur+1),PageDown:()=>go(cur+1),ArrowRight:()=>go(cur-1),PageUp:()=>go(cur-1),ArrowDown:()=>a?.move?.(1),ArrowUp:()=>a?.move?.(-1),Home:()=>go(0),End:()=>go(S.length-1),KeyP:()=>a?.toggle?.(),KeyC:()=>a?.code?.(),KeyN:()=>notes.hidden=!notes.hidden,KeyM:()=>menu.hidden=!menu.hidden,KeyF:full_,KeyR:()=>S[cur].contains(V)&&restart(),KeyU:()=>mute.click(),KeyH:()=>keys.hidden=!keys.hidden}[k];
if(act){e.preventDefault();document.activeElement.blur();act()}});go(0);