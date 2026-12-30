"""Run against an isolated local Docker container only."""
import json,sys,urllib.request as http,urllib.error as errors
def call(path,body=None,token='',method=None,status=200):
    req=http.Request('http://localhost:8080/api/'+path,
        data=json.dumps(body).encode() if body is not None else None,
        headers={'Content-Type':'application/json','Authorization':'Bearer '+token},method=method)
    try: response=http.urlopen(req)
    except errors.HTTPError as ex: response=ex
    raw=response.read()
    assert response.status==status,(path,response.status,raw[:300])
    return json.loads(raw or '{}')
account={'username':'integration','password':'Local-test-908!'}
if len(sys.argv)>1:
    t=call('auth/login',account)['token']
    assert call('employees/dashboard',token=t)['total']==12
    print('Account and directory persisted')
    sys.exit()
call('employees',status=401)
call('auth/register',account)
call('auth/register',account,status=409)
call('auth/login',dict(account,password='notcorrect'),status=401)
t=call('auth/login',account)['token']
v=call('auth/demo?viewer=true',{},)['token']
d=call('auth/demo',{})['token']
row=dict(firstName='Test',lastName='Employee',phone='0123456789',email='test@example.org',
    department='Quality',designation='Tester',salary=840000,joinDate='2024-02-01',status='Active')
call('employees',row,v,status=403)
call('employees',dict(row,phone='bad'),t,status=400)
call('employees',row,t)
call('employees',dict(row,email='TEST@example.org'),t,status=409)
a=call('employees?search=Test&department=Quality&status=Active',token=t)
assert a['totalCount']==1 and a['data'][0]['phone']==row['phone']
url='employees/'+str(a['data'][0]['id'])
call(url,token=d,status=404)
call(url,token=d,method='DELETE',status=404)
call(url,row,v,'PUT',403)
call(url,token=v,method='DELETE',status=403)
call(url,dict(row,status='Inactive'),t,'PUT')
assert call(url,token=t)['status']=='Inactive'
stats=call('employees/dashboard',token=t)
assert stats['total']==13 and stats['inactive']==3 and stats['departmentBreakdown']['Quality']==1
for field in ['salary','joinDate','name']:
    page=call('employees?page=2&pageSize=5&sortDir=desc&sortBy='+field,token=t)
    assert len(page['data'])==5 and page['totalPages']==3
    key='lastName' if field=='name' else field
    values=[x[key] for x in page['data']]
    assert values==sorted(values,reverse=True)
call(url,token=t,method='DELETE')
call(url,token=t,status=404)
print('Auth, isolation, roles, validation, duplicate checks, CRUD, totals, filters, sorting and pagination passed')
