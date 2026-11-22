(function () {
  "use strict";

  var data = window.SITE_DATA;
  if (!data || !Array.isArray(data.pages)) return;

  var body = document.body;
  var pageId = body.getAttribute("data-page-id") || "home";
  var rawRoot = body.getAttribute("data-site-root") || ".";
  var rootPrefix = rawRoot.replace(/\/+$/, "");

  function resolveUrl(relPath) {
    if (!relPath) return rootPrefix + "/index.html";
    return rootPrefix + "/" + relPath.replace(/^\/+/, "");
  }

  function escapeHtml(str) {
    return String(str)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;");
  }

  function normalizeText(str) {
    return String(str || "")
      .toLowerCase()
      .normalize("NFD")
      .replace(/[\u0300-\u036f]/g, "");
  }

  var pagesById = {};
  data.pages.forEach(function (p) {
    pagesById[p.id] = p;
  });

  var currentPage = pagesById[pageId] || null;
  var isHome = pageId === "home";

  // Guardar última página visitada para mostrar "Continuar leyendo" en el índice
  if (currentPage) {
    try {
      localStorage.setItem(
        "temario_csharp_last_page",
        JSON.stringify({
          id: currentPage.id,
          title: currentPage.title,
          badge: currentPage.badge,
          path: currentPage.path,
          ts: Date.now()
        })
      );
    } catch (e) {}
  }

  body.classList.add("has-site-nav");

  // -------------------------------------------------------------------------
  // 1. Barra superior fija
  // -------------------------------------------------------------------------
  var topbar = document.createElement("nav");
  topbar.className = "site-topbar";
  topbar.setAttribute("aria-label", "Navegación principal del temario");

  var crumbHtml = "";
  if (currentPage) {
    crumbHtml =
      '<span class="site-crumb-sep" aria-hidden="true">/</span>' +
      '<span class="site-crumb-current" title="' +
      escapeHtml(currentPage.title) +
      '">' +
      escapeHtml(currentPage.shortTitle || currentPage.title) +
      "</span>";
  }

  var relatedHtml = "";
  if (currentPage && currentPage.related && pagesById[currentPage.related.id]) {
    var relPage = pagesById[currentPage.related.id];
    relatedHtml =
      '<a class="site-btn site-btn-related" href="' +
      escapeHtml(resolveUrl(relPage.path)) +
      '" title="' +
      escapeHtml(relPage.title) +
      '">' +
      escapeHtml(currentPage.related.label) +
      "</a>";
  }

  topbar.innerHTML =
    '<div class="site-topbar-inner">' +
    '  <div class="site-topbar-left">' +
    '    <a class="site-brand" href="' +
    escapeHtml(resolveUrl("index.html")) +
    '" title="Ir al índice general del temario">' +
    '      <span class="site-brand-mark">C#</span>' +
    "      <span>Programación 1º DAM</span>" +
    "    </a>" +
    crumbHtml +
    "  </div>" +
    '  <div class="site-topbar-right">' +
    relatedHtml +
    '    <button type="button" class="site-btn" id="siteSearchTrigger" aria-label="Buscar en todo el temario">' +
    '      <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/></svg>' +
    '      <span class="site-btn-label-hide-sm">Buscar</span>' +
    '      <span class="site-kbd">Ctrl+K</span>' +
    "    </button>" +
    '    <button type="button" class="site-btn site-btn-primary" id="siteDrawerTrigger" aria-expanded="false" aria-controls="siteDrawer">' +
    '      <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><line x1="3" y1="6" x2="21" y2="6"/><line x1="3" y1="12" x2="21" y2="12"/><line x1="3" y1="18" x2="21" y2="18"/></svg>' +
    "      <span>Temario</span>" +
    "    </button>" +
    "  </div>" +
    "</div>" +
    '<div class="site-progress-track" aria-hidden="true"><div class="site-progress-bar" id="siteProgressBar"></div></div>';

  document.body.insertBefore(topbar, document.body.firstChild);

  // -------------------------------------------------------------------------
  // 2. Panel lateral (Drawer) con todo el temario
  // -------------------------------------------------------------------------
  var drawerBackdrop = document.createElement("div");
  drawerBackdrop.className = "site-drawer-backdrop";
  drawerBackdrop.id = "siteDrawerBackdrop";

  var drawer = document.createElement("aside");
  drawer.className = "site-drawer";
  drawer.id = "siteDrawer";
  drawer.setAttribute("aria-label", "Índice completo del curso");

  var groups = [
    { id: "eval1", label: "1ª Evaluación · Fundamentos de C#" },
    { id: "eval2", label: "2ª Evaluación · POO, Colecciones y Bibliotecas" },
    { id: "eval3", label: "3ª Evaluación · Ficheros, Persistencia y BD" }
  ];

  var drawerBodyHtml =
    '<div class="site-drawer-group">' +
    '  <ul class="site-drawer-list">' +
    '    <li><a class="site-drawer-link' +
    (isHome ? " active" : "") +
    '" href="' +
    escapeHtml(resolveUrl("index.html")) +
    '"><span class="site-drawer-pill">IN</span><span>Portada e índice general</span></a></li>' +
    "  </ul>" +
    "</div>";

  groups.forEach(function (g) {
    var items = data.pages.filter(function (p) {
      return p.group === g.id;
    });
    if (!items.length) return;
    drawerBodyHtml +=
      '<div class="site-drawer-group">' +
      '  <div class="site-drawer-group-title">' +
      escapeHtml(g.label) +
      "</div>" +
      '  <ul class="site-drawer-list">';
    items.forEach(function (p) {
      var cls = "site-drawer-link";
      if (p.id === pageId) cls += " active";
      if (p.isComplement) cls += " is-sub";
      drawerBodyHtml +=
        '    <li><a class="' +
        cls +
        '" href="' +
        escapeHtml(resolveUrl(p.path)) +
        '">' +
        '<span class="site-drawer-pill">' +
        escapeHtml(p.pill) +
        "</span>" +
        "<span>" +
        escapeHtml(p.shortTitle || p.title) +
        "</span></a></li>";
    });
    drawerBodyHtml += "  </ul></div>";
  });

  drawer.innerHTML =
    '<div class="site-drawer-header">' +
    "  <div>" +
    '    <div class="site-drawer-title">Temario de Programación</div>' +
    '    <div class="site-drawer-sub">1º DAM &middot; C# / .NET</div>' +
    "  </div>" +
    '  <button type="button" class="site-icon-close" id="siteDrawerClose" aria-label="Cerrar menú">&times;</button>' +
    "</div>" +
    '<div class="site-drawer-body">' +
    drawerBodyHtml +
    "</div>";

  document.body.appendChild(drawerBackdrop);
  document.body.appendChild(drawer);

  var drawerBtn = document.getElementById("siteDrawerTrigger");
  var drawerClose = document.getElementById("siteDrawerClose");

  function openDrawer() {
    drawer.classList.add("open");
    drawerBackdrop.classList.add("open");
    drawerBtn.setAttribute("aria-expanded", "true");
    var activeLink = drawer.querySelector(".site-drawer-link.active");
    if (activeLink && activeLink.scrollIntoView) {
      activeLink.scrollIntoView({ block: "nearest" });
    }
  }

  function closeDrawer() {
    drawer.classList.remove("open");
    drawerBackdrop.classList.remove("open");
    drawerBtn.setAttribute("aria-expanded", "false");
  }

  drawerBtn.addEventListener("click", function () {
    if (drawer.classList.contains("open")) closeDrawer();
    else openDrawer();
  });
  drawerClose.addEventListener("click", closeDrawer);
  drawerBackdrop.addEventListener("click", closeDrawer);

  // -------------------------------------------------------------------------
  // 3. Búsqueda global (Ctrl+K) sobre temas y apartados
  // -------------------------------------------------------------------------
  var searchEntries = [];
  data.pages.forEach(function (p) {
    searchEntries.push({
      type: p.group === "ejercicios" ? "Ejercicios" : p.isComplement ? "Complemento" : "Tema",
      title: p.title,
      meta: p.subtitle || p.badge,
      href: resolveUrl(p.path),
      searchText: normalizeText(
        p.title + " " + (p.subtitle || "") + " " + (p.badge || "") + " " + (p.keywords || "")
      ),
      priority: 2
    });
    if (Array.isArray(p.sections)) {
      p.sections.forEach(function (sec) {
        searchEntries.push({
          type: p.pill,
          title: sec.text,
          meta: p.shortTitle || p.title,
          href: resolveUrl(p.path) + (sec.id ? "#" + sec.id : ""),
          searchText: normalizeText(sec.text + " " + p.title + " " + p.pill),
          priority: 1
        });
      });
    }
  });

  // Exponer función de búsqueda para que index.html también la pueda usar
  window.siteSearchQuery = function (query, limit) {
    var q = normalizeText(query).trim();
    var maxItems = limit || 24;
    if (!q) {
      return searchEntries
        .filter(function (e) {
          return e.priority === 2;
        })
        .slice(0, maxItems);
    }
    var terms = q.split(/\s+/).filter(Boolean);
    var scored = [];
    for (var i = 0; i < searchEntries.length; i++) {
      var entry = searchEntries[i];
      var match = true;
      for (var t = 0; t < terms.length; t++) {
        if (entry.searchText.indexOf(terms[t]) === -1) {
          match = false;
          break;
        }
      }
      if (!match) continue;
      var normTitle = normalizeText(entry.title);
      var score = entry.priority * 10;
      if (normTitle.indexOf(q) !== -1) score += 25;
      if (normTitle.indexOf(terms[0]) === 0) score += 15;
      scored.push({ entry: entry, score: score });
    }
    scored.sort(function (a, b) {
      return b.score - a.score;
    });
    return scored.slice(0, maxItems).map(function (s) {
      return s.entry;
    });
  };

  var searchBackdrop = document.createElement("div");
  searchBackdrop.className = "site-search-backdrop";
  searchBackdrop.id = "siteSearchBackdrop";
  searchBackdrop.setAttribute("role", "dialog");
  searchBackdrop.setAttribute("aria-modal", "true");
  searchBackdrop.setAttribute("aria-label", "Buscador del temario");

  searchBackdrop.innerHTML =
    '<div class="site-search-modal">' +
    '  <div class="site-search-head">' +
    '    <svg class="site-search-icon" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/></svg>' +
    '    <input type="text" class="site-search-input" id="siteSearchInput" placeholder="Buscar tema o apartado (ej. LINQ, MySQL, override, StreamReader, JSON)..." autocomplete="off" />' +
    '    <span class="site-kbd">ESC</span>' +
    "  </div>" +
    '  <div class="site-search-results" id="siteSearchResults"></div>' +
    '  <div class="site-search-foot">' +
    "    <span>Usa &uarr; &darr; para moverte y Enter para abrir</span>" +
    '    <span id="siteSearchCount"></span>' +
    "  </div>" +
    "</div>";

  document.body.appendChild(searchBackdrop);

  var searchInput = document.getElementById("siteSearchInput");
  var searchResultsEl = document.getElementById("siteSearchResults");
  var searchCountEl = document.getElementById("siteSearchCount");
  var searchTrigger = document.getElementById("siteSearchTrigger");
  var currentResults = [];
  var selectedIdx = 0;

  function renderSearchResults(query) {
    currentResults = window.siteSearchQuery(query, 28);
    selectedIdx = 0;
    searchCountEl.textContent =
      currentResults.length + (currentResults.length === 1 ? " resultado" : " resultados");

    if (!currentResults.length) {
      searchResultsEl.innerHTML =
        '<div class="site-search-empty">No se encontraron temas ni apartados para <strong>' +
        escapeHtml(query) +
        "</strong>.</div>";
      return;
    }

    searchResultsEl.innerHTML = currentResults
      .map(function (item, idx) {
        return (
          '<a class="site-search-item' +
          (idx === 0 ? " selected" : "") +
          '" href="' +
          escapeHtml(item.href) +
          '" data-idx="' +
          idx +
          '">' +
          '  <div class="site-search-item-main">' +
          '    <div class="site-search-item-title">' +
          escapeHtml(item.title) +
          "</div>" +
          '    <div class="site-search-item-meta">' +
          escapeHtml(item.meta) +
          "</div>" +
          "  </div>" +
          '  <span class="site-search-tag">' +
          escapeHtml(item.type) +
          "</span>" +
          "</a>"
        );
      })
      .join("");
  }

  function updateSelected(newIdx) {
    var items = searchResultsEl.querySelectorAll(".site-search-item");
    if (!items.length) return;
    if (newIdx < 0) newIdx = items.length - 1;
    if (newIdx >= items.length) newIdx = 0;
    items[selectedIdx] && items[selectedIdx].classList.remove("selected");
    selectedIdx = newIdx;
    items[selectedIdx].classList.add("selected");
    items[selectedIdx].scrollIntoView({ block: "nearest" });
  }

  function openSearch(prefill) {
    closeDrawer();
    searchBackdrop.classList.add("open");
    if (typeof prefill === "string") searchInput.value = prefill;
    renderSearchResults(searchInput.value);
    setTimeout(function () {
      searchInput.focus();
      searchInput.select();
    }, 10);
  }

  function closeSearch() {
    searchBackdrop.classList.remove("open");
  }

  window.openSiteSearch = openSearch;

  searchTrigger.addEventListener("click", function () {
    openSearch();
  });

  searchBackdrop.addEventListener("click", function (e) {
    if (e.target === searchBackdrop) closeSearch();
  });

  searchInput.addEventListener("input", function () {
    renderSearchResults(searchInput.value);
  });

  searchInput.addEventListener("keydown", function (e) {
    if (e.key === "ArrowDown") {
      e.preventDefault();
      updateSelected(selectedIdx + 1);
    } else if (e.key === "ArrowUp") {
      e.preventDefault();
      updateSelected(selectedIdx - 1);
    } else if (e.key === "Enter") {
      var active = searchResultsEl.querySelector(".site-search-item.selected");
      if (active) {
        e.preventDefault();
        window.location.href = active.getAttribute("href");
      }
    }
  });

  document.addEventListener("keydown", function (e) {
    if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k") {
      e.preventDefault();
      if (searchBackdrop.classList.contains("open")) closeSearch();
      else openSearch();
    } else if (e.key === "Escape") {
      if (searchBackdrop.classList.contains("open")) closeSearch();
      if (drawer.classList.contains("open")) closeDrawer();
    }
  });

  // -------------------------------------------------------------------------
  // 4. Navegación inferior Anterior / Índice / Siguiente
  // -------------------------------------------------------------------------
  if (currentPage && !document.querySelector(".topic-nav")) {
    var prevPage = currentPage.prev ? pagesById[currentPage.prev] : null;
    var nextPage = currentPage.next ? pagesById[currentPage.next] : null;

    var pager = document.createElement("nav");
    pager.className = "site-pager";
    pager.setAttribute("aria-label", "Navegación entre temas");

    var prevHtml = prevPage
      ? '<a class="site-pager-card is-prev" href="' +
        escapeHtml(resolveUrl(prevPage.path)) +
        '">' +
        '<span class="site-pager-dir">&larr; Anterior</span>' +
        '<span class="site-pager-title">' +
        escapeHtml(prevPage.shortTitle || prevPage.title) +
        "</span></a>"
      : '<div class="site-pager-spacer"></div>';

    var homeHtml =
      '<a class="site-pager-card is-home" href="' +
      escapeHtml(resolveUrl("index.html")) +
      '">&uarr; Índice general</a>';

    var nextHtml = nextPage
      ? '<a class="site-pager-card is-next" href="' +
        escapeHtml(resolveUrl(nextPage.path)) +
        '">' +
        '<span class="site-pager-dir">Siguiente &rarr;</span>' +
        '<span class="site-pager-title">' +
        escapeHtml(nextPage.shortTitle || nextPage.title) +
        "</span></a>"
      : '<div class="site-pager-spacer"></div>';

    pager.innerHTML = prevHtml + homeHtml + nextHtml;

    var footer = document.querySelector(".container > footer") || document.querySelector("footer");
    if (footer && footer.parentNode) {
      footer.parentNode.insertBefore(pager, footer);
    }
  }

  // -------------------------------------------------------------------------
  // 5. Botón flotante Volver arriba + barra de progreso de lectura
  // -------------------------------------------------------------------------
  var backTop = document.createElement("button");
  backTop.type = "button";
  backTop.className = "site-back-top";
  backTop.setAttribute("aria-label", "Volver al inicio de la página");
  backTop.setAttribute("title", "Volver arriba");
  backTop.innerHTML =
    '<svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="m18 15-6-6-6 6"/></svg>';
  document.body.appendChild(backTop);

  backTop.addEventListener("click", function () {
    window.scrollTo({ top: 0, behavior: "smooth" });
  });

  var progressBar = document.getElementById("siteProgressBar");
  function onScroll() {
    var scrollTop = window.scrollY || document.documentElement.scrollTop || 0;
    var docHeight =
      document.documentElement.scrollHeight - document.documentElement.clientHeight;
    var pct = docHeight > 0 ? Math.min(100, Math.max(0, (scrollTop / docHeight) * 100)) : 0;
    if (progressBar) progressBar.style.width = pct.toFixed(1) + "%";
    if (scrollTop > 380) backTop.classList.add("visible");
    else backTop.classList.remove("visible");
  }

  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();
})();
