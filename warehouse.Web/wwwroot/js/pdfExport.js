window.pdfExport = {

    /**
     * Generate a formatted PDF print window for a warehouse report.
     * @param {string} title - Arabic report title
     * @param {string} subtitle - Optional subtitle/filter info
     * @param {Array} columns - [{key, label}]
     * @param {Array} rows - Array of row objects
     * @param {Array} summaryItems - [{label, value, color}] shown at top
     * @param {string} colorHex - Accent color for header (e.g. '#6366f1')
     */
    print: function (title, subtitle, columns, rows, summaryItems, colorHex) {
        colorHex = colorHex || '#6366f1';

        var summaryHtml = '';
        if (summaryItems && summaryItems.length > 0) {
            summaryHtml = '<div class="summary-row">' +
                summaryItems.map(function (s) {
                    return '<div class="summary-card" style="border-top: 3px solid ' + (s.color || colorHex) + '">' +
                        '<div class="summary-value" style="color:' + (s.color || colorHex) + '">' + s.value + '</div>' +
                        '<div class="summary-label">' + s.label + '</div>' +
                        '</div>';
                }).join('') +
                '</div>';
        }

        var headerRow = columns.map(function (c) {
            return '<th>' + c.label + '</th>';
        }).join('');

        var bodyRows = '';
        if (!rows || rows.length === 0) {
            bodyRows = '<tr><td colspan="' + columns.length + '" style="text-align:center; padding:30px; color:#888;">لا توجد بيانات للعرض</td></tr>';
        } else {
            rows.forEach(function (row, idx) {
                var cells = columns.map(function (c) {
                    var val = row[c.key];
                    if (val === null || val === undefined) val = '—';
                    return '<td>' + val + '</td>';
                }).join('');
                bodyRows += '<tr class="' + (idx % 2 === 0 ? 'even' : 'odd') + '">' + cells + '</tr>';
            });
        }

        var now = new Date();
        var dateStr = now.toLocaleDateString('ar-SA', { year: 'numeric', month: 'long', day: 'numeric', weekday: 'long' });
        var timeStr = now.toLocaleTimeString('ar-SA', { hour: '2-digit', minute: '2-digit' });

        var html = `<!DOCTYPE html>
<html lang="ar" dir="rtl">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>${title}</title>
<link href="https://fonts.googleapis.com/css2?family=Cairo:wght@300;400;500;600;700;800&display=swap" rel="stylesheet">
<style>
  * { margin: 0; padding: 0; box-sizing: border-box; }
  
  body {
    font-family: 'Cairo', 'Segoe UI', Arial, sans-serif;
    direction: rtl;
    background: #fff;
    color: #1a1a2e;
    font-size: 12px;
  }

  .page-wrap {
    padding: 30px 32px;
    max-width: 1100px;
    margin: 0 auto;
  }

  /* ---- HEADER ---- */
  .report-header {
    background: linear-gradient(135deg, ${colorHex} 0%, ${colorHex}cc 100%);
    color: white;
    border-radius: 12px;
    padding: 22px 28px;
    margin-bottom: 20px;
    display: flex;
    align-items: center;
    gap: 18px;
    position: relative;
    overflow: hidden;
  }

  .report-header::before {
    content: '';
    position: absolute;
    top: -30px; left: -30px;
    width: 150px; height: 150px;
    border-radius: 50%;
    background: rgba(255,255,255,0.07);
  }

  .report-header::after {
    content: '';
    position: absolute;
    bottom: -40px; right: -20px;
    width: 180px; height: 180px;
    border-radius: 50%;
    background: rgba(255,255,255,0.05);
  }

  .header-logo {
    width: 52px; height: 52px;
    background: rgba(255,255,255,0.2);
    border-radius: 12px;
    display: flex; align-items: center; justify-content: center;
    flex-shrink: 0;
    font-size: 24px;
    z-index: 1;
  }

  .header-info { z-index: 1; flex: 1; }

  .header-title {
    font-size: 20px;
    font-weight: 800;
    line-height: 1.3;
  }

  .header-subtitle {
    font-size: 12px;
    opacity: 0.82;
    margin-top: 4px;
  }

  .header-meta {
    text-align: left;
    z-index: 1;
    font-size: 11px;
    opacity: 0.85;
    line-height: 1.8;
  }

  /* ---- SUMMARY CARDS ---- */
  .summary-row {
    display: flex;
    gap: 14px;
    margin-bottom: 20px;
    flex-wrap: wrap;
  }

  .summary-card {
    flex: 1;
    min-width: 120px;
    background: #f8f8ff;
    border-radius: 10px;
    padding: 14px 16px;
    text-align: center;
  }

  .summary-value {
    font-size: 24px;
    font-weight: 800;
    line-height: 1;
  }

  .summary-label {
    font-size: 11px;
    color: #64748b;
    margin-top: 4px;
    font-weight: 500;
  }

  /* ---- TABLE ---- */
  .table-wrap {
    border-radius: 10px;
    overflow: hidden;
    border: 1px solid #e5e7eb;
    box-shadow: 0 2px 8px rgba(0,0,0,0.06);
  }

  table {
    width: 100%;
    border-collapse: collapse;
    font-size: 11.5px;
  }

  thead {
    background: ${colorHex};
    color: white;
  }

  thead th {
    padding: 11px 14px;
    font-weight: 700;
    text-align: right;
    font-size: 11px;
    letter-spacing: 0.3px;
  }

  tbody tr.even { background: #ffffff; }
  tbody tr.odd  { background: #f8f8fe; }

  tbody tr:hover { background: #ede9fe; }

  tbody td {
    padding: 10px 14px;
    border-bottom: 1px solid #f0f0f8;
    vertical-align: middle;
    text-align: right;
  }

  tbody tr:last-child td { border-bottom: none; }

  /* ---- FOOTER ---- */
  .report-footer {
    margin-top: 24px;
    padding-top: 14px;
    border-top: 1px solid #e5e7eb;
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 10px;
    color: #94a3b8;
  }

  .footer-logo {
    font-weight: 700;
    color: ${colorHex};
    font-size: 12px;
  }

  /* ---- PRINT ---- */
  @media print {
    body { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
    .page-wrap { padding: 16px; }
    .no-print { display: none; }
    .report-header { -webkit-print-color-adjust: exact; }
    thead { -webkit-print-color-adjust: exact; }
    .summary-card { -webkit-print-color-adjust: exact; }
  }

  /* ---- ACTION BAR (screen only) ---- */
  .action-bar {
    display: flex;
    gap: 10px;
    justify-content: flex-end;
    margin-bottom: 18px;
    padding: 12px 16px;
    background: #f8f8ff;
    border-radius: 10px;
    border: 1px solid #e5e7eb;
  }

  .btn {
    padding: 9px 20px;
    border-radius: 8px;
    border: none;
    cursor: pointer;
    font-family: 'Cairo', sans-serif;
    font-size: 13px;
    font-weight: 600;
    transition: all 0.2s;
  }

  .btn-primary {
    background: linear-gradient(135deg, ${colorHex}, ${colorHex}cc);
    color: white;
    box-shadow: 0 4px 12px ${colorHex}55;
  }

  .btn-primary:hover { transform: translateY(-1px); box-shadow: 0 6px 16px ${colorHex}66; }

  .btn-secondary {
    background: white;
    color: #374151;
    border: 1px solid #d1d5db;
  }

  .btn-secondary:hover { background: #f9fafb; }

  .row-count {
    padding: 9px 14px;
    border-radius: 8px;
    background: white;
    border: 1px solid #e5e7eb;
    font-size: 12px;
    color: #6b7280;
    display: flex;
    align-items: center;
    gap: 6px;
    margin-left: auto;
  }

  .badge {
    background: ${colorHex}18;
    color: ${colorHex};
    padding: 2px 8px;
    border-radius: 20px;
    font-weight: 700;
  }
</style>
</head>
<body>
<div class="page-wrap">

  <div class="action-bar no-print">
    <div class="row-count">
      إجمالي السجلات: <span class="badge">${rows ? rows.length : 0}</span>
    </div>
    <button class="btn btn-secondary" onclick="window.close()">✕ إغلاق</button>
    <button class="btn btn-primary" onclick="window.print()">🖨️ طباعة / حفظ PDF</button>
  </div>

  <div class="report-header">
    <div class="header-logo">📦</div>
    <div class="header-info">
      <div class="header-title">${title}</div>
      ${subtitle ? '<div class="header-subtitle">' + subtitle + '</div>' : ''}
    </div>
    <div class="header-meta">
      <div><strong>التاريخ:</strong> ${dateStr}</div>
      <div><strong>الوقت:</strong> ${timeStr}</div>
      <div><strong>النظام:</strong> NTA Warehouse</div>
    </div>
  </div>

  ${summaryHtml}

  <div class="table-wrap">
    <table>
      <thead>
        <tr>${headerRow}</tr>
      </thead>
      <tbody>
        ${bodyRows}
      </tbody>
    </table>
  </div>

  <div class="report-footer">
    <div class="footer-logo">📦 NTA Warehouse</div>
    <div>تم إنشاء هذا التقرير آلياً بواسطة نظام إدارة المخازن</div>
    <div>${dateStr} — ${timeStr}</div>
  </div>

</div>
</body>
</html>`;

        var win = window.open('', '_blank', 'width=1050,height=750,scrollbars=yes,resizable=yes');
        if (win) {
            win.document.open();
            win.document.write(html);
            win.document.close();
        }
    }
};
