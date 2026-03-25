const output = document.getElementById("output");
const records = document.getElementById("records");
const dashboardSection = document.getElementById("dashboardSection");
const dashboardRecords = document.getElementById("dashboardRecords");
const simulatorStateValue = document.getElementById("simulatorStateValue");
const simulatorModeValue = document.getElementById("simulatorModeValue");

let simulatorIntervalId = null;

function setOutput(title, content, isError) {
  output.className = isError ? "status-error" : "status-ok";
  output.textContent = `${title}\n\n${content}`;
}

function setSimulatorState(stateText, modeText, isRunning) {
  simulatorStateValue.textContent = stateText;
  simulatorModeValue.textContent = modeText;

  if (isRunning) {
    showRealtimeDashboard();
  } else {
    hideRealtimeDashboard();
  }
}

async function showResponse(title, response) {
  const text = await response.text();
  let parsed = null;
  let pretty = "(empty response)";

  if (text) {
    try {
      parsed = JSON.parse(text);
      pretty = JSON.stringify(parsed, null, 2);
    } catch {
      pretty = text;
    }
  }

  setOutput(`${title}: HTTP ${response.status}`, pretty, !response.ok);
  return parsed;
}

function buildEmptyRow(message, colSpan) {
  return `<tr class="empty-row"><td colspan="${colSpan}">${message}</td></tr>`;
}

function renderTelemetryRecords(items) {
  if (!Array.isArray(items) || items.length === 0) {
    records.innerHTML = buildEmptyRow("No telemetry stored.", 6);
    return;
  }

  records.innerHTML = items.map((item) => `
    <tr>
      <td>${item.id}</td>
      <td>${item.deviceId}</td>
      <td>${item.temperatureCelsius}</td>
      <td>${item.pressureBar}</td>
      <td>${item.humidityPercentage}</td>
      <td>${item.recordedAtUtc}</td>
    </tr>
  `).join("");
}

function renderDeviceStatus(items) {
  if (!Array.isArray(items) || items.length === 0) {
    dashboardRecords.innerHTML = buildEmptyRow("No current device state available.", 5);
    return;
  }

  dashboardRecords.innerHTML = items.map((item) => `
    <tr>
      <td>${item.deviceId}</td>
      <td>${item.temperatureCelsius}</td>
      <td>${item.pressureBar}</td>
      <td>${item.humidityPercentage}</td>
      <td>${item.lastUpdatedUtc}</td>
    </tr>
  `).join("");
}

function showRealtimeDashboard() {
  dashboardSection.classList.remove("dashboard-hidden");
}

function hideRealtimeDashboard() {
  dashboardSection.classList.add("dashboard-hidden");
  dashboardRecords.innerHTML = "";
}

function renderDashboardLoading() {
  dashboardRecords.innerHTML = buildEmptyRow("Waiting for current device state from the API.", 5);
}

function createManualPayload() {
  return {
    deviceId: document.getElementById("deviceId").value,
    temperatureCelsius: Number(document.getElementById("temperature").value),
    pressureBar: Number(document.getElementById("pressure").value),
    humidityPercentage: Number(document.getElementById("humidity").value),
    recordedAtUtc: document.getElementById("recordedAtUtc").value
  };
}

function createRandomTelemetryPayload() {
  // The simulator acts like one selected device that periodically posts fresh values.
  return {
    deviceId: document.getElementById("deviceId").value,
    temperatureCelsius: Number((18 + Math.random() * 12).toFixed(1)),
    pressureBar: Number((0.9 + Math.random() * 0.7).toFixed(2)),
    humidityPercentage: Number((30 + Math.random() * 35).toFixed(1)),
    recordedAtUtc: new Date().toISOString()
  };
}

async function sendTelemetryPayload(payload, title) {
  const response = await fetch("/api/telemetry", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(payload)
  });

  await showResponse(title, response);
  return response;
}

