const {chromium}=require('playwright')
const assert=require('node:assert/strict')
;(async()=>{
 const browser=await chromium.launch({channel:'chrome',headless:true})
 try{
 for(const width of [1360,390]){
  const p=await browser.newPage({viewport:{width,height:850}})
  p.setDefaultTimeout(8000)
  const errors=[]
  p.on('pageerror',e=>errors.push(e.message))
  const click=s=>p.locator(s).click()
  const visible=s=>p.locator(s).first().waitFor({state:'visible'})
  const select=(id,v)=>p.selectOption('#'+id,v)
  const waitText=t=>p.getByText(t,{exact:true}).first().waitFor({state:'visible'})
  try{
   await p.goto(process.argv[2]||'http://localhost:8080/')
   await visible('#recent .entry')
   assert(await p.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth))
   await click('#metrics button:first-child')
   await waitText('Page 1 of 2 · 12 results')
   assert(await p.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth))
   await click('#next');await waitText('Page 2 of 2 · 12 results')
   await select('status','Inactive');await waitText('Page 1 of 1 · 2 results')
   await click('#clear');await waitText('Page 1 of 2 · 12 results')
   await click('#new')
   const item={firstName:'Kiara',lastName:'Stone',email:'kiara@example.org',phone:'0123456789',salary:'650000',department:'Admin',designation:'Manager',joinDate:'2024-05-05'}
   for(const [k,v] of Object.entries(item))await p.fill('[name='+k+']',v)
   await click('dialog [type=submit]'); await waitText('Employee added')
   await p.fill('#search','kiara');await waitText('Page 1 of 1 · 1 results');await visible('#rows .person:has-text("Kiara Stone")')
   await click('[data-edit]');await p.fill('[name=designation]','Director');await click('dialog [type=submit]')
   await visible('#rows small:has-text("Director")');await click('#rows .person[data-view]')
   await visible('dialog dd:has-text("0123456789")');await click('#delete');await click('dialog [type=submit]')
   await waitText('Employee deleted');await waitText('Page 1 of 1 · 0 results')
   await click('#switch');await click('#go');await waitText('Try Admin')
   assert(!await p.isVisible('#new'))
   await click('#account');await click('#toggle')
   const name='member'+width
   for(const k of ['username','password','confirm'])await p.fill('[name='+k+']',k==='username'?name:'Local-test-547!')
   await click('dialog [type=submit]');await waitText('Sign out')
   await click('#account');await p.fill('[name=username]',name);await p.fill('[name=password]','Local-test-547!')
   await click('dialog [type=submit]');await waitText('Sign out')
   await visible('#recent .entry')
   await click('#profile');await p.fill('[name=currentPassword]','Local-test-547!')
   for(const k of ['password','confirm'])await p.fill('[name='+k+']','Changed-test-547!')
   await click('dialog [type=submit]');await waitText('Account updated')
   await p.reload();await visible('#recent .entry')
   assert.deepEqual(errors,[])
   console.log('Passed browser checks at',width)
  }catch(e){console.log(errors,await p.locator('body').innerText());throw e}
  finally{await p.close()}
 }
 }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exit(1)})
