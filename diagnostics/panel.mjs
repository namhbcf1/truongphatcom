export const PANEL_HTML = `<!doctype html>
<html lang="vi">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>TRUONGPHATCOM | So loi va Chan doan</title>
<style>
:root{
  --bg:#F8F9FA;
  --surface:#FFFFFF;
  --well:#F2F4F7;
  --hair:#E2E4E8;
  --hair-hi:#C5CAD2;
  --fg:#18191B;
  --fg-dim:#525760;
  --fg-mute:#6D727B;
  --accent:#2B6CB0;
  --accent-hi:#22568E;
  --accent-tint:#EDF4FC;
  --accent-line:#BFD6F2;
  --ok-bg:#EDF7F0;
  --ok-fg:#1E6B3A;
  --ok-line:#C6E3D0;
  --warn-bg:#FBF5E9;
  --warn-fg:#7A5218;
  --warn-line:#E6D6B3;
  --err-bg:#FDF2F2;
  --err-fg:#A62626;
  --err-line:#F0CACA;
}
*{box-sizing:border-box}
html,body{margin:0;padding:0;background:var(--bg);color:var(--fg);font:13px/1.45 "Segoe UI","Inter",system-ui,-apple-system,sans-serif;-webkit-font-smoothing:antialiased}
code,pre,.mono{font-family:"Cascadia Mono","Consolas",ui-monospace,monospace;font-size:12px}
.num{font-variant-numeric:tabular-nums}
header{background:var(--surface);border-bottom:1px solid var(--hair)}
.wrap{max-width:1360px;margin:0 auto;padding:0 20px}
.topbar{min-height:50px;display:flex;align-items:center;gap:12px;flex-wrap:wrap;padding:8px 0}
.brand{font-size:14px;font-weight:700;letter-spacing:0.03em;color:var(--fg)}
.brand-sep{color:var(--hair-hi);font-weight:400}
.brand-sub{font-size:13px;color:var(--fg-dim);font-weight:500}
.space{flex:1}
.controls-top{display:flex;align-items:center;gap:8px;flex-wrap:wrap}
.tabbar{display:flex;align-items:center;gap:20px;border-top:1px solid var(--hair);overflow-x:auto;scrollbar-width:none}
.tabbar::-webkit-scrollbar{display:none}
.tab{appearance:none;background:transparent;border:0;border-bottom:2px solid transparent;padding:10px 2px;font:inherit;font-weight:500;color:var(--fg-dim);cursor:pointer;white-space:nowrap;border-radius:0}
.tab:hover{color:var(--fg)}
.tab.active{color:var(--fg);font-weight:600;border-bottom-color:var(--accent)}
button,input,select{font:inherit;color:var(--fg);background:var(--surface);border:1px solid var(--hair);border-radius:3px;padding:6px 10px;line-height:1.35;max-width:100%}
button,select{cursor:pointer}
button:hover,select:hover,input:hover{border-color:var(--hair-hi)}
button:focus-visible,input:focus-visible,select:focus-visible{outline:2px solid var(--accent);outline-offset:1px}
button:disabled{opacity:.55;cursor:not-allowed}
.btn-primary{background:var(--accent);border-color:var(--accent);color:#FFFFFF;font-weight:600}
.btn-primary:hover{background:var(--accent-hi);border-color:var(--accent-hi)}
.btn-subtle{background:var(--well);border-color:var(--hair);color:var(--fg)}
main{padding:16px 0 40px}
.meta-bar{display:flex;align-items:center;justify-content:space-between;gap:12px;flex-wrap:wrap;margin-bottom:12px;font-size:12px;color:var(--fg-mute)}
#notice{margin-bottom:12px;padding:8px 12px;border:1px solid var(--err-line);background:var(--err-bg);color:var(--err-fg);border-radius:3px;font-size:12px}
#admin-bar{margin-bottom:12px;padding:10px 12px;border:1px solid var(--hair);background:var(--surface);border-radius:3px;display:flex;align-items:center;gap:8px;flex-wrap:wrap}
#admin-bar input{min-width:240px;flex:1}
.kpi-strip{display:grid;grid-template-columns:1fr 1fr 1fr 1.6fr;background:var(--surface);border:1px solid var(--hair);border-radius:3px;margin-bottom:12px}
.kpi-cell{padding:12px 14px;border-left:1px solid var(--hair)}
.kpi-cell:first-child{border-left:0}
.kpi-label{font-size:11px;font-weight:600;text-transform:uppercase;letter-spacing:0.04em;color:var(--fg-mute);margin-bottom:4px}
.kpi-val{font-size:22px;font-weight:700;line-height:1.15;color:var(--fg);font-variant-numeric:tabular-nums}
.kpi-sub{font-size:12px;color:var(--fg-dim);margin-top:3px}
#graph{display:flex;align-items:flex-end;height:40px;gap:3px;margin-top:4px}
#graph i{background:var(--accent);flex:1;min-height:2px;border-radius:2px 2px 0 0}
.filter-bar{display:flex;align-items:center;gap:8px;flex-wrap:wrap;margin-bottom:12px}
.filter-bar input[type="search"]{flex:2;min-width:220px}
.filter-bar select{flex:1;min-width:130px}
.grid{display:grid;grid-template-columns:1.7fr 1fr;gap:12px;align-items:start}
.panel{background:var(--surface);border:1px solid var(--hair);border-radius:3px;padding:14px;min-width:0}
.panel-head{display:flex;align-items:center;justify-content:space-between;gap:10px;flex-wrap:wrap;margin-bottom:10px}
.panel-title{font-size:14px;font-weight:600;margin:0;color:var(--fg)}
.panel-sub{font-size:12px;color:var(--fg-mute);margin:0}
.list-row{display:flex;align-items:flex-start;justify-content:space-between;gap:10px;width:100%;text-align:left;background:var(--surface);border:0;border-top:1px solid var(--hair);padding:10px 8px;border-radius:0}
.list-row:hover{background:#FAFBFD}
.list-row.active{background:var(--accent-tint);box-shadow:inset 3px 0 0 var(--accent)}
.row-main{min-width:0;flex:1}
.row-title{font-weight:600;color:var(--fg);font-size:13px}
.row-meta{font-size:12px;color:var(--fg-dim);margin-top:2px;overflow-wrap:anywhere}
.row-detail{font-size:12px;color:var(--err-fg);margin-top:3px;font-family:"Cascadia Mono","Consolas",ui-monospace,monospace;overflow-wrap:anywhere}
.row-side{display:flex;flex-direction:column;align-items:flex-end;gap:4px;flex-shrink:0}
.pill{display:inline-block;padding:2px 7px;border-radius:2px;font-size:11px;font-weight:600;border:1px solid var(--hair);background:var(--well);color:var(--fg-dim);white-space:nowrap}
.pill-open{background:var(--err-bg);color:var(--err-fg);border-color:var(--err-line)}
.pill-working{background:var(--accent-tint);color:var(--accent-hi);border-color:var(--accent-line)}
.pill-fixed{background:var(--ok-bg);color:var(--ok-fg);border-color:var(--ok-line)}
.pill-again{background:var(--warn-bg);color:var(--warn-fg);border-color:var(--warn-line)}
.kv{display:grid;grid-template-columns:110px 1fr;gap:6px 10px;font-size:12px;margin:10px 0}
.kv dt{color:var(--fg-mute);font-weight:500}
.kv dd{margin:0;color:var(--fg);overflow-wrap:anywhere;word-break:break-word}
.detail-box{padding:8px 10px;background:var(--well);border:1px solid var(--hair);border-radius:2px;font-family:"Cascadia Mono","Consolas",ui-monospace,monospace;font-size:12px;overflow-wrap:anywhere;margin-top:8px}
.table-wrap{background:var(--surface);border:1px solid var(--hair);border-radius:3px;overflow-x:auto}
table{width:100%;border-collapse:collapse;font-size:12px}
th{background:var(--well);color:var(--fg-dim);font-weight:600;text-align:left;padding:8px 10px;border-bottom:1px solid var(--hair);white-space:nowrap;font-size:11px;text-transform:uppercase;letter-spacing:0.03em}
td{padding:8px 10px;border-bottom:1px solid var(--hair);vertical-align:top}
tr:last-child td{border-bottom:0}
tbody tr:hover{background:#FAFBFD}
.empty{padding:24px 8px;color:var(--fg-mute);text-align:center}
.footer-note{margin-top:16px;font-size:12px;color:var(--fg-mute)}
[hidden]{display:none!important}
@media(max-width:960px){
  .kpi-strip{grid-template-columns:1fr 1fr}
  .kpi-cell{border-bottom:1px solid var(--hair)}
  .grid{grid-template-columns:1fr}
}
@media(max-width:600px){
  .kpi-strip{grid-template-columns:1fr}
  .filter-bar>*{flex:1 1 100%}
}
</style>
</head>
<body>
<header>
  <div class="wrap">
    <div class="topbar">
      <div class="brand">TRUONGPHATCOM</div>
      <span class="brand-sep">/</span>
      <div class="brand-sub">Sổ lỗi và Chẩn đoán Windows Tweaker</div>
      <div class="space"></div>
      <div class="controls-top">
        <select id="days" aria-label="Khoảng thời gian">
          <option value="1">24 giờ qua</option>
          <option value="7">7 ngày qua</option>
          <option value="30" selected>30 ngày qua</option>
        </select>
        <button id="reload" class="btn-primary">Làm mới</button>
        <button id="manage" class="btn-subtle">Quản trị</button>
        <button id="logout" class="btn-subtle" hidden>Thoát quản trị</button>
      </div>
    </div>
    <nav class="tabbar" aria-label="Phân hệ">
      <button id="tab-issues" class="tab active" type="button">Sổ lỗi</button>
      <button id="tab-hw" class="tab" type="button">Cấu hình và Khởi chạy</button>
    </nav>
  </div>
</header>
<main class="wrap">
  <div id="admin-bar" hidden>
    <label for="key">Khóa quản trị</label>
    <input id="key" type="password" autocomplete="current-password" placeholder="Nhập ADMIN_KEY để cập nhật trạng thái xử lý">
    <button id="unlock" class="btn-primary" type="button">Mở khóa</button>
    <button id="cancel-admin" class="btn-subtle" type="button">Đóng</button>
  </div>
  <div id="notice" role="alert" hidden></div>
  <div class="meta-bar">
    <span id="sync">Đang tải dữ liệu...</span>
    <span id="scope-info">Nguồn: truongphatcom.exe</span>
  </div>

  <section id="view-issues">
    <div class="kpi-strip">
      <div class="kpi-cell">
        <div class="kpi-label">Báo cáo lỗi</div>
        <div class="kpi-val" id="total">0</div>
        <div class="kpi-sub">Không tính heartbeat</div>
      </div>
      <div class="kpi-cell">
        <div class="kpi-label">Nhóm chưa xử lý</div>
        <div class="kpi-val" id="pending">0</div>
        <div class="kpi-sub">Mới, Đang xử lý, Tái diễn</div>
      </div>
      <div class="kpi-cell">
        <div class="kpi-label">Lỗi tái diễn</div>
        <div class="kpi-val" id="again">0</div>
        <div class="kpi-sub">Xuất hiện lại sau khi sửa</div>
      </div>
      <div class="kpi-cell">
        <div class="kpi-label">Xu hướng theo ngày (UTC+7)</div>
        <div id="graph"></div>
      </div>
    </div>

    <div class="filter-bar">
      <input type="search" id="search" placeholder="Tìm mã lỗi, dòng máy, CPU, GPU, mainboard, chi tiết" aria-label="Tìm lỗi">
      <select id="ver" aria-label="Phiên bản"></select>
      <select id="os" aria-label="Windows Build"></select>
      <select id="model" aria-label="Dòng máy"></select>
      <select id="cpu" aria-label="CPU"></select>
      <select id="status" aria-label="Trạng thái"><option value="">Mọi trạng thái</option></select>
      <select id="sort" aria-label="Sắp xếp">
        <option value="last">Mới nhất</option>
        <option value="n">Nhiều nhất</option>
      </select>
      <button id="clear" type="button">Xóa bộ lọc</button>
    </div>

    <div class="grid">
      <section class="panel">
        <div class="panel-head">
          <h2 class="panel-title">Nhóm sự cố</h2>
          <p class="panel-sub" id="group-count">0 nhóm</p>
        </div>
        <div id="list"></div>
      </section>
      <aside class="panel" id="detail">
        <div class="empty">Chọn một nhóm sự cố ở danh sách bên trái để xem chi tiết.</div>
      </aside>
    </div>
  </section>

  <section id="view-hw" hidden>
    <div class="filter-bar">
      <input type="search" id="hw-search" placeholder="Lọc theo dòng máy, mainboard, CPU, GPU, RAM" aria-label="Lọc cấu hình">
    </div>
    <div class="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Dòng máy</th>
            <th>Mainboard</th>
            <th>CPU</th>
            <th>GPU</th>
            <th>RAM</th>
            <th>Build</th>
            <th>Phiên bản</th>
            <th class="num">Khởi chạy</th>
            <th class="num">Lỗi</th>
            <th>Lần cuối</th>
          </tr>
        </thead>
        <tbody id="hw-body"></tbody>
      </table>
    </div>
  </section>

  <p class="footer-note">Số liệu thống kê theo báo cáo thực tế từ truongphatcom.exe, tự làm mới mỗi 60 giây.</p>
</main>
<script>
const $=id=>document.getElementById(id)
const labels={
  panic:"Ngoại lệ chưa bắt được (Panic)",
  startup:"Không khởi động được ứng dụng",
  admin:"Thiếu quyền quản trị (UAC)",
  registry:"Lỗi đọc hoặc ghi Registry",
  service:"Lỗi điều khiển Windows Service",
  network:"Lỗi thao tác cấu hình mạng",
  power:"Lỗi thao tác Power Plan",
  gpu:"Lỗi tối ưu GPU hoặc BCD",
  audio:"Lỗi thiết lập âm thanh",
  ui:"Lỗi giao diện WPF",
  update_check:"Lỗi kiểm tra cập nhật",
  heartbeat:"Nhịp khởi chạy bình thường",
  test:"Báo cáo thử"
}
const states={open:"Mới",working:"Đang xử lý",fixed:"Đã sửa",again:"Tái diễn"}
const tips={
  panic:"Kiểm tra mã lỗi ngoại lệ, dòng code và bản Windows Build; đối chiếu C:\\\\ProgramData\\\\Tweaker\\\\crash.log nếu tái hiện được.",
  startup:"Kiểm tra lỗi Nạp tweaks.json, SingleInstance hoặc quyền truy cập dữ liệu cục bộ.",
  registry:"Kiểm tra IOException/UnauthorizedAccessException trong RealRegistryStore hoặc RegistryWatcher.",
  test:"Sự kiện kiểm tra đường truyền telemetry của truongphatcom.exe."
}
let token="",data=[],hwData=[],view="issues",selected="",busy=false
const stamp=t=>new Date(t*1000).toLocaleString("vi-VN",{timeZone:"Asia/Ho_Chi_Minh"})
const node=(tag,text,cl="")=>{const n=document.createElement(tag);n.textContent=text;if(cl)n.className=cl;return n}
const keyOf=r=>[r.code,r.line,r.version,r.build,r.model,r.cpu||"",r.gpu||"",r.board||"",r.detail||"",r.day].join("|")
for(const[k,v]of Object.entries(states))$("status").add(new Option(v,k))

function setNotice(msg){
  const el=$("notice")
  el.textContent=msg||""
  el.hidden=!msg
}

function fillSelect(id,title,field){
  const el=$(id),old=el.value
  el.replaceChildren(new Option(title,""))
  for(const v of [...new Set(data.map(r=>String(r[field]||"")).filter(Boolean))].sort()){
    el.add(new Option(v,v))
  }
  el.value=old
  if(el.selectedIndex<0)el.selectedIndex=0
}

async function api(path,body){
  const headersObj={"Content-Type":"application/json"}
  if(token)headersObj["Authorization"]="Bearer "+token
  const r=await fetch(path,{method:body?"POST":"GET",headers:headersObj,body:body?JSON.stringify(body):undefined})
  if(!r.ok){
    throw Error(
      r.status===401?"Khóa quản trị không đúng hoặc chưa được cấu hình."
      :r.status===429?"Quá nhiều yêu cầu. Hãy thử lại sau một phút."
      :"Máy chủ chưa phản hồi đúng."
    )
  }
  return r.status===204?null:r.json()
}

async function load(){
  if(busy)return
  busy=true;$("reload").disabled=true
  try{
    setNotice("")
    const d=$("days").value
    const[ov,hw]=await Promise.all([
      api((token?"/api/summary?days=":"/api/overview?days=")+d),
      api("/api/hardware?days="+d)
    ])
    data=ov.rows||[]
    hwData=hw.rows||[]
    fillSelect("ver","Mọi phiên bản","version")
    fillSelect("os","Mọi bản Windows","build")
    fillSelect("model","Mọi dòng máy","model")
    fillSelect("cpu","Mọi CPU","cpu")
    render()
    renderHardware()
    $("sync").textContent="Cập nhật lúc "+stamp(Math.floor(Date.now()/1000))+(ov.truncated?" (hiển thị tối đa 5000 dòng)":"")
  }catch(err){
    setNotice(err.message)
  }finally{
    busy=false;$("reload").disabled=false
  }
}

function filtered(){
  const q=$("search").value.trim().toLowerCase()
  const ver=$("ver").value
  const os=$("os").value
  const model=$("model").value
  const cpu=$("cpu").value
  const st=$("status").value
  const rows=data.filter(r=>{
    if(ver&&r.version!==ver)return false
    if(os&&String(r.build)!==os)return false
    if(model&&r.model!==model)return false
    if(cpu&&r.cpu!==cpu)return false
    if(st&&r.state!==st)return false
    if(!q)return true
    return [r.code,labels[r.code]||"",r.version,r.build,r.model,r.cpu,r.gpu,r.ram,r.board,r.detail,r.day].join(" ").toLowerCase().includes(q)
  })
  const sort=$("sort").value
  rows.sort((a,b)=>sort==="n"?(b.n-a.n||b.last-a.last):(b.last-a.last||b.n-a.n))
  return rows
}

function render(){
  const rows=filtered()
  const nonHb=rows.filter(r=>r.code!=="heartbeat")
  $("total").textContent=nonHb.reduce((s,r)=>s+r.n,0)
  const pendingSet=new Set(nonHb.filter(r=>r.state!=="fixed").map(r=>r.code+"|"+r.line+"|"+r.version))
  $("pending").textContent=pendingSet.size
  $("again").textContent=new Set(nonHb.filter(r=>r.state==="again").map(r=>r.code+"|"+r.line+"|"+r.version)).size

  const byDay=new Map()
  for(const r of nonHb)byDay.set(r.day,(byDay.get(r.day)||0)+r.n)
  const daysSorted=[...byDay.keys()].sort().slice(-14)
  const maxDay=Math.max(1,...daysSorted.map(d=>byDay.get(d)))
  const graph=$("graph")
  graph.replaceChildren()
  if(daysSorted.length===0){
    graph.appendChild(node("span","Không có lỗi trong kỳ","panel-sub"))
  }else{
    for(const d of daysSorted){
      const bar=document.createElement("i")
      const val=byDay.get(d)
      bar.style.height=Math.max(8,Math.round((val/maxDay)*100))+"%"
      bar.title=d+": "+val+" báo cáo"
      graph.appendChild(bar)
    }
  }

  $("group-count").textContent=rows.length+" nhóm"
  const list=$("list")
  list.replaceChildren()
  if(rows.length===0){
    list.appendChild(node("div","Không có sự cố phù hợp bộ lọc.","empty"))
    $("detail").replaceChildren(node("div","Không có dữ liệu chi tiết.","empty"))
    return
  }

  if(!selected||!rows.some(r=>keyOf(r)===selected))selected=keyOf(rows[0])
  for(const r of rows){
    const btn=document.createElement("button")
    btn.type="button"
    const k=keyOf(r)
    btn.className="list-row"+(k===selected?" active":"")
    btn.onclick=()=>{selected=k;render()}

    const left=node("div","","row-main")
    const title=(labels[r.code]||r.code)+" ["+r.code+(r.line>0?":"+r.line:"")+"]"
    left.appendChild(node("div",title,"row-title"))
    const hw=[r.model,r.cpu,r.gpu].filter(Boolean).join(" / ")
    left.appendChild(node("div","v"+r.version+" | Build "+r.build+" | "+r.day+(hw?" | "+hw:""),"row-meta"))
    if(r.detail)left.appendChild(node("div",r.detail,"row-detail"))

    const right=node("div","","row-side")
    right.appendChild(node("span",states[r.state]||r.state,"pill pill-"+(r.state||"open")))
    right.appendChild(node("span",r.n+" lần","panel-sub num"))
    btn.append(left,right)
    list.appendChild(btn)
  }

  const sel=rows.find(r=>keyOf(r)===selected)||rows[0]
  renderDetail(sel)
}

function renderDetail(r){
  const el=$("detail")
  el.replaceChildren()
  el.appendChild(node("h2",(labels[r.code]||r.code),"panel-title"))
  el.appendChild(node("p","Mã: "+r.code+(r.line>0?" | Dòng: "+r.line:"")+" | Phiên bản: "+r.version,"panel-sub"))

  const dl=document.createElement("dl")
  dl.className="kv"
  const pairs=[
    ["Trạng thái",states[r.state]||r.state],
    ["Số báo cáo",String(r.n)],
    ["Ngày (UTC+7)",r.day],
    ["Lần đầu",stamp(r.first)],
    ["Lần cuối",stamp(r.last)],
    ["Windows Build",String(r.build)],
    ["Dòng máy",r.model||"Không rõ"],
    ["Mainboard",r.board||"Không rõ"],
    ["CPU",r.cpu||"Không rõ"],
    ["GPU",r.gpu||"Không rõ"],
    ["RAM",r.ram||"Không rõ"]
  ]
  for(const[k,v]of pairs){
    dl.appendChild(node("dt",k))
    dl.appendChild(node("dd",v))
  }
  el.appendChild(dl)

  if(r.detail){
    el.appendChild(node("div","Chi tiết sự kiện","panel-sub"))
    el.appendChild(node("div",r.detail,"detail-box"))
  }
  if(tips[r.code]){
    el.appendChild(node("p",tips[r.code],"footer-note"))
  }

  if(token){
    const box=node("div","","detail-box")
    box.appendChild(node("div","Cập nhật trạng thái (Quản trị)","panel-sub"))
    const sel=document.createElement("select")
    for(const[k,v]of Object.entries({open:"Mới",working:"Đang xử lý",fixed:"Đã sửa"})){
      sel.add(new Option(v,k))
    }
    sel.value=r.state==="again"?"open":r.state
    const save=node("button","Lưu trạng thái","btn-primary")
    save.type="button"
    save.style.marginLeft="8px"
    save.onclick=async()=>{
      save.disabled=true
      try{
        await api("/api/state",{code:r.code,line:r.line,version:r.version,state:sel.value})
        await load()
      }catch(err){
        setNotice(err.message)
      }finally{
        save.disabled=false
      }
    }
    box.append(sel,save)
    el.appendChild(box)
  }
}

function renderHardware(){
  const q=$("hw-search").value.trim().toLowerCase()
  const rows=hwData.filter(r=>!q||[r.model,r.board,r.cpu,r.gpu,r.ram,r.versions].join(" ").toLowerCase().includes(q))
  const body=$("hw-body")
  body.replaceChildren()
  if(rows.length===0){
    const tr=document.createElement("tr")
    const td=node("td","Chưa có dữ liệu cấu hình trong khoảng thời gian đã chọn.","empty")
    td.colSpan=10
    tr.appendChild(td)
    body.appendChild(tr)
    return
  }
  for(const r of rows){
    const tr=document.createElement("tr")
    tr.append(
      node("td",r.model||""),
      node("td",r.board||""),
      node("td",r.cpu||""),
      node("td",r.gpu||""),
      node("td",r.ram||""),
      node("td",String(r.latest_build||""),"num"),
      node("td",r.versions||""),
      node("td",String(r.heartbeats||0),"num"),
      node("td",String(r.errors||0),"num"),
      node("td",stamp(r.last))
    )
    body.appendChild(tr)
  }
}

$("tab-issues").onclick=()=>{
  view="issues"
  $("tab-issues").classList.add("active")
  $("tab-hw").classList.remove("active")
  $("view-issues").hidden=false
  $("view-hw").hidden=true
}
$("tab-hw").onclick=()=>{
  view="hw"
  $("tab-hw").classList.add("active")
  $("tab-issues").classList.remove("active")
  $("view-issues").hidden=true
  $("view-hw").hidden=false
}
$("manage").onclick=()=>{$("admin-bar").hidden=false;$("key").focus()}
$("cancel-admin").onclick=()=>{$("admin-bar").hidden=true}
$("unlock").onclick=async()=>{
  const val=$("key").value.trim()
  if(!val)return
  token=val
  $("admin-bar").hidden=true
  $("manage").hidden=true
  $("logout").hidden=false
  await load()
}
$("logout").onclick=()=>{
  token=""
  $("key").value=""
  $("manage").hidden=false
  $("logout").hidden=true
  load()
}
$("reload").onclick=load
$("days").onchange=load
for(const id of["search","ver","os","model","cpu","status","sort"])$(id).oninput=render
$("hw-search").oninput=renderHardware
$("clear").onclick=()=>{
  for(const id of["search","ver","os","model","cpu","status"])$(id).value=""
  $("sort").value="last"
  render()
}
load()
setInterval(load,60000)
</script>
</body>
</html>`;
