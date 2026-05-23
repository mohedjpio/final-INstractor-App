/* ============================================================
   EduPlatform Premium JS  –  v2 (fully fixed)
   ── Fixes applied ──────────────────────────────────────────
   • Counter: fired-flag prevents double-start if IO fires twice
   • Counter: start timestamp reuse guard
   • Theme toggle: updates ALL live Chart.js instances
   • Charts: stored in window.EDU_CHARTS registry for cleanup
   • Sparklines: DPR-aware canvas sizing, single-pass draw
   • ResizeObserver: debounced chart resize on sidebar toggle
   • Orb-3: conflicting transform removed (handled in CSS)
   • All IntersectionObservers disconnected immediately after use
   ============================================================ */

// ── Theme key ──────────────────────────────────────────────
const THEME_KEY = 'eduTheme';

// ── Chart registry (prevents "canvas already in use") ──────
window.EDU_CHARTS = window.EDU_CHARTS || {};

function applyTheme(theme) {
  document.documentElement.setAttribute('data-theme', theme);
  const icon = document.getElementById('themeIcon');
  if (icon) icon.textContent = theme === 'dark' ? '☀️' : '🌙';
  localStorage.setItem(THEME_KEY, theme);

  // ── Update every live Chart.js instance ──────────────────
  // FIX: previously charts were never updated on theme switch,
  // causing wrong grid colors and requiring a full page reload.
  const gridCol = theme === 'dark'
    ? 'rgba(255,255,255,0.06)'
    : 'rgba(0,0,0,0.05)';
  const tickCol = theme === 'dark' ? '#94a3b8' : '#6b7280';
  const fontCol = theme === 'dark' ? '#94a3b8' : '#6b7280';

  Object.values(window.EDU_CHARTS).forEach(chart => {
    if (!chart || chart.destroyed) return;

    // Update font color
    chart.options.plugins.legend && (chart.options.plugins.legend.labels.color = fontCol);

    // Update scale colors
    if (chart.options.scales) {
      Object.values(chart.options.scales).forEach(scale => {
        if (scale.grid)  scale.grid.color  = gridCol;
        if (scale.ticks) scale.ticks.color = tickCol;
      });
    }
    chart.update('none'); // 'none' = skip animation, instant update
  });
}

function toggleTheme() {
  const current = document.documentElement.getAttribute('data-theme') || 'light';
  applyTheme(current === 'dark' ? 'light' : 'dark');
}

