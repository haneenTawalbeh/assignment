// TruckTrack Shared Vanilla JavaScript (NO jQuery)

function showToast(message, variant = "dark") {
  const toastEl = document.getElementById("ttToast");
  const bodyEl = document.getElementById("ttToastBody");
  if (!toastEl || !bodyEl) return;
  toastEl.className = `toast align-items-center text-bg-${variant} border-0`;
  bodyEl.textContent = message;
  const instance = bootstrap.Toast.getOrCreateInstance(toastEl);
  instance.show();
}

function handleDemoLogin(event) {
  event.preventDefault();
  const roleSelect = document.getElementById("loginRole");
  const role = roleSelect ? roleSelect.value : "admin";
  localStorage.setItem("tt_role", role);
  const targets = {
    admin: "../admin/users.html",
    dispatcher: "../dispatcher/dashboard.html",
    driver: "../driver/my-trips.html"
  };
  window.location.href = targets[role] || "../public/index.html";
}

function markOneRead(btn) {
  const row = btn.closest("li");
  if (row) row.classList.add("text-muted", "bg-light");
  btn.disabled = true;
  const badge = document.getElementById("notifBadge");
  if (badge) {
    const val = Math.max(0, (parseInt(badge.textContent, 10) || 0) - 1);
    badge.textContent = String(val);
  }
  showToast("Notification marked as read.", "success");
}

function markAllRead() {
  document.querySelectorAll("#notifList li").forEach(li => li.classList.add("text-muted", "bg-light"));
  document.querySelectorAll("#notifList button").forEach(b => b.disabled = true);
  const badge = document.getElementById("notifBadge");
  if (badge) badge.textContent = "0";
  showToast("All notifications marked as read.", "success");
}

let gpsActive = false;
function toggleDriverGps() {
  gpsActive = !gpsActive;
  const el = document.getElementById("gpsStatusBadge");
  if (el) {
    el.textContent = gpsActive ? "GPS Sharing: Active (every 10s)" : "GPS Sharing: Off";
    el.className = gpsActive ? "badge bg-success" : "badge bg-secondary";
  }
  showToast(
    gpsActive
      ? "Browser Geolocation active: sending coordinates every 10s."
      : "GPS sharing stopped.",
    gpsActive ? "success" : "secondary"
  );
}
