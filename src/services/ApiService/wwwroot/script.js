// API base: mismo host (ApiService)
const API = { posts: '/api/posts', analysis: '/api/analysis' };

let posts = [];

function showSection(sectionId) {
  const sections = document.querySelectorAll('main > section');
  sections.forEach(sec => { sec.classList.add('hidden-section'); sec.classList.remove('active-section'); });
  document.getElementById(sectionId).classList.remove('hidden-section');
  document.getElementById(sectionId).classList.add('active-section');
}

function preventLinkDefault(id, handler){ const el = document.getElementById(id); el.addEventListener('click', (e)=>{ e.preventDefault(); handler(); }); }
preventLinkDefault('nav-home', () => { loadPosts(); showSection('home-section'); });
preventLinkDefault('nav-upload', () => showSection('upload-section'));
preventLinkDefault('nav-profile', () => { loadPosts(); showSection('profile-section'); });
preventLinkDefault('nav-analysis', () => { showSection('analysis-section'); renderAnalysis(); });

function renderPosts() {
  const container = document.getElementById('posts-container');
  container.innerHTML = '';
  if (posts.length === 0) { container.innerHTML = "<p style='text-align:center;color:#888'>¡Aún no hay publicaciones! Sube tu primer post para empezar.</p>"; }
  posts.slice().reverse().forEach(post => {
    const postEl = document.createElement('div'); postEl.className = 'post';
    const d = new Date(post.date);
    postEl.innerHTML = `
      <img src="${post.image}" alt="Post Image">
      <div class="post-info">
        <p class="post-caption">${post.caption}</p>
        <p class="post-likes">❤️ ${post.likes} likes</p>
        ${post.location ? `<p class="post-location">📍 ${post.location}</p>` : ''}
        <small class="post-date">${d.toLocaleString()}</small>
      </div>
    `;
    container.appendChild(postEl);
  });
  document.getElementById('my-posts-container').innerHTML = container.innerHTML;
}

async function loadPosts(){
  try{
    const res = await fetch(API.posts);
    posts = await res.json();
    renderPosts();
  }catch(err){ console.error(err); alert('No se pudieron cargar los posts.'); }
}

// Upload
const uploadForm = document.getElementById('upload-form');
const imageInput = document.getElementById('post-image');
const captionInput = document.getElementById('post-caption');
const dateInput = document.getElementById('post-date');
const locationInput = document.getElementById('post-location');
const previewDiv = document.getElementById('image-preview');

imageInput.addEventListener('change', () => {
  const file = imageInput.files[0]; if (!file) return;
  const reader = new FileReader(); reader.onload = e => { previewDiv.innerHTML = `<img src="${e.target.result}" alt="Preview" class="preview-image">`; };
  reader.readAsDataURL(file);
});

uploadForm.addEventListener('submit', async (e)=>{
  e.preventDefault();
  const file = imageInput.files[0];
  if(!file) return alert('Por favor, selecciona una imagen.');
  const reader = new FileReader();
  reader.onload = async ev => {
    const payload = {
      image: ev.target.result,
      caption: captionInput.value,
      date: dateInput.value ? new Date(dateInput.value).toISOString() : new Date().toISOString(),
      location: (locationInput.value || '').trim()
    };
    try{
      const res = await fetch(API.posts, { method:'POST', headers:{'Content-Type':'application/json'}, body: JSON.stringify(payload)});
      if(!res.ok) throw new Error('Falló el guardado');
      await loadPosts();
      uploadForm.reset(); previewDiv.innerHTML = ''; showSection('home-section');
    }catch(err){ console.error(err); alert('No se pudo guardar el post.'); }
  };
  reader.readAsDataURL(file);
});

async function renderAnalysis(){
  const wordC = document.getElementById('word-frequency-chart-container');
  const postC = document.getElementById('post-frequency-chart-container');
  wordC.innerHTML = '<canvas id="word-frequency-chart"></canvas>';
  postC.innerHTML = '<canvas id="post-frequency-chart"></canvas>';
  const suggestedList = document.getElementById('suggested-times-list'); suggestedList.innerHTML = '';
  if(!posts || posts.length===0){ suggestedList.innerHTML += `<li>✨ ¡Aún no hay posts para analizar!</li>`; wordC.style.display='none'; postC.style.display='none'; return; }
  wordC.style.display='block'; postC.style.display='block';
  try{
    const res = await fetch(API.analysis);
    const data = await res.json();
    // words
    new Chart(document.getElementById('word-frequency-chart').getContext('2d'), {
      type: 'bar',
      data: { labels: data.wordLabels, datasets: [{ label:'Frecuencia', data: data.wordData, backgroundColor:'#3498db' }] },
      options: { responsive:true, plugins:{ legend:{display:false}, title:{display:true, text:'Las 10 Palabras Más Usadas', font:{size:16} } }, scales:{ y:{ beginAtZero:true, ticks:{precision:0} } } }
    });
    // post frequency
    new Chart(document.getElementById('post-frequency-chart').getContext('2d'), {
      type: 'bar',
      data: { labels: data.postFrequencyLabels, datasets: [{ label:'Número de veces', data: data.postFrequencyData, backgroundColor:'#e74c3c' }] },
      options: { responsive:true, plugins:{ title:{ display:true, text:'Días entre Publicaciones', font:{size:16} } }, scales:{ y:{ beginAtZero:true, ticks:{precision:0} }, x:{ title:{ display:true, text:'Días' } } } }
    });
    if (data.avgHour != null) suggestedList.innerHTML += `<li>📊 Hora promedio de tus publicaciones: <b>${String(data.avgHour).padStart(2,'0')}:00</b></li>`;
    (data.suggestions || []).forEach(s => { const li = document.createElement('li'); li.innerHTML = s; suggestedList.appendChild(li); });
  }catch(err){ console.error(err); suggestedList.innerHTML = '<li>No se pudo generar el análisis.</li>'; }
}

loadPosts();