// Apply saved theme immediately (before DOM ready to avoid flash)
(function () {
  const saved = localStorage.getItem(THEME_KEY) ||
    (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  // Set attribute synchronously — no applyTheme() call here to avoid
  // touching charts before they exist
  document.documentElement.setAttribute('data-theme', saved);
})();

// ── Sidebar Toggle (mobile) ────────────────────────────────
function toggleSidebar() {
  const sidebar = document.getElementById('sidebar');
  const overlay = document.getElementById('sidebarOverlay');
  if (!sidebar) return;
  sidebar.classList.toggle('open');
  if (overlay) overlay.classList.toggle('active');
  // Trigger chart resize after sidebar animation completes
  setTimeout(() => {
    Object.values(window.EDU_CHARTS).forEach(c => {
      if (c && !c.destroyed) c.resize();
    });
  }, 380);
}

// ── DOMContentLoaded ───────────────────────────────────────
document.addEventListener('DOMContentLoaded', function () {

  // ── Sync theme icon after DOM ready ─────────────────────
  const savedTheme = localStorage.getItem(THEME_KEY) ||
    (window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light');
  applyTheme(savedTheme);

  // ── Sidebar overlay ──────────────────────────────────────
  const overlay = document.getElementById('sidebarOverlay');
  if (overlay) overlay.addEventListener('click', toggleSidebar);

  // ── Active nav link ──────────────────────────────────────
  const path = window.location.pathname.toLowerCase();
  document.querySelectorAll('.nav-item').forEach(link => {
    const href = (link.getAttribute('href') || '').toLowerCase();
    if (href && href !== '/' && path.startsWith(href)) {
      link.classList.add('active');
    }
  });

  // ── Animated counters ────────────────────────────────────
  // FIX: `fired` flag prevents double-animation if IntersectionObserver
  // triggers twice (can happen at threshold boundaries).
  // FIX: `startTs` scoped outside `step` so it isn't re-null-ified.
  document.querySelectorAll('[data-count]').forEach(el => {
    const target  = parseFloat(el.dataset.count) || 0;
    const prefix  = el.dataset.prefix || '';
    const suffix  = el.dataset.suffix || '';
    const isMoney = el.dataset.money === 'true';
    const duration = 1100;
    let fired = false;
    let startTs = null;

    function step(ts) {
      if (!startTs) startTs = ts;
      const elapsed  = ts - startTs;
      const progress = Math.min(elapsed / duration, 1);
      // Cubic ease-out
      const eased    = 1 - Math.pow(1 - progress, 3);
      const current  = eased * target;

      el.textContent = prefix +
        (isMoney
          ? Math.round(current).toLocaleString('en-US')
          : Math.round(current).toLocaleString()) +
        suffix;

      if (progress < 1) {
        requestAnimationFrame(step);
      } else {
        // Guarantee exact final value (easing may not reach exactly 1.0)
        el.textContent = prefix +
          (isMoney ? target.toLocaleString('en-US') : target.toLocaleString()) +
          suffix;
      }
    }

    const io = new IntersectionObserver(entries => {
      if (entries[0].isIntersecting && !fired) {
        fired = true;
        io.disconnect(); // ← Always disconnect immediately
        requestAnimationFrame(step);
      }
    }, { threshold: 0.1 });

    io.observe(el);
  });

  // ── Toast auto-dismiss ───────────────────────────────────
  document.querySelectorAll('.toast-item').forEach(toast => {
    const hide = () => {
      toast.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
      toast.style.opacity = '0';
      toast.style.transform = 'translateX(40px)';
      setTimeout(() => toast.remove(), 420);
    };
    const tid = setTimeout(hide, 4000);
    // Allow manual dismiss on click
    toast.addEventListener('click', () => { clearTimeout(tid); hide(); });
  });

  // ── Stagger-animate table rows ───────────────────────────
  document.querySelectorAll('.data-table tbody tr').forEach((row, i) => {
    row.style.opacity = '0';
    row.style.transform = 'translateY(8px)';
    // Use CSS transition (not JS animation frame) — more performant
    row.style.transition = `opacity 0.25s ease ${i * 0.035}s, transform 0.25s ease ${i * 0.035}s`;
    // Single rAF to trigger the transition
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        row.style.opacity = '1';
        row.style.transform = 'translateY(0)';
      });
    });
  });

  // ── Progress bars ─────────────────────────────────────────
  // FIX: wrapped in rAF so browser has painted width:0% before transitioning
  document.querySelectorAll('.progress-bar-fill[data-width]').forEach(bar => {
    bar.style.width = '0%';
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        bar.style.width = (bar.dataset.width || '0') + '%';
      });
    });
  });

  // ── Global search clear button ───────────────────────────
  const globalSearch = document.getElementById('globalSearch');
  if (globalSearch) {
    globalSearch.addEventListener('keydown', e => {
      if (e.key === 'Escape') globalSearch.value = '';
    });
  }

  // ── ResizeObserver for chart re-layout ───────────────────
  // FIX: Charts must respond when the main content area changes width
  // (e.g. sidebar toggle, window resize). Without this, charts overflow
  // or collapse to 0 width on mobile.
  let resizeDebounce = null;
  const mainContent = document.querySelector('.main-content');
  if (mainContent && window.ResizeObserver) {
    const ro = new ResizeObserver(() => {
      clearTimeout(resizeDebounce);
      resizeDebounce = setTimeout(() => {
        Object.values(window.EDU_CHARTS).forEach(c => {
          if (c && !c.destroyed) c.resize();
        });
      }, 120);
    });
    ro.observe(mainContent);
  }

});

// ── Toast (programmatic) ───────────────────────────────────
function showToast(message, type = 'success') {
  const container = document.getElementById('toastContainer');
  if (!container) return;
  const icons = { success: '✅', error: '❌', info: 'ℹ️', warning: '⚠️' };
  const item = document.createElement('div');
  item.className = `toast-item toast-${type}`;
  item.innerHTML = `<span>${icons[type] || '📢'}</span><span>${message}</span>`;
  container.appendChild(item);
  const hide = () => {
    item.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
    item.style.opacity = '0';
    item.style.transform = 'translateX(40px)';
    setTimeout(() => item.remove(), 420);
  };
  const tid = setTimeout(hide, 4000);
  item.addEventListener('click', () => { clearTimeout(tid); hide(); });
}

