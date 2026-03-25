import { createContext, useContext, useEffect, useRef, useState } from "react";
import { sendTelemetry } from "../api/telemetryApi";

const SimulatorContext = createContext(null);

function SimulatorProvider({ children }) {
  const [deviceId, setDeviceId] = useState("6f9619ff-8b86-d011-b42d-00cf4fc964ff");
  const [isRunning, setIsRunning] = useState(false);
  const [lastPayload, setLastPayload] = useState(null);
  const [lastResult, setLastResult] = useState("Simulator has not started yet.");
  const intervalIdRef = useRef(null);

  function createRandomTelemetryPayload() {
    return {
      deviceId,
      temperatureCelsius: Number((18 + Math.random() * 12).toFixed(1)),
      pressureBar: Number((0.9 + Math.random() * 0.7).toFixed(2)),
      humidityPercentage: Number((30 + Math.random() * 35).toFixed(1)),
      recordedAtUtc: new Date().toISOString()
    };
  }

  async function sendSimulatorTick(label) {
    const payload = createRandomTelemetryPayload();
    setLastPayload(payload);

    const result = await sendTelemetry(payload);
    setLastResult(`${label}\n\n${JSON.stringify(result, null, 2)}`);
  }

  async function startSimulator() {
    if (isRunning) {
      return;
    }

    try {
      await sendSimulatorTick("Simulator started");
      setIsRunning(true);

      intervalIdRef.current = window.setInterval(async () => {
        try {
          await sendSimulatorTick("Simulator tick");
        } catch (error) {
          if (intervalIdRef.current !== null) {
            window.clearInterval(intervalIdRef.current);
            intervalIdRef.current = null;
          }

          setIsRunning(false);
          setLastResult(`Simulator stopped due to error\n\n${error.message}`);
        }
      }, 2000);
    } catch (error) {
      setLastResult(`Simulator start failed\n\n${error.message}`);
    }
  }

  function stopSimulator() {
    if (intervalIdRef.current !== null) {
      window.clearInterval(intervalIdRef.current);
      intervalIdRef.current = null;
    }

    setIsRunning(false);
    setLastResult("Simulator stopped.");
  }

  useEffect(() => {
    return () => {
      if (intervalIdRef.current !== null) {
        window.clearInterval(intervalIdRef.current);
      }
    };
  }, []);

  const value = {
    deviceId,
    setDeviceId,
    isRunning,
    lastPayload,
    lastResult,
    startSimulator,
    stopSimulator
  };

  return <SimulatorContext.Provider value={value}>{children}</SimulatorContext.Provider>;
}

function useSimulator() {
  const context = useContext(SimulatorContext);

  if (!context) {
    throw new Error("useSimulator must be used inside SimulatorProvider.");
  }

  return context;
}

export { SimulatorProvider, useSimulator };
