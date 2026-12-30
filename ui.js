'use strict'
const local=!!window.rosterLocal
const sessionKey=local?'roster.v1.session':'session'
const $=id=>document.getElementById(id)
const esc=v=>String(v??'').replaceAll('&','&amp;').replaceAll('<','&lt;').replaceAll('>','&gt;').replaceAll('"','&quot;').replaceAll("'","&#39;")
const cash=v=>'₹'+Number(v).toLocaleString('en-IN',{maximumFractionDigits:2})
const date=v=>new Date(v.slice(0,10)+'T00:00:00').toLocaleDateString('en-GB',{day:'numeric',month:'short',year:'numeric'})
const colors=['#435bd7','#087963','#b75819','#8350bc','#157da0']
const fields={firstName:'First name',lastName:'Last name',email:'Email',phone:'Phone',department:'Department',designation:'Designation',salary:'Salary (₹)',joinDate:'Join date',status:'Status'}
let user=JSON.parse(sessionStorage.getItem(sessionKey)||'null'),page=1,serial=0,timer,delay,stats
const admin=()=>user?.role==='Admin'
const directory=()=>location.hash==='#employees'
function toast(message){clearTimeout(timer);$('toast').textContent=message;$('toast').hidden=false;timer=setTimeout(()=>$('toast').hidden=true,3400)}
async function api(path,method='GET',body){
 if(local)return window.rosterLocal(path,method,body,user)
 const headers={'Content-Type':'application/json'}
 if(user)headers.Authorization='Bearer '+user.token
 const r=await fetch('/api/'+path,{method,headers,body:body&&JSON.stringify(body)})
 const data=await r.json().catch(()=>({}))
 if(!r.ok){
  if(r.status===401&&user&&path.startsWith('employees')){logout();throw Error('Session expired. Sign in again.')}
  throw Error(data.message||Object.values(data.errors||{}).flat()[0]||({429:'Too many requests. Please try again in a minute.',403:'Viewer mode is read-only.',404:'Record no longer available.'})[r.status]||'Unable to complete request. Please retry.')
 }
 return data
}
function problem(e){$('problem').hidden=false;$('problem').textContent=e.message+' ';let b=document.createElement('button');b.textContent='Retry';b.onclick=()=>user?refresh():demo(false);$('problem').append(b)}
function modal(title,body){
 $('dialogTitle').textContent=title;$('body').innerHTML=body;$('error').textContent=''
 if(!$('modal').open)$('modal').showModal()
}
$('close').onclick=()=>$('modal').close()
function submit(fn){
 $('body').querySelector('form').onsubmit=async e=>{
  e.preventDefault()
  const form=e.currentTarget,btn=form.querySelector('[type=submit]')
  if(btn.disabled)return
  btn.disabled=true;$('error').textContent=''
  try{await fn(Object.fromEntries(new FormData(form)))}catch(e){$('error').textContent=e.message}finally{btn.disabled=false}
 }
}
async function start(data,guest){
 user={token:data.token,role:data.role,username:data.username,guest}
 sessionStorage.setItem(sessionKey,JSON.stringify(user))
 $('modal').close();reset();location.hash='dashboard';await refresh()
}
async function demo(viewer){
 $('switch').disabled=true
 try{await start(await api('auth/demo?viewer='+viewer,'POST'),true)}catch(e){problem(e)}finally{$('switch').disabled=false}
}
function logout(){
 serial++;user=null;sessionStorage.removeItem(sessionKey);$('profile').hidden=true;$('modal').close()
 for(const id of ['rows','recent','metrics','bars','body','total'])$(id).replaceChildren()
 $('department').length=1;stats=null;reset();$('mode').textContent='Signed out';$('account').textContent='Sign in';$('switch').hidden=$('new').hidden=$('dashboard').hidden=$('employees').hidden=true
 $('title').textContent='Welcome to Roster';$('subtitle').textContent='Sign in or open a sample workspace.'
 auth(false)
}
function auth(register){
 modal(register?'Create a workspace':'Sign in',`<p>${local?'Local demo only. Anyone with browser access can inspect these records. Use a unique test password and fictional data. ':''}${register?'Create a sample directory. Use fictional data only. Choose a username of 3–40 letters, digits, dots, underscores or hyphens.':'Access your saved directory. Guest changes stay in the current demo only.'}</p>
 <form><label>Username<input required autocomplete="username" name="username" maxlength="40"></label>
 <label>Password<input required name="password" type="password" autocomplete="${register?'new':'current'}-password"></label>
 ${register?'<small>10–72 bytes with a letter, number and symbol.</small><label>Confirm password<input type="password" name="confirm" autocomplete="new-password" required></label>':''}
 <div class="controls"><button type="button" id="toggle">${register?'Sign in':'Create account'}</button><button class="primary" type="submit">${register?'Create workspace':'Sign in'}</button></div></form>
 ${user?'':'<button class="text" id="guest">Try demo</button>'}`)
 $('toggle').onclick=()=>auth(!register)
 if(!user)$('guest').onclick=()=>demo(false)
 submit(async({username,password,confirm})=>{
  if(register){if(confirm!==password)throw Error('Passwords do not match.');await api('auth/register','POST',{username,password})}
  await start(await api('auth/login','POST',{username,password}),false)
 })
}
$('account').onclick=()=>!user||user.guest?auth(false):logout()
$('switch').onclick=()=>{
 const viewer=admin()
 modal('Start a new demo?',`<p>Switching to ${viewer?'Viewer':'Admin'} opens a fresh directory. Your current demo changes will be left behind.</p><div class="controls"><button id="cancel">Cancel</button><button class="primary" id="go">Start demo</button></div>`)
 $('cancel').onclick=()=>$('modal').close();$('go').onclick=()=>{$('modal').close();demo(viewer)}
}
function person(e){
 let color=colors[e.id%5]
 return `<span class="person"><span class="avatar" style="background:${color}15;color:${color}">${esc(e.firstName[0]+e.lastName[0])}</span><span>${esc(e.fullName)}<small>${esc(e.designation)}</small></span></span>`
}
const pill=e=>`<span class="pill ${e.status==='Active'?'':'off'}">${esc(e.status)}</span>`
function overview(){
 const icons=['M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2 M13 7a4 4 0 1 1-8 0 4 4 0 1 1 8 0 M17 4q6 3 0 6M18 15q4 0 4 6','M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0 M7 12l3 3 7-7','M22 12a10 10 0 1 1-20 0 10 10 0 1 1 20 0 M9 9v6m6-6v6','M3 21h18 M5 21V3h14v18 M9 7h1m4 0h1M9 11h1m4 0h1M10 21v-6h4v6']
 $('metrics').innerHTML=['Total employees','Active','Inactive','Departments'].map((name,i)=>`<button data-filter="${i}" class="metric" style="--ink:${colors[i]};--tint:${colors[i]}13"><svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round" stroke-width="1.8"><path d="${icons[i]}"/></svg>${name}<strong>${[stats.total,stats.active,stats.inactive,stats.departments][i]}</strong></button>`).join('')
 const deps=Object.entries(stats.departmentBreakdown).sort((a,b)=>b[1]-a[1])
 $('bars').innerHTML=deps.map(([name,count],i)=>`<button class="bar" data-dept="${esc(name)}"><span class="between"><span>${esc(name)}</span><b>${count}</b></span><span class="track"><i style="background:${colors[i%5]};width:${100*count/stats.total}%"></i></span></button>`).join('')||'<p>No departments yet.</p>'
 $('recent').innerHTML=stats.recentEmployees.map(e=>`<button class="entry" data-view="${e.id}">${person(e)}${pill(e)}</button>`).join('')||'<p>Add an employee to begin.</p>'
 let old=$('department').value
 $('department').length=1
 for(const [name] of deps)$('department').add(new Option(name,name))
 if(deps.some(([n])=>n===old))$('department').value=old
}
function reset(){page=1;for(let id of ['department','status','sort','size'])$(id).selectedIndex=0;$('search').value=''}
async function list(){
 let seq=++serial
 const [sortBy,sortDir]=$('sort').value.split(' '),pageSize=+$('size').value
 const q=new URLSearchParams({page,pageSize,sortBy,sortDir,search:$('search').value.trim(),department:$('department').value,status:$('status').value})
 try{
 const result=await api('employees?'+q)
 if(seq!==serial)return
 $('problem').hidden=true
 if(page>Math.max(1,result.totalPages)){page=Math.max(1,result.totalPages);return list()}
 $('rows').innerHTML=result.data.map(e=>`<tr><td><button class="person" data-view="${e.id}">${person(e)}</button></td><td>${esc(e.department)}</td><td>${date(e.joinDate)}</td><td>${cash(e.salary)}</td><td>${pill(e)}</td><td><button class="text" data-view="${e.id}">View</button> ${admin()?'<button class="text" data-edit="'+e.id+'">Edit</button>':''}</td></tr>`).join('')||'<tr><td colspan="6" class="empty">No matches. Reset your filters or add a new employee.</td></tr>'
 $('total').textContent='Page '+page+' of '+Math.max(1,result.totalPages)+' · '+result.totalCount+' results'
 $('prev').disabled=!result.hasPrevPage;$('next').disabled=!result.hasNextPage
 }catch(e){if(seq===serial)problem(e)}
}
async function refresh(){
 if(!user)return
 let seq=++serial
 $('problem').hidden=true
 $('mode').textContent=(local?'Browser demo · This device only · ':'')+(user.guest?'Demo · '+user.role+' · Temporary sample data':user.username+(local?' · Local account':' · Private sample workspace'))+' · Use fictional data only'
 $('account').textContent=user.guest?'Sign in / Register':'Sign out'
 $('profile').hidden=user.guest
 $('switch').hidden=!user.guest;$('switch').textContent=admin()?'Try Viewer':'Try Admin'
 $('new').hidden=!admin()
 $('title').textContent=directory()?'Employees':'Team overview'
 $('subtitle').textContent=directory()?'Search and explore your directory':'Your workforce at a glance'
 $('dashboard').hidden=directory();$('employees').hidden=!directory()
 document.querySelectorAll('nav a').forEach(a=>a.classList.toggle('selected',a.hash===(directory()?'#employees':'#dashboard')))
 try{let data=await api('employees/dashboard');if(seq!==serial)return;stats=data;overview();if(directory())await list()}catch(e){if(seq===serial)problem(e)}
}
function details(e){
 modal('Employee details',`<p>${person(e)}</p><dl>${Object.entries(fields).map(([k,label])=>`<div><dt>${label}</dt><dd>${k==='salary'?cash(e.salary):k==='joinDate'?date(e.joinDate):esc(e[k])}</dd></div>`).join('')}</dl>${admin()?'<div class="controls"><button class="danger" id="delete">Delete</button><button class="primary" id="edit">Edit employee</button></div>':''}`)
 if(!admin())return
 $('edit').onclick=()=>editor(e)
 $('delete').onclick=()=>{
  modal('Delete employee?',`<p>Remove ${esc(e.fullName)} from this directory? This cannot be undone.</p><form class="controls"><button type="button" id="cancel">Cancel</button><button type="submit" class="danger primary">Delete employee</button></form>`)
  $('cancel').onclick=()=>details(e)
  submit(async()=>{await api('employees/'+e.id,'DELETE');$('modal').close();toast('Employee deleted');await refresh()})
 }
}
function editor(e={}){
 const attrs={email:'type="email"',phone:'type="tel" pattern="[0-9]{10}" maxlength="10" placeholder="10 digits"',salary:'type="number" min="0.01" max="999999999" step="0.01"',department:'list="departments"',joinDate:'type="date" min="1900-01-01" max="2100-12-31"'}
 modal(e.id?'Edit employee':'Add employee',`<form><div class="fields">${Object.entries(fields).map(([k,label])=>`<label class="${k==='status'?'wide':''}">${label}${k==='status'?'<select name="status"><option>Active</option><option '+(e.status==='Inactive'?'selected':'')+'>Inactive</option></select>':'<input required name="'+k+'" '+(attrs[k]||'')+(k==='phone'?'':' maxlength="120"')+' value="'+esc(k==='joinDate'?e[k]?.slice(0,10):e[k])+'">'}</label>`).join('')}</div>
 <datalist id="departments">${Object.keys(stats?.departmentBreakdown||{}).map(n=>'<option value="'+esc(n)+'"></option>').join('')}</datalist>
 <div class="controls"><button type="button" id="cancel">Cancel</button><button type="submit" class="primary">Save employee</button></div></form>`)
 $('cancel').onclick=()=>$('modal').close()
 submit(async data=>{
  for(let k in data)data[k]=data[k].trim()
  data.salary=Number(data.salary)
  await api('employees'+(e.id?'/'+e.id:''),e.id?'PUT':'POST',data)
  $('modal').close();toast(e.id?'Changes saved':'Employee added')
  if(!e.id)reset()
  await refresh()
 })
}
$('new').onclick=()=>editor()
document.addEventListener('click',async event=>{
 let b=event.target.closest('button')
 if(!b)return
 const {view,edit,filter,dept}=b.dataset
 if(view||edit){
  try{const row=await api('employees/'+(view||edit));if(edit&&admin())editor(row);else details(row)}catch(e){problem(e)}
 }
 if(filter!==undefined||dept){
  reset()
  if(dept)$('department').value=dept
  if(filter==='1'||filter==='2')$('status').value=filter==='1'?'Active':'Inactive'
  location.hash='employees'
 }
})
$('prev').onclick=()=>{page--;list()};$('next').onclick=()=>{page++;list()}
$('clear').onclick=()=>{reset();list()}
for(const id of ['sort','status','department','size'])$(id).onchange=()=>{page=1;list()}
$('search').oninput=()=>{page=1;clearTimeout(delay);delay=setTimeout(()=>{if(user&&directory())list()},240)}
window.onhashchange=refresh
if(user)refresh();else demo(false)

$('profile').onclick=()=>{
 modal('Account settings',`<form><label>Username<input name="username" autocomplete="username" value="${esc(user.username)}" required maxlength="40"></label>
 <label>Current password<input name="currentPassword" type="password" autocomplete="current-password" required></label>
 <label>New password<input name="password" type="password" autocomplete="new-password" required minlength="10"></label>
 <small>At least 10 characters with a letter, number and symbol.</small>
 <label>Confirm password<input name="confirm" type="password" autocomplete="new-password" required></label>
 <div class="controls"><button type="submit" class="primary">Update account</button></div></form>`)
 submit(async({username,password,currentPassword,confirm})=>{
  if(password!==confirm)throw Error('Passwords do not match.')
  await start(await api('auth/profile','PUT',{username,password,currentPassword}),false)
  toast('Account updated')
 })
}
