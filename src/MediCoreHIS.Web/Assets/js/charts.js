/* ==========================================================================
   MediCore HIS — Chart.js Carbon Helpers
   IBM Blue primary + Charcoal/Gray neutral series + Semantic status colors.
   ========================================================================== */
(function () {
  "use strict";

  const CARBON_PALETTE = [
    "#0f62fe",
    "#161616",
    "#525252",
    "#24a148",
    "#f1c21b",
    "#da1e28",
    "#0043ce",
    "#8c8c8c"
  ];

  window.MediCoreCharts = {
    palette: CARBON_PALETTE,

    renderBarChart(canvasId, labels, values, datasetLabel) {
      const el = document.getElementById(canvasId);
      if (!el || !window.Chart) return null;
      return new window.Chart(el, {
        type: "bar",
        data: {
          labels: labels,
          datasets: [{
            label: datasetLabel,
            data: values,
            backgroundColor: "#0f62fe",
            borderRadius: 0,
            maxBarThickness: 36
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          plugins: {
            legend: { display: false }
          },
          scales: {
            x: {
              grid: { display: false },
              ticks: { color: "#525252", font: { family: "IBM Plex Sans", size: 12 } }
            },
            y: {
              beginAtZero: true,
              grid: { color: "#e0e0e0" },
              ticks: { color: "#525252", font: { family: "IBM Plex Sans", size: 12 } }
            }
          }
        }
      });
    },

    renderDoughnutChart(canvasId, labels, values) {
      const el = document.getElementById(canvasId);
      if (!el || !window.Chart) return null;
      return new window.Chart(el, {
        type: "doughnut",
        data: {
          labels: labels,
          datasets: [{
            data: values,
            backgroundColor: CARBON_PALETTE,
            borderWidth: 1,
            borderColor: "#ffffff"
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          cutout: "62%",
          plugins: {
            legend: {
              position: "bottom",
              labels: {
                boxWidth: 12,
                color: "#161616",
                font: { family: "IBM Plex Sans", size: 12 }
              }
            }
          }
        }
      });
    }
  };
})();