// ── DPR-aware Sparkline ────────────────────────────────────
// FIX 1: Previously used canvas.width (HTML attribute = 100) directly,
//   which ignores devicePixelRatio → blurry on Retina / HiDPI screens.
// FIX 2: The original code duplicated the entire data loop twice
//   (once for fill, once for line) building the same path from scratch.
//   Now: single loop builds shared point array; fill and stroke reuse it.
// FIX 3: No guard for data.length < 2 → division by zero in step calc.
function drawSparkline(canvasId, data, color) {
  const canvas = document.getElementById(canvasId);
  if (!canvas || !data || data.length < 2) return;

  const dpr = window.devicePixelRatio || 1;
  // Read CSS size, not the HTML width/height attributes
  const cssW = canvas.offsetWidth  || 100;
  const cssH = canvas.offsetHeight || 30;

  // Only resize backing store if needed (avoids flicker on repeated calls)
  if (canvas.width !== Math.round(cssW * dpr) || canvas.height !== Math.round(cssH * dpr)) {
    canvas.width  = Math.round(cssW * dpr);
    canvas.height = Math.round(cssH * dpr);
    canvas.style.width  = cssW + 'px';
    canvas.style.height = cssH + 'px';
  }

  const ctx  = canvas.getContext('2d');
  const W    = canvas.width;
  const H    = canvas.height;
  ctx.scale(dpr, dpr); // scale once then draw in CSS pixels
  ctx.clearRect(0, 0, cssW, cssH);

  const max  = Math.max(...data);
  const min  = Math.min(...data);
  const span = max - min || 1; // guard division by zero
  const step = cssW / (data.length - 1);
  const pad  = cssH * 0.10; // 10% vertical padding

  // ── Build point array once ────────────────────────────────
  const points = data.map((v, i) => ({
    x: i * step,
    y: cssH - pad - ((v - min) / span) * (cssH - pad * 2)
  }));

  // ── Gradient fill ─────────────────────────────────────────
  const grad = ctx.createLinearGradient(0, 0, 0, cssH);
  grad.addColorStop(0, color + '44');
  grad.addColorStop(1, color + '00');

  ctx.beginPath();
  ctx.moveTo(points[0].x, points[0].y);
  for (let i = 1; i < points.length; i++) {
    // Smooth curve using cardinal spline control points
    const cp1x = (points[i - 1].x + points[i].x) / 2;
    ctx.bezierCurveTo(cp1x, points[i - 1].y, cp1x, points[i].y, points[i].x, points[i].y);
  }
  ctx.lineTo(points[points.length - 1].x, cssH);
  ctx.lineTo(points[0].x, cssH);
  ctx.closePath();
  ctx.fillStyle = grad;
  ctx.fill();

  // ── Stroke line (reuse points, no re-loop) ────────────────
  ctx.beginPath();
  ctx.moveTo(points[0].x, points[0].y);
  for (let i = 1; i < points.length; i++) {
    const cp1x = (points[i - 1].x + points[i].x) / 2;
    ctx.bezierCurveTo(cp1x, points[i - 1].y, cp1x, points[i].y, points[i].x, points[i].y);
  }
  ctx.strokeStyle = color;
  ctx.lineWidth   = 1.5;
  ctx.lineJoin    = 'round';
  ctx.lineCap     = 'round';
  ctx.stroke();

  // Reset scale to avoid accumulation on repeated calls
  ctx.setTransform(1, 0, 0, 1, 0, 0);
}

// ── Safe Chart factory ─────────────────────────────────────
// FIX: Destroys any pre-existing chart on the canvas before creating
// a new one. Prevents the "Canvas is already in use" error on hot
// reloads, browser back/forward, or partial re-renders.
function safeChart(id, config) {
  if (window.EDU_CHARTS[id] && !window.EDU_CHARTS[id].destroyed) {
    window.EDU_CHARTS[id].destroy();
  }
  const canvas = document.getElementById(id);
  if (!canvas) return null;
  const chart = new Chart(canvas, config);
  window.EDU_CHARTS[id] = chart;
  return chart;
}
