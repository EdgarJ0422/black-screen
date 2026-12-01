"use strict";
(function () {
  const hint = document.getElementById("hint");
  const installed = ["fullscreen", "standalone"].some(
    (m) => matchMedia("(display-mode: " + m + ")").matches) || navigator.standalone === true;

  const GRACE_MS = 500;      // Ignore the rest of the gesture that turned the screen black.
  const DOUBLE_TAP_MS = 400;
  const HINT_MS = 2500;

  let black = false, startedAt = 0, lastTap = 0, lock = null, hintTimer = 0;

  async function keepAwake() {
    if (!("wakeLock" in navigator) || lock || document.visibilityState !== "visible") return;
    try {
      const next = await navigator.wakeLock.request("screen");
      if (!black || lock) { next.release(); return; }
      lock = next;
      next.addEventListener("release", () => { if (lock === next) lock = null; });
    } catch (e) { /* Refused, for example by battery saver. The screen still goes black. */ }
  }

  function start(fullscreen) {
    black = true;
    startedAt = performance.now();
    lastTap = 0;
    document.body.classList.add("black");
    hint.textContent = "Esc or double-click to exit";
    hint.classList.remove("off");
    clearTimeout(hintTimer);
    hintTimer = setTimeout(() => hint.classList.add("off"), HINT_MS);
    const root = document.documentElement;
    if (fullscreen && root.requestFullscreen && !document.fullscreenElement) {
      root.requestFullscreen({ navigationUI: "hide" }).catch(() => {});
    }
    keepAwake();
  }

  function stop() {
    if (!black) return;
    black = false;
    clearTimeout(hintTimer);
    document.body.classList.remove("black");
    hint.textContent = "Click or tap to go black";
    hint.classList.remove("off");
    if (lock) { lock.release(); lock = null; }
    if (document.fullscreenElement) document.exitFullscreen().catch(() => {});
    if (installed) window.close(); // Works for installed desktop apps; ignored elsewhere.
  }

  addEventListener("click", () => {
    const now = performance.now();
    if (!black) { start(true); return; }
    if (now - startedAt < GRACE_MS) return;
    if (lastTap && now - lastTap < DOUBLE_TAP_MS) stop();
    else lastTap = now;
  });

  addEventListener("keydown", (e) => {
    if (e.key === "Escape") stop();
    else if (!black && (e.key === "Enter" || e.key === " ")) start(true);
  });

  document.addEventListener("fullscreenchange", () => { if (!document.fullscreenElement) stop(); });
  document.addEventListener("visibilitychange", () => { if (black) keepAwake(); });
  addEventListener("contextmenu", (e) => e.preventDefault());

  if (installed) start(false);
  if ("serviceWorker" in navigator) navigator.serviceWorker.register("sw.js").catch(() => {});
})();
