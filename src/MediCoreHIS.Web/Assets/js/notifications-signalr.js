/* ==========================================================================
   MediCore HIS — Notification Center & Best-Effort SignalR Client
   Backend hub: /hubs/notifications (emits metadata-only "notificationAvailable")
   Always reconciles unread count via server-side polling endpoint.
   ========================================================================== */
(function () {
  "use strict";

  const MediCoreNotifications = {
    connection: null,

    init(config) {
      if (!config || !config.enabled) return;
      this.pollUnreadCount(config.unreadCountUrl);

      if (config.hubUrl && window.signalR && config.accessTokenProviderUrl) {
        this.connectSignalR(config);
      }

      // Best-effort periodic reconciliation every 60s
      window.setInterval(() => this.pollUnreadCount(config.unreadCountUrl), 60000);
    },

    async pollUnreadCount(url) {
      if (!url) return;
      try {
        const res = await fetch(url, { credentials: "same-origin" });
        if (!res.ok) return;
        const data = await res.json();
        this.updateBadge(data.count || 0);
      } catch (_) {
        // Silent network fallback; user can refresh Notification Center page directly
      }
    },

    async connectSignalR(config) {
      try {
        const connection = new window.signalR.HubConnectionBuilder()
          .withUrl(config.hubUrl, {
            accessTokenFactory: async () => {
              const r = await fetch(config.accessTokenProviderUrl, { credentials: "same-origin" });
              if (!r.ok) return "";
              const payload = await r.json();
              return payload.token || "";
            }
          })
          .withAutomaticReconnect()
          .build();

        connection.on("notificationAvailable", (meta) => {
          this.pollUnreadCount(config.unreadCountUrl);
          if (window.MediCore && meta && meta.kind) {
            window.MediCore.toast("Có thông báo hệ thống mới (" + meta.kind + ").", "info");
          }
        });

        connection.onreconnected(() => this.pollUnreadCount(config.unreadCountUrl));
        await connection.start();
        this.connection = connection;
      } catch (_) {
        // Live push is best-effort per backend contract; polling continues.
      }
    },

    updateBadge(count) {
      const badge = document.getElementById("mcNotifBadge");
      if (!badge) return;
      if (count > 0) {
        badge.textContent = count > 99 ? "99+" : String(count);
        badge.style.display = "inline-block";
      } else {
        badge.textContent = "";
        badge.style.display = "none";
      }
    }
  };

  window.MediCoreNotifications = MediCoreNotifications;
})();
