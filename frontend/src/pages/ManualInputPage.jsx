import { useState } from "react";
import PageHeader from "../components/PageHeader";
import { sendTelemetry } from "../api/telemetryApi";

function ManualInputPage() {
  const [formData, setFormData] = useState({
    deviceId: "6f9619ff-8b86-d011-b42d-00cf4fc964ff",
    temperatureCelsius: "23.5",
    pressureBar: "1.2",
    humidityPercentage: "45",
    recordedAtUtc: new Date().toISOString()
  });
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [resultMessage, setResultMessage] = useState("No request sent yet.");
  const [resultType, setResultType] = useState("");

  function handleChange(event) {
    const { name, value } = event.target;

    setFormData((current) => ({
      ...current,
      [name]: value
    }));
  }

  async function handleSubmit(event) {
    event.preventDefault();

    try {
      setIsSubmitting(true);
      setResultType("");
      setResultMessage("Sending telemetry to the backend...");

      const payload = {
        deviceId: formData.deviceId,
        temperatureCelsius: Number(formData.temperatureCelsius),
        pressureBar: Number(formData.pressureBar),
        humidityPercentage: Number(formData.humidityPercentage),
        recordedAtUtc: formData.recordedAtUtc
      };

      const result = await sendTelemetry(payload);
      setResultType("success");
      setResultMessage(JSON.stringify(result, null, 2));
    } catch (error) {
      setResultType("error");
      setResultMessage(error.message);
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <>
      <PageHeader
        title="Manual Input"
        description="Manually create a telemetry payload and send it to the backend."
      />

      <section className="panel">
        <div className="panel-toolbar">
          <div>
            <h2 className="section-title">Telemetry Form</h2>
            <p className="section-text">Target: POST /api/telemetry</p>
          </div>
        </div>

        <form className="form-grid" onSubmit={handleSubmit}>
          <div className="form-field form-field-wide">
            <label htmlFor="deviceId">Device ID</label>
            <input
              id="deviceId"
              name="deviceId"
              value={formData.deviceId}
              onChange={handleChange}
            />
          </div>

          <div className="form-field">
            <label htmlFor="temperatureCelsius">Temperature Celsius</label>
            <input
              id="temperatureCelsius"
              name="temperatureCelsius"
              type="number"
              step="0.1"
              value={formData.temperatureCelsius}
              onChange={handleChange}
            />
          </div>

          <div className="form-field">
            <label htmlFor="pressureBar">Pressure Bar</label>
            <input
              id="pressureBar"
              name="pressureBar"
              type="number"
              step="0.1"
              value={formData.pressureBar}
              onChange={handleChange}
            />
          </div>

          <div className="form-field">
            <label htmlFor="humidityPercentage">Humidity Percentage</label>
            <input
              id="humidityPercentage"
              name="humidityPercentage"
              type="number"
              step="0.1"
              value={formData.humidityPercentage}
              onChange={handleChange}
            />
          </div>

          <div className="form-field">
            <label htmlFor="recordedAtUtc">Recorded At UTC</label>
            <input
              id="recordedAtUtc"
              name="recordedAtUtc"
              value={formData.recordedAtUtc}
              onChange={handleChange}
            />
          </div>

          <div className="form-actions">
            <button className="button" type="submit" disabled={isSubmitting}>
              {isSubmitting ? "Sending..." : "Send Telemetry"}
            </button>
          </div>
        </form>

        <div className={`message-box ${resultType === "error" ? "message-box-error" : ""}`}>
          <strong>Submission Result</strong>
          <pre className="result-output">{resultMessage}</pre>
        </div>
      </section>
    </>
  );
}

export default ManualInputPage;