async function refreshRealtimeDashboard() {
  const response = await fetch("/api/device-status");
  const parsed = await showResponse("Device status dashboard", response);

  if (response.ok) {
    renderDeviceStatus(parsed);
  } else {
    renderDashboardLoading();
  }
}

async function loadTelemetry() {
  const response = await fetch("/api/telemetry");
  const parsed = await showResponse("Load telemetry", response);

  if (response.ok) {
    renderTelemetryRecords(parsed);
  }
}

async function loadLatestTelemetry() {
  const response = await fetch("/api/telemetry/last");
  const parsed = await showResponse("Load latest telemetry", response);

  if (response.ok) {
    renderTelemetryRecords(parsed);
  }
}

async function clearTelemetry() {
  const response = await fetch("/api/telemetry", {
    method: "DELETE"
  });

  await showResponse("Clear telemetry", response);

  if (response.ok) {
    records.innerHTML = buildEmptyRow("Telemetry history has been cleared.", 6);

    if (simulatorIntervalId === null) {
      dashboardRecords.innerHTML = buildEmptyRow("No current device state available.", 5);
    }
  }
}

document.getElementById("healthButton").addEventListener("click", async () => {
  try {
    const response = await fetch("/health");
    await showResponse("Health check", response);
  } catch (error) {
    setOutput("Health check failed", error.message, true);
  }
});

document.getElementById("loadButton").addEventListener("click", async () => {
  try {
    await loadTelemetry();
  } catch (error) {
    records.innerHTML = buildEmptyRow("Telemetry could not be loaded.", 6);
    setOutput("Load telemetry failed", error.message, true);
  }
});

document.getElementById("loadlastButton").addEventListener("click", async () => {
  try {
    await loadLatestTelemetry();
  } catch (error) {
    records.innerHTML = buildEmptyRow("Latest telemetry could not be loaded.", 6);
    setOutput("Load latest telemetry failed", error.message, true);
  }
});

document.getElementById("sendButton").addEventListener("click", async () => {
  try {
    await sendTelemetryPayload(createManualPayload(), "Telemetry submission");
  } catch (error) {
    setOutput("Telemetry submission failed", error.message, true);
  }
});

document.getElementById("clearTelemetryButton").addEventListener("click", async () => {
  try {
    await clearTelemetry();
  } catch (error) {
    setOutput("Clear telemetry failed", error.message, true);
  }
});

document.getElementById("startSimulatorButton").addEventListener("click", async () => {
  if (simulatorIntervalId !== null) {
    setOutput("Simulator", "The simulator is already running.", false);
    return;
  }

  setSimulatorState("Running", "Automatic API posting every 2 seconds", true);
  renderDashboardLoading();

  try {
    await sendTelemetryPayload(createRandomTelemetryPayload(), "Simulator started");
    await refreshRealtimeDashboard();
  } catch (error) {
    setSimulatorState("Stopped", "Manual only", false);
    setOutput("Simulator start failed", error.message, true);
    return;
  }

  simulatorIntervalId = window.setInterval(async () => {
    try {
      // The simulator always goes through the same API used by manual telemetry submission.
      await sendTelemetryPayload(createRandomTelemetryPayload(), "Simulator tick");
      await refreshRealtimeDashboard();
    } catch (error) {
      window.clearInterval(simulatorIntervalId);
      simulatorIntervalId = null;
      setSimulatorState("Stopped", "Manual only", false);
      setOutput("Simulator stopped due to error", error.message, true);
    }
  }, 2000);
});

document.getElementById("stopSimulatorButton").addEventListener("click", () => {
  if (simulatorIntervalId === null) {
    setOutput("Simulator", "The simulator is already stopped.", false);
    return;
  }

  window.clearInterval(simulatorIntervalId);
  simulatorIntervalId = null;
  setSimulatorState("Stopped", "Manual only", false);
  setOutput("Simulator", "Stopped. Automatic telemetry sending has ended.", false);
});

records.innerHTML = buildEmptyRow("Load telemetry to inspect historical records.", 6);
setSimulatorState("Stopped", "Manual only", false);
