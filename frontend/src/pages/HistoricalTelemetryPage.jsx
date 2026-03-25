import { useEffect, useState } from "react";
import PageHeader from "../components/PageHeader";
import { getTelemetryRecords } from "../api/telemetryApi";

function HistoricalTelemetryPage() {
  const [records, setRecords] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState("");

  async function loadTelemetry() {
    try {
      setIsLoading(true);
      setErrorMessage("");

      const data = await getTelemetryRecords();
      setRecords(data);
    } catch (error) {
      setErrorMessage(error.message);
    } finally {
      setIsLoading(false);
    }
  }

  useEffect(() => {
    loadTelemetry();
  }, []);

  return (
    <>
      <PageHeader
        title="Historical Telemetry"
        description="Load and inspect telemetry history stored by the backend."
      />

      <section className="panel">
        <div className="panel-toolbar">
          <div>
            <h2 className="section-title">Telemetry Records</h2>
            <p className="section-text">Source: GET /api/telemetry</p>
          </div>

          <button className="button" type="button" onClick={loadTelemetry}>
            Refresh
          </button>
        </div>

        {isLoading ? (
          <div className="placeholder-box">
            <h2>Loading</h2>
            <p>The page is requesting telemetry records from the backend.</p>
          </div>
        ) : null}

        {!isLoading && errorMessage ? (
          <div className="message-box message-box-error">
            <strong>Could not load telemetry.</strong>
            <p>{errorMessage}</p>
          </div>
        ) : null}

        {!isLoading && !errorMessage && records.length === 0 ? (
          <div className="placeholder-box">
            <h2>No telemetry records</h2>
            <p>The backend returned an empty list.</p>
          </div>
        ) : null}

        {!isLoading && !errorMessage && records.length > 0 ? (
          <div className="table-shell">
            <table className="data-table">
              <thead>
                <tr>
                  <th>Record Id</th>
                  <th>DeviceId</th>
                  <th>Temperature</th>
                  <th>Pressure</th>
                  <th>Humidity</th>
                  <th>RecordedAtUtc</th>
                </tr>
              </thead>
              <tbody>
                {records.map((record) => (
                  <tr key={record.id}>
                    <td>{record.id}</td>
                    <td>{record.deviceId}</td>
                    <td>{record.temperatureCelsius}</td>
                    <td>{record.pressureBar}</td>
                    <td>{record.humidityPercentage}</td>
                    <td>{record.recordedAtUtc}</td>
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

export default HistoricalTelemetryPage;
