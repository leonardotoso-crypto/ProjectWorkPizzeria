"use strict";

const $ = id => document.getElementById(id);
const pad = n => String(n).padStart(2, "0");
const euro = new Intl.NumberFormat("it-IT", { style: "currency", currency: "EUR" });
const money = n => euro.format(n);

const API_BASE = "/api/v1";

async function api(path, options = {}) {
    const res = await fetch(`${API_BASE}${path}`, {
        headers: { "Content-Type": "application/json" },
        ...options,
        body: options.body ? JSON.stringify(options.body) : undefined
    });
    if (!res.ok) {
        const errorText = await res.text();
        throw new Error(`Errore API ${res.status}: ${errorText}`);
    }
    return res.status === 204 ? null : res.json();
}

// --- COSTANTI E CONFIGURAZIONI ---
const limit = 15;

const PIZZA_FILTERS = [
  { label: "Classiche", value: "Classica" },
  { label: "Rosse", value: "Rossa" },
  { label: "Bianche", value: "Bianca" }
];

const BEVANDA_FILTERS = [
  { label: "Analcoliche", value: "NonAlcolica" },
  { label: "Alcoliche", value: "Alcolica" },
  { label: "Calde", value: "Calda" }
];

const INGREDIENT_TYPES = [
  { label: "Latticini", value: "Latticino" },
  { label: "Verdure", value: "Verdura" },
  { label: "Carni", value: "Carne" }
];

const STATO_ORDINE = {
  Aperto: 0,
  Completato: 1,
  Annullato: 2,
  Pagato: 3
};

const TIPO_MODIFICA = {
  Aggiunta: "Aggiunta",
  Rimozione: "Rimozione"
};

// --- STATO DELL'APPLICAZIONE ---
let tables = [];
let roomTimer = null;
let activeTable = null;
let covers = 0;

const productsById = new Map();
let visibleProducts = [];
let category = "Pizza";
let filter = "Classica";
let pendingArticoliIds = [];

let order = null;
let editIndex = -1;

let modMode = "aggiunte";
let modType = INGREDIENT_TYPES[0].value;
let modList = [];
let draftAggiunte = [];
let draftRimozioni = [];

let tickets = [];
let selectedTicket = null;
let kitchenTimer = null;

// --- HELPER RIGHE ORDINE ---
function itemExtra(item) {
  return item.aggiunte.reduce((sum, a) => sum + a.costo_Aggiunta, 0);
}

function note(item) {
  const parts = [
    ...(item.note ? [item.note] : []),
    ...item.aggiunte.map(a => `+ ${a.nome}`),
    ...item.rimozioni.map(r => `- ${r.nome.toLowerCase()}`)
  ];
  return parts.length ? parts.join(", ") : "Nessuna modifica";
}

function mapOrdineDtoToState(dto, tableId) {
    return {
        id: dto.id,
        tableId,
        tableNumero: dto.tavolo,
        covers: dto.ospiti,
        totaleDb: dto.totale,
        items: (dto.articoli || []).map(r => {
            const mods = r.aggiunteERimozioni || [];
            return {
                rigaId: r.id,
                productId: r.idArticolo,
                nome: r.nomeArticolo,
                tipoArticolo: r.tipoArticolo,
                prezzoBase: r.prezzo,
                stato: r.stato,
                note: r.nota || "",
                aggiunte: mods
                    .filter(x => x.tipo === TIPO_MODIFICA.Aggiunta)
                    .map(x => ({ id: x.id, nome: x.name, costo_Aggiunta: x.prezzo })),
                rimozioni: mods
                    .filter(x => x.tipo !== TIPO_MODIFICA.Aggiunta)
                    .map(x => ({ id: x.id, nome: x.name }))
            };
        })
    };
}

async function refreshCurrentOrder() {
  if (!activeTable) return;
  const dto = await api(`/tavoli/${activeTable.id}/ordine`);
  order = mapOrdineDtoToState(dto, activeTable.id);
  renderOrder();
}

