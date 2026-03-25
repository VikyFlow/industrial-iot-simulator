import { useEffect, useRef, useState } from "react";
import PageHeader from "../components/PageHeader";
import { getDeviceStatuses } from "../api/deviceStatusApi";
import { getActiveAlarms } from "../api/alarmApi";
import { useSimulator } from "../contexts/SimulatorContext";

function DashboardPage() {
  const autoRefreshIntervalMs = 5000;
  const { isRunning, deviceId, lastPayload } = useSimulator();
  const [deviceStatuses, setDeviceStatuses] = useState([]);
  const [activeAlarms, setActiveAlarms] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState("");
  const [activeAlarmsError, setActiveAlarmsError] = useState("");
  const [lastRefreshText, setLastRefreshText] = useState("Not refreshed yet");
  const pollingIntervalRef = useRef(null);

  async function loadDeviceStatuses(showLoadingState = false) {
    try {
      if (showLoadingState) {
        setIsLoading(true);
      }

      setErrorMessage("");

      const data = await getDeviceStatuses();
      setDeviceStatuses(data);
      setLastRefreshText(new Date().toLocaleTimeString());
    } catch (error) {
      setErrorMessage(error.message);
    } finally {
      setIsLoading(false);
    }
  }

  async function loadActiveAlarms() {
    try {
      setActiveAlarmsError("");

      const data = await getActiveAlarms();
      setActiveAlarms(data);
    } catch (error) {
      setActiveAlarmsError(error.message);
    }
  }

  useEffect(() => {
    loadDeviceStatuses(true);
    loadActiveAlarms();
  }, []);

  useEffect(() => {
    function startPolling() {
      if (pollingIntervalRef.current !== null) {
        return;
      }

      pollingIntervalRef.current = window.setInterval(() => {
        if (document.visibilityState === "visible") {
          loadDeviceStatuses(false);
          loadActiveAlarms();
        }
      }, autoRefreshIntervalMs);
    }

    function stopPolling() {
      if (pollingIntervalRef.current !== null) {
        window.clearInterval(pollingIntervalRef.current);
        pollingIntervalRef.current = null;
      }
    }

    function handleVisibilityChange() {
      if (document.visibilityState === "visible") {
        loadDeviceStatuses(false);
        loadActiveAlarms();
        startPolling();
      } else {
        stopPolling();
      }
    }

    startPolling();
    document.addEventListener("visibilitychange", handleVisibilityChange);

    return () => {
      stopPolling();
      document.removeEventListener("visibilitychange", handleVisibilityChange);
    };
  }, []);

  return (
    <>
      <PageHeader
        title="Dashboard"
        description="Current device status from the backend and a simple realtime overview."
      />

      <section className="panel dashboard-stack">
        <div className="panel-toolbar">
          <div>
            <h2 className="section-title">Current Device Status</h2>
            <p className="section-text">Source: GET /api/device-status | Auto refresh every 5 seconds</p>
          </div>

          <button className="button" type="button" onClick={() => loadDeviceStatuses(true)}>
            Refresh
          </button>
        </div>

        <div className="summary-grid">
          <div className="summary-box">
            <h2>Device Count</h2>
            <p>{deviceStatuses.length}</p>
          </div>

          <div className={`summary-box ${isRunning ? "summary-box-running" : "summary-box-stopped"}`}>
            <h2>Simulator State</h2>
            <p>{isRunning ? "Running" : "Stopped"}</p>
          </div>

          <div className="summary-box">
            <h2>Last Refresh</h2>
            <p>{lastRefreshText}</p>
          </div>
        </div>

        <div className="summary-grid">
          <div className="summary-box">
            <h2>Simulator Device</h2>
            <p>{deviceId}</p>
          </div>

          <div className="summary-box">
            <h2>Latest Payload Time</h2>
            <p>{lastPayload ? lastPayload.recordedAtUtc : "No payload yet"}</p>
          </div>

          <div className="summary-box">
            <h2>Realtime Mode</h2>
            <p>{isRunning ? "Polling + simulator active" : "Polling only"}</p>
          </div>
        </div>

        {isLoading ? (
          <div className="placeholder-box">
            <h2>Loading</h2>
            <p>The page is requesting current device state from the backend.</p>
          </div>
        ) : null}

        {!isLoading && errorMessage ? (
          <div className="message-box message-box-error">
            <strong>Could not load device status.</strong>
            <p>{errorMessage}</p>
          </div>
        ) : null}

        {!isLoading && !errorMessage && deviceStatuses.length === 0 ? (
          <div className="placeholder-box">
            <h2>No current device state</h2>
            <p>The backend returned an empty list. Send telemetry first to create device status.</p>
          </div>
        ) : null}

        {!isLoading && !errorMessage && deviceStatuses.length > 0 ? (
          <div className="table-shell">
            <table className="data-table">
              <thead>
                <tr>
                  <th>DeviceId</th>
                  <th>Temperature</th>
                  <th>Pressure</th>
                  <th>Humidity</th>
                  <th>LastUpdatedUtc</th>
                </tr>
              </thead>
              <tbody>
                {deviceStatuses.map((status) => (
                  <tr key={status.deviceId}>
                    <td>{status.deviceId}</td>
                    <td>{status.temperatureCelsius}</td>
                    <td>{status.pressureBar}</td>
                    <td>{status.humidityPercentage}</td>
                    <td>{status.lastUpdatedUtc}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : null}

        <div className="panel-toolbar">
          <div>
            <h2 className="section-title">Active Alarms</h2>
            <p className="section-text">Source: GET /api/alarms/active</p>
          </div>
        </div>

        {activeAlarmsError ? (
          <div className="message-box message-box-error">
            <strong>Could not load active alarms.</strong>
            <p>{activeAlarmsError}</p>
          </div>
        ) : null}

        {!activeAlarmsError && activeAlarms.length === 0 ? (
          <div className="placeholder-box">
            <h2>No active alarms</h2>
            <p>Current telemetry is not generating active alarms.</p>
          </div>
        ) : null}

        {!activeAlarmsError && activeAlarms.length > 0 ? (
          <div className="table-shell">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Severity</th>
                  <th>Code</th>
                  <th>DeviceId</th>
                  <th>Message</th>
                  <th>TriggeredAtUtc</th>
                </tr>
              </thead>
              <tbody>
                {activeAlarms.map((alarm) => (
                  <tr key={alarm.id}>
                    <td>
                      <span className={`status-chip ${alarm.severity === "Error" ? "status-chip-error" : "status-chip-warning"}`}>
                        {alarm.severity}
                      </span>
                    </td>
                    <td>{alarm.code}</td>
                    <td>{alarm.deviceId}</td>
                    <td>{alarm.message}</td>
                    <td>{alarm.triggeredAtUtc}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        ) : null}
      </section>
    </>
  );
}

export default DashboardPage;
