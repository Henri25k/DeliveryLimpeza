const brl = v => new Intl.NumberFormat('pt-BR',{style:'currency',currency:'BRL'}).format(v);
const esc = v => String(v ?? '').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));
const labels={AwaitingConfirmation:'Aguardando',Confirmed:'Confirmado',Preparing:'Em preparo',OutForDelivery:'Em rota',Delivered:'Entregue',Cancelled:'Cancelado'};
const next={AwaitingConfirmation:'Confirmed',Confirmed:'Preparing',Preparing:'OutForDelivery',OutForDelivery:'Delivered'};
async function api(url, method, data) {
 const response=await fetch(url,{method:method||'GET',headers:{'Content-Type':'application/json'},body:data?JSON.stringify(data):undefined});
 const body=await response.json().catch(()=>({}));
 if(!response.ok)throw new Error(body.error||'Não foi possível concluir a ação.');
 return body;
}
async function load(){
 const d=await api('/api/dashboard');
 document.querySelector('#product-count').textContent=d.products.filter(x=>x.active).length;
 document.querySelector('#customer-count').textContent=d.customers.length;
 document.querySelector('#waiting-count').textContent=d.orders.filter(x=>!['Delivered','Cancelled'].includes(x.status)).length;
 document.querySelector('#route-count').textContent=d.routes.length;
 document.querySelector('#products').innerHTML=d.products.map(p=>'<tr><td>'+esc(p.name)+'</td><td>'+esc(p.category)+'</td><td>'+brl(p.price)+'</td><td>'+p.stock+' '+esc(p.unit)+'</td></tr>').join('');
 document.querySelector('#promotions').innerHTML=d.promotions.map(p=>'<div class="list-item"><strong>'+esc(p.name)+'</strong><span>'+p.discountPercent+'% · '+new Date(p.startsAt).toLocaleDateString('pt-BR')+' a '+new Date(p.endsAt).toLocaleDateString('pt-BR')+'</span></div>').join('')||'<p class="empty">Nenhuma promoção criada.</p>';
 document.querySelector('#routes').innerHTML=d.routes.map(r=>'<div class="list-item"><strong>'+esc(r.name)+'</strong><span>'+esc(r.sellerName)+' · '+new Date(r.visitDate).toLocaleDateString('pt-BR')+'</span><small>'+r.stops.length+' paradas: '+r.stops.map(s=>esc(s.customerName)).join(' → ')+'</small></div>').join('')||'<p class="empty">Nenhuma rota planejada.</p>';
 document.querySelector('#customers').innerHTML=d.customers.map(c=>'<div class="customer-card"><strong>'+esc(c.name)+'</strong><span>'+esc(c.phone)+'</span><small>'+esc(c.address)+' · '+esc(c.city)+'</small></div>').join('')||'<p class="empty">Nenhum cliente cadastrado.</p>';
 document.querySelector('#orders').innerHTML=d.orders.map(o=>'<article class="order"><div class="order-top"><div><strong>'+esc(o.customerName)+'</strong><small>'+new Date(o.createdAt).toLocaleString('pt-BR')+'</small></div><span class="badge">'+(labels[o.status]||o.status)+'</span></div><p>'+esc(o.items.map(i=>i.quantity+'× '+i.productName).join(', '))+'</p><div class="order-bottom"><strong>'+brl(o.total)+'</strong>'+(next[o.status]?'<button class="link-button" data-id="'+o.id+'" data-status="'+next[o.status]+'">Avançar →</button>':'')+'</div></article>').join('')||'<p class="empty">Os pedidos aparecerão aqui.</p>';
 document.querySelectorAll('[data-id]').forEach(b=>b.addEventListener('click',async()=>{try{await api('/api/orders/'+b.dataset.id+'/status','PATCH',{status:b.dataset.status});await load()}catch(e){notify(e.message)}}));
}
function notify(text){const n=document.querySelector('#notice');n.textContent=text;n.classList.add('visible');setTimeout(()=>n.classList.remove('visible'),3000)}
function toggle(id){document.querySelector(id).hidden=!document.querySelector(id).hidden}
document.querySelector('#show-product').onclick=()=>toggle('#product-form');
document.querySelector('#show-customer').onclick=()=>toggle('#customer-form');
document.querySelector('#show-promotion').onclick=()=>toggle('#promotion-form');
document.querySelector('#show-route').onclick=()=>toggle('#route-form');
async function bindForm(selector,url,convert){
 document.querySelector(selector).addEventListener('submit',async e=>{
  e.preventDefault();const v=Object.fromEntries(new FormData(e.currentTarget));
  try{await api(url,'POST',convert?convert(v):v);e.currentTarget.reset();e.currentTarget.hidden=true;await load();notify('Cadastro salvo.')}catch(err){notify(err.message)}
 });
}
bindForm('#product-form','/api/products',v=>({...v,price:Number(v.price),stock:Number(v.stock)}));
bindForm('#customer-form','/api/customers');
bindForm('#promotion-form','/api/promotions',v=>({...v,discountPercent:Number(v.discountPercent),startsAt:new Date(v.startsAt).toISOString(),endsAt:new Date(v.endsAt).toISOString()}));
bindForm('#route-form','/api/routes',v=>({...v,visitDate:new Date(v.visitDate).toISOString(),stops:v.stops.split(/\r?\n/).filter(Boolean).map((line,i)=>{const parts=line.split('|');return {customerName:parts[0].trim(),address:(parts[1]||'').trim(),sequence:i+1}})}));
load().catch(e=>notify(e.message));
