export async function getAlarms() {
  const response = await fetch("/api/alarms");

  if (!response.ok) {
    throw new Error(`Failed to load alarms. HTTP ${response.status}`);
  }

  return response.json();
}

export async function getActiveAlarms() {
  const response = await fetch("/api/alarms/active");

  if (!response.ok) {
    throw new Error(`Failed to load active alarms. HTTP ${response.status}`);
  }

  return response.json();
}
