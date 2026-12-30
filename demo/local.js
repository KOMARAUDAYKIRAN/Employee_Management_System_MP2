// GitHub Pages adapter. No network calls or server-side authorization.
'use strict'
window.rosterLocal=(()=>{
 const prefix='roster.v1.', key=n=>prefix+'account.'+n
 const load=(k,s=localStorage)=>JSON.parse(s.getItem(k)||'null')
 const save=(k,v,s=localStorage)=>s.setItem(k,JSON.stringify(v))
 function sample(){
  const names=['Mira Rao','Daniel Reed','Aisha Khan','Sam Lee','Arjun Das','Priya Shah','Noah Kim','Leah Blake','Ishaan Roy','Maya Patel','Theo Wood','Nina Park']
  const jobs=['Software Engineer','Product Designer','HR Partner','Account Executive','Analyst']
  const depts=['Engineering','Design','People','Sales','Finance']
  return names.map((fullName,i)=>{
   const [firstName,lastName]=fullName.split(' ')
   return {id:i+1,firstName,lastName,fullName,email:firstName.toLowerCase()+'@example.com',phone:String(i).padStart(10,'0'),designation:jobs[i%5],department:depts[i%5],salary:540000+i*35000,status:i===2||i===8?'Inactive':'Active',joinDate:new Date(Date.UTC(2023,i*3,12)).toISOString().slice(0,10)}
  })
 }
 function validate(username,password){
  if(!/^[a-z0-9_.-]{3,40}$/.test(username))throw Error('Use 3–40 letters, digits, dots, underscores or hyphens.')
  if(password.length<10||new TextEncoder().encode(password).length>72||!/[a-z]/i.test(password)||!/[0-9]/.test(password)||!/[\W_]/.test(password))throw Error('Use 10–72 characters with a letter, number and symbol.')
 }
 async function hash(password,salt){
  const bytes=s=>new TextEncoder().encode(s)
  const material=await crypto.subtle.importKey('raw',bytes(password),'PBKDF2',false,['deriveBits'])
  const bits=await crypto.subtle.deriveBits({name:'PBKDF2',salt:bytes(salt),iterations:600000,hash:'SHA-256'},material,256)
  return btoa(String.fromCharCode(...new Uint8Array(bits)))
 }
 async function credentials(password){
  const salt=crypto.randomUUID()
  return {salt,digest:await hash(password,salt)}
 }
 return async function request(path,method,body,user){
  const [route,search]=path.split('?'),q=new URLSearchParams(search)
  if(route==='auth/demo'){
   save(prefix+'guest',{rows:sample()},sessionStorage)
   return {username:'Guest',role:q.get('viewer')==='true'?'Viewer':'Admin'}
  }
  if(route==='auth/register'||route==='auth/login'){
   const name=body.username.trim().toLowerCase(),k=key(name)
   if(route==='auth/register'){
    validate(name,body.password)
    const creds=await credentials(body.password)
    if(load(k))throw Error('Username already exists on this device.')
    save(k,{...creds,rows:sample()})
    return {}
   }
   const a=load(k)
   if(!a||a.digest!==await hash(body.password,a.salt))throw Error('Invalid local username or password.')
   return {username:name,role:'Admin'}
  }
  if(!user)throw Error('Please sign in.')
  const storage=user.guest?sessionStorage:localStorage,k=user.guest?prefix+'guest':key(user.username),account=load(k,storage)
  if(!account)throw Error('Local data missing. Sign out and sign in again.')
  if(route==='auth/profile'&&!user.guest){
   if(account.digest!==await hash(body.currentPassword,account.salt))throw Error('Incorrect current password.')
   const name=body.username.trim().toLowerCase()
   validate(name,body.password)
   if(key(name)!==k&&load(key(name)))throw Error('Username unavailable.')
   save(key(name),{...account,...await credentials(body.password)})
   if(key(name)!==k)storage.removeItem(k)
   return {username:name,role:'Admin'}
  }
  let rows=account.rows
  if(route==='employees/dashboard'){
   const active=rows.filter(e=>e.status==='Active').length
   const groups=Object.create(null)
   for(const e of rows)groups[e.department]=(groups[e.department]||0)+1
   return {total:rows.length,active,inactive:rows.length-active,departments:Object.keys(groups).length,departmentBreakdown:groups,recentEmployees:rows.slice(-5).reverse()}
  }
  if(route==='employees'&&method==='GET'){
   const term=(q.get('search')||'').toLowerCase(),dept=q.get('department'),status=q.get('status')
   const field=q.get('sortBy'),dir=q.get('sortDir')==='asc'?1:-1
   rows=rows.filter(e=>(!dept||e.department===dept)&&(!status||e.status===status)&&(e.fullName+' '+e.email).toLowerCase().includes(term))
   rows.sort((a,b)=>dir*(field==='salary'?a.salary-b.salary:field==='joinDate'?a.joinDate.localeCompare(b.joinDate):a.lastName.localeCompare(b.lastName)||a.firstName.localeCompare(b.firstName)))
   const size=+q.get('pageSize'),page=+q.get('page')
   return {data:rows.slice((page-1)*size,page*size),totalCount:rows.length,totalPages:Math.ceil(rows.length/size),hasPrevPage:page>1,hasNextPage:page*size<rows.length}
  }
  const id=Number(route.split('/')[1]),i=rows.findIndex(e=>e.id===id)
  if(method!=='POST'&&i<0)throw Error('Record no longer available.')
  if(method==='GET')return rows[i]
  if(user.role!=='Admin')throw Error('Viewer mode is read-only.')
  if(method==='DELETE')rows.splice(i,1)
  else{
   if(!Object.values(body).every(Boolean)||!/^\d{10}$/.test(body.phone)||body.salary<=0)throw Error('Complete all fields with valid values.')
   const email=body.email.toLowerCase()
   if(rows.some(e=>e.email===email&&e.id!==id))throw Error('Email already exists.')
   const item={...body,id:id||((rows.at(-1)?.id||0)+1),email,fullName:body.firstName+' '+body.lastName}
   if(method==='POST')rows.push(item);else rows[i]=item
  }
  save(k,account,storage)
  return {}
 }
})()