// --- NAVIGAZIONE SCHERMATE ---
function show(id) {
  document.querySelectorAll(".screen").forEach(s => { s.hidden = s.id !== id; });

  if (id === "sala") {
    loadTables();
    startRoomPolling();
  } else {
    stopRoomPolling();
  }

  if (id === "comanda") {
    renderOrder();
  }

  if (id === "cucina") {
    loadKitchen();
    startKitchenPolling();
  } else {
    stopKitchenPolling();
  }

  const screen = $(id);
  (screen.querySelector("h1") || screen.querySelector("button"))?.focus();
  window.scrollTo(0, 0);
}

// --- 1. SALA & TAVOLI ---
const isOccupied = t => t.stato?.toLowerCase() === "occupato";

async function loadTables() {
  try {
    tables = await api("/tavoli");
    renderRoom();
  } catch (err) {
    console.error("Errore caricamento tavoli:", err);
  }
}

function renderRoom() {
  const totalTables = tables.length;
  const totalSeats = tables.reduce((sum, t) => sum + t.posti, 0);
  const occupiedCount = tables.filter(isOccupied).length;
  const seatedCount = tables.reduce((sum, t) => sum + t.ospiti, 0);

  $("stats").innerHTML = `
    <div class="stat available">Available<strong>${pad(totalTables - occupiedCount)}</strong><small>of ${totalTables} tables</small></div>
    <div class="stat occupied">Occupied<strong>${pad(occupiedCount)}</strong><small>of ${totalTables} tables</small></div>
    <div class="stat">Guests seated<strong>${pad(seatedCount)}</strong><small>of ${totalSeats} seats</small></div>`;

  $("tables").innerHTML = tables.map(t => {
    const busy = isOccupied(t);
    const label = pad(t.numero);
    return `
      <button class="table ${busy ? "occupied" : ""}" data-table-id="${t.id}"
              aria-label="Tavolo ${label}, ${busy ? `${t.ospiti} ospiti` : `${t.posti} posti disponibili`}">
        ${t.posti === 4 ? '<span class="seat" aria-hidden="true"></span>' : ""}
        <strong>${label}</strong><small>${busy ? `${t.ospiti} guests` : `${t.posti} seats`}</small>
      </button>`;
  }).join("");
}

function startRoomPolling() {
  stopRoomPolling();
  roomTimer = setInterval(() => {
    if (!$("sala").hidden) loadTables();
  }, 10000);
}

function stopRoomPolling() {
  if (roomTimer) {
    clearInterval(roomTimer);
    roomTimer = null;
  }
}

// --- 2. COPERTI & CREAZIONE ORDINE ---
function renderCovers() {
  $("cover-table").textContent = pad(activeTable.numero);
  $("cover-count").textContent = covers;
  $("less").disabled = covers <= 1;
  $("more").disabled = covers >= activeTable.posti;
}

$("less").onclick = () => { if (covers > 1) covers--; renderCovers(); };
$("more").onclick = () => { if (covers < activeTable.posti) covers++; renderCovers(); };

async function ensureOrderCreated() {
  if (order.id) return order.id;
  const ordineId = await api(`/tavoli/${activeTable.id}/ordini`, {
    method: "POST",
    body: { numOspiti: order.covers }
  });
  order.id = ordineId;
  return ordineId;
}

$("confirm").onclick = async () => {
    $("confirm").disabled = true;
    try {
        order = {
            id: null,
            tableId: activeTable.id,
            tableNumero: activeTable.numero,
            covers,
            items: []
        };
        await ensureOrderCreated();
        $("coperti").close();
        show("comanda");
    } catch (err) {
        console.error(err);
        alert(`Impossibile aprire il tavolo: ${err.message}`);
    } finally {
        $("confirm").disabled = false;
    }
};

