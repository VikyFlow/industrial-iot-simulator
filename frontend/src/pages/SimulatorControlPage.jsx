import PageHeader from "../components/PageHeader";
import { useSimulator } from "../contexts/SimulatorContext";

function SimulatorControlPage() {
  const {
    deviceId,
    setDeviceId,
    isRunning,
    lastPayload,
    lastResult,
    startSimulator,
    stopSimulator
  } = useSimulator();

  return (
    <>
      <PageHeader
        title="Simulator Control"
        description="Start and stop the frontend simulator that posts telemetry to the backend."
      />

      <section className="panel">
        <div className="panel-toolbar">
          <div>
            <h2 className="section-title">Simulator Actions</h2>
            <p className="section-text">The simulator posts random telemetry every 2 seconds.</p>
          </div>
        </div>

        <div className="summary-grid">
          <div className={`summary-box ${isRunning ? "summary-box-running" : "summary-box-stopped"}`}>
            <h2>Status</h2>
            <p>{isRunning ? "Running" : "Stopped"}</p>
          </div>

          <div className="summary-box">
            <h2>Interval</h2>
            <p>2000 ms</p>
          </div>

          <div className="summary-box">
            <h2>Transport</h2>
            <p>POST /api/telemetry</p>
          </div>
        </div>

        <div className="form-grid simulator-grid">
          <div className="form-field form-field-wide">
            <label htmlFor="simulatorDeviceId">Device ID</label>
            <input
              id="simulatorDeviceId"
              value={deviceId}
              onChange={(event) => setDeviceId(event.target.value)}
              disabled={isRunning}
            />
          </div>

          <div className="form-actions">
            <div className="button-group">
              <button className="button button-primary" type="button" onClick={startSimulator} disabled={isRunning}>
                Start Simulator
              </button>
              <button className="button button-danger" type="button" onClick={stopSimulator} disabled={!isRunning}>
                Stop Simulator
              </button>
            </div>
          </div>
        </div>

        <div className="placeholder-stack">
          <div className="message-box">
            <strong>Latest Backend Result</strong>
            <pre className="result-output">{lastResult}</pre>
          </div>

          <div className="message-box">
            <strong>Latest Generated Payload</strong>
            <pre className="result-output">
              {lastPayload ? JSON.stringify(lastPayload, null, 2) : "No payload generated yet."}
            </pre>
          </div>
        </div>
      </section>
    </>
  );
}

export default SimulatorControlPage;
