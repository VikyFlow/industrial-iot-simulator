const output = document.getElementById("output");
const records = document.getElementById("records");
let simulatorIntervalId = null;

function setOutput(title, content, isError) {
  output.className = isError ? "status-error" : "status-ok";
  output.textContent = `${title}\n\n${content}`;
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

function renderTelemetryRecords(items) {
  records.innerHTML = "";

  if (!Array.isArray(items) || items.length === 0) {
    records.innerHTML = "<div class=\"record\"><h2>No telemetry stored</h2><p>The repository is currently empty.</p></div>";
    return;
  }

  // Render each stored telemetry record in a readable card.
  for (const item of items) {
    const card = document.createElement("article");
    card.className = "record";
    card.innerHTML = `
      <h2>Telemetry Record</h2>
      <p><strong>Id:</strong> ${item.id}</p>
      <p><strong>DeviceId:</strong> ${item.deviceId}</p>
      <p><strong>Temperature:</strong> ${item.temperatureCelsius}</p>
      <p><strong>Pressure:</strong> ${item.pressureBar}</p>
      <p><strong>Humidity:</strong> ${item.humidityPercentage}</p>
      <p><strong>RecordedAtUtc:</strong> ${item.recordedAtUtc}</p>
    `;

    records.appendChild(card);
  }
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
  // Reuse the current device id so the simulator behaves like one selected device.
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
    // Load all telemetry currently stored in the in-memory repository.
    const response = await fetch("/api/telemetry");
    const parsed = await showResponse("Load telemetry", response);

    if (response.ok) {
      renderTelemetryRecords(parsed);
    }
  } catch (error) {
    records.innerHTML = "";
    setOutput("Load telemetry failed", error.message, true);
  }
});

document.getElementById("loadlastButton").addEventListener("click", async () => {
  try {
    const response = await fetch("/api/telemetry/last");
    const parsed = await showResponse("Load last telemetry", response);

    if (response.ok) {
      renderTelemetryRecords(parsed);
    }
  } catch (error) {
    records.innerHTML = "";
    setOutput("Load last telemetry failed", error.message, true);
  }
});

document.getElementById("startSimulatorButton").addEventListener("click", async () => {
  if (simulatorIntervalId !== null) {
    setOutput("Simulator", "The simulator is already running.", false);
    return;
  }

  // Send one payload immediately, then keep sending one every 2 seconds.
  try {
    await sendTelemetryPayload(createRandomTelemetryPayload(), "Simulator started");
    setOutput("Simulator", "Running. Random telemetry is being sent every 2 seconds.", false);
  } catch (error) {
    setOutput("Simulator start failed", error.message, true);
    return;
  }

  simulatorIntervalId = window.setInterval(async () => {
    try {
      await sendTelemetryPayload(createRandomTelemetryPayload(), "Simulator tick");
      setOutput("Simulator", "Running. Random telemetry is being sent every 2 seconds.", false);
    } catch (error) {
      clearInterval(simulatorIntervalId);
      simulatorIntervalId = null;
      setOutput("Simulator stopped due to error", error.message, true);
    }
  }, 2000);
});

document.getElementById("stopSimulatorButton").addEventListener("click", () => {
  if (simulatorIntervalId === null) {
    setOutput("Simulator", "The simulator is already stopped.", false);
    return;
  }

  clearInterval(simulatorIntervalId);
  simulatorIntervalId = null;
  setOutput("Simulator", "Stopped. Automatic telemetry sending has ended.", false);
});

document.getElementById("sendButton").addEventListener("click", async () => {
  try {
    await sendTelemetryPayload(createManualPayload(), "Telemetry submission");
  } catch (error) {
    setOutput("Telemetry submission failed", error.message, true);
  }
});