// --- 3. RIEPILOGO ORDINE ---
function renderOrder() {
  if (!order) return;
  const { tableNumero, covers, items } = order;

  $("table-info").innerHTML = `<span class="pill">Tavolo <strong>${pad(tableNumero)}</strong></span> · ${covers} coperti`;
  $("line-count").textContent = items.length === 1 ? "1 riga" : `${items.length} righe`;

  const totale = items.reduce((sum, item) => {
    const p = productsById.get(item.productId);
    const basePrice = p ? p.prezzo : (item.prezzoBase || 0);
    return sum + basePrice + itemExtra(item);
  }, 0);

  $("total").textContent = money(totale);
  $("send").disabled = items.length === 0;

  $("order-items").innerHTML = items.length ? items.map((item, i) => {
    const p = productsById.get(item.productId);
    const nome = p ? p.nome : (item.nome || "Prodotto");
    const basePrice = p ? p.prezzo : (item.prezzoBase || 0);
    return `<div class="row">
      <span class="muted">${pad(i + 1)}</span>
      <div class="copy"><strong>${nome}</strong><small>${note(item)}</small></div>
      <strong>${money(basePrice + itemExtra(item))}</strong>
      <button data-edit="${i}" aria-label="Modifica ${nome}, riga ${i + 1}">+</button>
      <button data-delete-riga="${item.rigaId}" aria-label="Elimina ${nome}, riga ${i + 1}">🗑️</button>
    </div>`;
  }).join("") : `<div class="empty">
    <h2>Il tavolo è pronto.</h2>
    <p class="muted">Aggiungi le pizze e le bibite dai pulsanti qui sotto.</p>
    <p class="muted">Ogni prodotto verrà mostrato su una riga separata.</p>
  </div>`;
}

async function changeOrderStatus(ordineId, newStato) {
  return api(`/ordini/${ordineId}/stato`, {
    method: "PUT",
    body: { newStato }
  });
}

$("pay-order").onclick = async () => {
  if (!order?.id ) return;
  try {
    await changeOrderStatus(order.id, STATO_ORDINE.Pagato);
    order = null;
    show("sala");
  } catch (err) {
    alert("Errore durante il salvataggio del pagamento.");
  }
};

$("cancel-order").onclick = async () => {
  if (!order?.id) return;
  try {
    await changeOrderStatus(order.id, STATO_ORDINE.Annullato);
    order = null;
    show("sala");
  } catch (err) {
    alert("Errore durante l'annullamento dell'ordine.");
  }
};

$("send").onclick = async () => {
    if (!order?.id || !order?.items.length) return;

    $("send").disabled = true;
    try {
        await api(`/ordini/${order.id}/pronto-per-cucina`, {
            method: "PUT"
        });
        order = null;
        show("sala");
    } catch (err) {
        console.error(err);
        alert(`Errore durante l'invio della comanda in cucina: ${err.message}`);
    } finally {
        $("send").disabled = false;
    }
};

// --- 4. MENU PRODOTTI (AddRigheOrdine) ---
function filterChips(items, selectedValue) {
  return items.map(item =>
    `<button data-filter="${item.value}" aria-pressed="${item.value === selectedValue}">${item.label}</button>`
  ).join("");
}

async function loadMenu() {
  $("products").innerHTML = '<p class="muted">Caricamento...</p>';
  const endpoint = category === "Pizza"
    ? `/articoli/pizze?sottotipo=${encodeURIComponent(filter)}`
    : `/articoli/bevande?sottotipo=${encodeURIComponent(filter)}`;

  try {
    const list = await api(endpoint);
    list.forEach(a => productsById.set(a.id, { ...a, cat: category }));
    visibleProducts = list;
    renderMenu();
  } catch (err) {
    console.error("Errore caricamento articoli:", err);
    $("products").innerHTML = '<p class="muted">Errore nel caricamento del menu.</p>';
  }
}

function renderMenu() {
  const totalSelected = order.items.length + pendingArticoliIds.length;

  $("menu-cats").innerHTML = ["Pizza", "Bevande"].map(c =>
    `<button data-cat="${c}" aria-pressed="${c === category}">${c}</button>`
  ).join("");

  $("menu-filters").innerHTML = category === "Pizza"
    ? filterChips(PIZZA_FILTERS, filter)
    : filterChips(BEVANDA_FILTERS, filter);

  $("menu-count").textContent = totalSelected >= limit
    ? "Riepilogo pieno: conferma l'ordine."
    : `${totalSelected} / ${limit} prodotti (${pendingArticoliIds.length} nuovi)`;

  $("products").innerHTML = visibleProducts.map(p => {
    const countInPending = pendingArticoliIds.filter(id => id === p.id).length;
    return `
      <div class="row">
        <div class="copy">
          <strong>${p.nome}</strong>
          ${countInPending ? `<small>+${countInPending} selezionati</small>` : ""}
        </div>
        <span>${money(p.prezzo)}</span>
        <button data-add-id="${p.id}" aria-label="Aggiungi ${p.nome}"
          ${totalSelected >= limit ? "disabled" : ""}>+</button>
      </div>`;
  }).join("") || '<p class="muted">Nessun prodotto in questa categoria.</p>';
}

