export async function getDeviceStatuses() {
  const response = await fetch("/api/device-status");

  if (!response.ok) {
    throw new Error(`Failed to load device status. HTTP ${response.status}`);
  }

  return response.json();
}
