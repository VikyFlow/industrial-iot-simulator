export async function getTelemetryRecords() {
  const response = await fetch("/api/telemetry");

  if (!response.ok) {
    throw new Error(`Failed to load telemetry. HTTP ${response.status}`);
  }

  return response.json();
}

export async function sendTelemetry(payload) {
  const response = await fetch("/api/telemetry", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify(payload)
  });

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(`Failed to send telemetry. HTTP ${response.status}`);
  }

  return data;
}