$("open-menu").onclick = async () => {
  try {
    await ensureOrderCreated();
    pendingArticoliIds = [];
    category = "Pizza";
    filter = "Classica";
    renderMenu();
    $("menu").showModal();
    await loadMenu();
  } catch (err) {
    alert("Errore nell'apertura dell'ordine.");
  }
};

$("confirm-menu").onclick = async () => {
    $("confirm-menu").disabled = true;
    try {
        if (pendingArticoliIds.length > 0) {
            await api(`/ordini/${order.id}/righe`, {
                method: "POST",
                body: { ArticoliId: pendingArticoliIds }
            });
            pendingArticoliIds = [];
            await refreshCurrentOrder();
        }
        $("menu").close();
    } catch (err) {
        console.error(err);
        alert(`Errore durante l'aggiunta dei prodotti all'ordine: ${err.message}`);
    } finally {
        $("confirm-menu").disabled = false;
    }
};

// --- 5. MODIFICHE PRODOTTO (AddRigaOrdineChange) ---
async function loadModifiers() {
  const item = order.items[editIndex];
  $("mod-list").innerHTML = '<p class="muted">Caricamento...</p>';

  const endpoint = modMode === "aggiunte"
    ? `/ingredienti/aggiuntivi?tipo=${encodeURIComponent(modType)}`
    : `/articoli/${item.productId}/ingredienti/da-rimuovere?tipo=${encodeURIComponent(modType)}`;

  try {
    modList = await api(endpoint);
    renderModifiers();
  } catch (err) {
    console.error("Errore caricamento ingredienti:", err);
    $("mod-list").innerHTML = '<p class="muted">Nessun ingrediente disponibile.</p>';
  }
}

function renderModifiers() {
  const tags = [
    ...draftAggiunte.map(a => `<button type="button" class="mod-tag" data-unpick-add="${a.id}">+ ${a.nome} ×</button>`),
    ...draftRimozioni.map(r => `<button type="button" class="mod-tag" data-unpick-rem="${r.id}">Senza ${r.nome.toLowerCase()} ×</button>`)
  ];
  $("mod-summary").innerHTML = tags.join("");

  $("mod-modes").innerHTML = [
    { label: "Aggiunte", value: "aggiunte" },
    { label: "Da rimuovere", value: "rimuovere" }
  ].map(m => `<button type="button" data-mod-mode="${m.value}" aria-pressed="${m.value === modMode}">${m.label}</button>`).join("");

  $("mod-types").innerHTML = INGREDIENT_TYPES.map(t =>
    `<button type="button" data-mod-type="${t.value}" aria-pressed="${t.value === modType}">${t.label}</button>`
  ).join("");

    $("mod-list").innerHTML = modList.map(ing => {
        const isSelected = modMode === "aggiunte"
            ? draftAggiunte.some(a => a.id === ing.id)
            : draftRimozioni.some(r => r.id === ing.id);
        const label = modMode === "aggiunte" ? ing.nome : ing.name;

        return `
      <div class="row">
        <div class="copy"><strong>${label}</strong></div>
        ${modMode === "aggiunte" ? `<span>${money(ing.prezzo)}</span>` : ""}
        <button type="button" data-toggle-ing="${ing.id}" aria-pressed="${isSelected}">
          ${isSelected ? "✓" : "+"}
        </button>
      </div>`;
    }).join("") || '<p class="muted">Nessun ingrediente in questa categoria.</p>';
}

