/* ==========================================================================
   MediCore HIS — Core UI Shell & Interaction Helpers (ES6+)
   No tokens or clinical data stored in localStorage/sessionStorage.
   ========================================================================== */
(function () {
  "use strict";

  const MediCore = {
    init() {
      this.initIcons();
      this.initSidebar();
      this.initConfirmations();
      this.initDoubleSubmitGuard();
    },

    initIcons() {
      if (window.lucide && typeof window.lucide.createIcons === "function") {
        window.lucide.createIcons();
      }
    },

    initSidebar() {
      const toggle = document.getElementById("mcSidebarToggle");
      const sidebar = document.getElementById("mcSidebar");
      const backdrop = document.getElementById("mcSidebarBackdrop");
      if (!toggle || !sidebar) return;

      const isMobile = () => window.innerWidth < 1024;

      const closeMobile = () => {
        sidebar.classList.remove("is-mobile-open");
        if (backdrop) backdrop.classList.remove("is-open");
        toggle.setAttribute("aria-expanded", "false");
      };

      toggle.addEventListener("click", () => {
        if (isMobile()) {
          const open = sidebar.classList.toggle("is-mobile-open");
          if (backdrop) backdrop.classList.toggle("is-open", open);
          toggle.setAttribute("aria-expanded", open ? "true" : "false");
        } else {
          const collapsed = sidebar.classList.toggle("is-collapsed");
          toggle.setAttribute("aria-expanded", collapsed ? "false" : "true");
        }
      });

      if (backdrop) {
        backdrop.addEventListener("click", closeMobile);
      }

      window.addEventListener("resize", () => {
        if (!isMobile()) closeMobile();
      });
    },

    initConfirmations() {
      document.addEventListener("click", (ev) => {
        const el = ev.target.closest("[data-mc-confirm]");
        if (!el) return;
        const message = el.getAttribute("data-mc-confirm");
        if (message && !window.confirm(message)) {
          ev.preventDefault();
          ev.stopPropagation();
        }
      });
    },

    initDoubleSubmitGuard() {
      document.addEventListener("submit", (ev) => {
        const form = ev.target;
        if (!form || form.dataset.mcSubmitting === "true") return;
        const submitter = ev.submitter;
        if (submitter && submitter.hasAttribute("data-mc-once")) {
          form.dataset.mcSubmitting = "true";
          window.setTimeout(() => {
            submitter.disabled = true;
            submitter.setAttribute("aria-busy", "true");
          }, 0);
        }
      });
    },

    toast(message, variant = "info") {
      let stack = document.getElementById("mcToastStack");
      if (!stack) {
        stack = document.createElement("div");
        stack.id = "mcToastStack";
        stack.className = "mc-toast-stack";
        stack.setAttribute("role", "status");
        stack.setAttribute("aria-live", "polite");
        document.body.appendChild(stack);
      }
      const item = document.createElement("div");
      item.className = `mc-toast is-${variant}`;
      item.textContent = message;
      stack.appendChild(item);
      window.setTimeout(() => item.remove(), 5000);
    },

    formatVnd(amount) {
      const value = Number(amount || 0);
      return new Intl.NumberFormat("vi-VN", {
        style: "currency",
        currency: "VND",
        maximumFractionDigits: 0
      }).format(value);
    }
  };

  window.MediCore = MediCore;
  document.addEventListener("DOMContentLoaded", () => MediCore.init());
})();