async function openEdit(i) {
    editIndex = i;
    const item = order.items[i];
    const p = productsById.get(item.productId);
    $("mod-title").textContent = p ? p.nome : (item.nome || "Prodotto");
    $("mod-note").value = item.note || "";

    console.log("DEBUG openEdit -> item:", item, "p:", p);

    const isBevanda = item.tipoArticolo === "Bevanda"
        || item.tipoArticolo === 1
        || p?.cat === "Bevande";

    $("mod-summary").hidden = isBevanda;
    $("mod-modes").hidden = isBevanda;
    $("mod-types").hidden = isBevanda;
    $("mod-list").hidden = isBevanda;

    if (isBevanda) {
        draftAggiunte = [];
        draftRimozioni = [];
        $("modifiche").showModal();
        return;
    }

    draftAggiunte = [...item.aggiunte];
    draftRimozioni = [...item.rimozioni];
    modMode = "aggiunte";
    modType = INGREDIENT_TYPES[0].value;

    renderModifiers();
    $("modifiche").showModal();
    await loadModifiers();
}

$("save").onclick = async () => {
  const item = order.items[editIndex];
  if (!item?.rigaId) return;

  $("save").disabled = true;
  try {
    const notaLibera = $("mod-note").value.trim();
    const modifiche = [
      ...draftAggiunte.map(a => ({ id: a.id, tipo: TIPO_MODIFICA.Aggiunta })),
      ...draftRimozioni.map(r => ({ id: r.id, tipo: TIPO_MODIFICA.Rimozione }))
    ];

    await api(`/righe-ordine/${item.rigaId}`, {
      method: "PUT",
      body: {
        nota: notaLibera || null,
        modifiche
      }
    });

    await refreshCurrentOrder();
    $("modifiche").close();
    $("order-items").querySelector(`[data-edit="${editIndex}"]`)?.focus();
  } catch (err) {
    alert("Errore durante il salvataggio delle modifiche.");
  } finally {
    $("save").disabled = false;
  }
};

// --- 6. CUCINA ---
async function loadKitchen() {
  try {
    tickets = await api("/ordini/cucina");
    renderKitchen();
  } catch (err) {
    console.error("Errore caricamento cucina:", err);
  }
}

function formatKitchenModifiers(mods = []) {
    if (!mods.length) return "";
    return mods.map(m =>
        m.tipo !== TIPO_MODIFICA.Aggiunta
            ? `Senza ${m.name.toLowerCase()}`
            : `+ ${m.name}`
    ).join(", ");
}

function renderKitchen() {
    $("pending").textContent = `${tickets.length} in attesa`;
    $("tickets").innerHTML = tickets.map(t => `
    <article class="ticket ${selectedTicket === t.id ? "selected" : ""}">
      <button data-ticket="${t.id}" aria-pressed="${selectedTicket === t.id}">
        Tavolo ${pad(t.tavolo)}${selectedTicket === t.id ? " · Selezionato" : ""}
        <small>Ordine #${t.id} · Inviato alla cucina</small>
      </button>
      <ul>${(t.articoli || []).map(r => {
        const modsText = formatKitchenModifiers(r.aggiunteERimozioni);
        const fullNote = [r.nota, modsText].filter(Boolean).join(", ") || "Nessuna modifica";
        return `<li>
          <strong>${r.nomeArticolo}</strong>
          <small>${fullNote}</small>
        </li>`;
    }).join("")}</ul>
      <div class="actions">
        <button class="green" data-complete="${t.id}">Completato</button>
        <button class="primary" data-cancel="${t.id}">Annullato</button>
      </div>
    </article>`).join("") || `<div class="empty">
      <h2>Nessun ordine in attesa</h2>
      <p class="muted">Le comande inviate dalla sala compariranno qui.</p>
    </div>`;
}

function startKitchenPolling() {
  stopKitchenPolling();
  kitchenTimer = setInterval(() => {
    if (!$("cucina").hidden) loadKitchen();
  }, 10000);
}

function stopKitchenPolling() {
  if (kitchenTimer) {
    clearInterval(kitchenTimer);
    kitchenTimer = null;
  }
}

// --- LISTENER GLOBALE CLICK ---
document.addEventListener("click", async event => {
  const button = event.target.closest("button");
  if (!button || button.disabled) return;
  const d = button.dataset;

  if (d.go) return show(d.go);

  if ("close" in d) {
    const dialog = button.closest("dialog");
    if (dialog.id === "menu") pendingArticoliIds = [];
    dialog.close();
    return;
  }

    if (d.tableId) {
        activeTable = tables.find(t => t.id === Number(d.tableId));
        if (!activeTable) return;

        if (isOccupied(activeTable)) {
            try {
                await refreshCurrentOrder();
                show("comanda");
            } catch (err) {
                alert("Impossibile recuperare l'ordine del tavolo.");
            }
        } else {
            covers = activeTable.posti;
            renderCovers();
            $("coperti").showModal();
        }
        return;
    }

  if (d.edit !== undefined) return openEdit(Number(d.edit));

  if (d.deleteRiga !== undefined) {
    const rigaId = Number(d.deleteRiga);
    if (!rigaId) return;
    try {
      await api(`/righe-ordine/${rigaId}`, { method: "DELETE" });
      await refreshCurrentOrder();
    } catch (err) {
      alert("Impossibile eliminare la riga (potrebbe essere già completata).");
    }
    return;
  }

  if (d.cat || d.filter) {
    if (d.cat) {
      category = d.cat;
      filter = category === "Pizza" ? "Classica" : "NonAlcolica";
    }
    if (d.filter) {
      filter = d.filter;
    }
    renderMenu();
    await loadMenu();
    const attr = d.cat ? "cat" : "filter";
    $("menu").querySelector(`[data-${attr}="${d[attr]}"]`)?.focus();
    return;
  }

  if (d.addId !== undefined) {
    if (order.items.length + pendingArticoliIds.length < limit) {
      pendingArticoliIds.push(Number(d.addId));
    }
    renderMenu();
    const target = $("products").querySelector(`[data-add-id="${d.addId}"]:not(:disabled)`);
    (target || $("confirm-menu"))?.focus();
    return;
  }

  if (d.modMode) {
    modMode = d.modMode;
    renderModifiers();
    await loadModifiers();
    return;
  }
  if (d.modType) {
    modType = d.modType;
    renderModifiers();
    await loadModifiers();
    return;
  }
    if (d.toggleIng !== undefined) {
        const id = Number(d.toggleIng);
        const ing = modList.find(x => x.id === id);
        if (!ing) return;

        if (modMode === "aggiunte") {
            const exists = draftAggiunte.some(a => a.id === id);
            draftAggiunte = exists
                ? draftAggiunte.filter(a => a.id !== id)
                : [...draftAggiunte, { id: ing.id, nome: ing.nome, costo_Aggiunta: ing.prezzo }];
        } else {
            const exists = draftRimozioni.some(r => r.id === id);
            draftRimozioni = exists
                ? draftRimozioni.filter(r => r.id !== id)
                : [...draftRimozioni, { id: ing.id, nome: ing.name }];
        }
        renderModifiers();
        return;
    }
  if (d.unpickAdd !== undefined) {
    draftAggiunte = draftAggiunte.filter(a => a.id !== Number(d.unpickAdd));
    renderModifiers();
    return;
  }
  if (d.unpickRem !== undefined) {
    draftRimozioni = draftRimozioni.filter(r => r.id !== Number(d.unpickRem));
    renderModifiers();
    return;
  }

  if (d.ticket) {
    selectedTicket = Number(d.ticket);
    renderKitchen();
    $("tickets").querySelector(`[data-ticket="${d.ticket}"]`)?.focus();
    return;
  }
  if (d.complete || d.cancel) {
    const id = Number(d.complete || d.cancel);
    const newStato = d.complete ? STATO_ORDINE.Completato : STATO_ORDINE.Annullato;
    try {
      await changeOrderStatus(id, newStato);
      if (selectedTicket === id) selectedTicket = null;
      await loadKitchen();
      ($("tickets").querySelector("button") || $("cucina").querySelector("h1")).focus();
    } catch (err) {
      alert("Errore nell'aggiornamento dello stato dell'ordine.");
    }
  }
});