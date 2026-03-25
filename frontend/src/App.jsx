import { Navigate, Route, Routes } from "react-router-dom";
import Layout from "./components/Layout";
import { SimulatorProvider } from "./contexts/SimulatorContext";
import DashboardPage from "./pages/DashboardPage";
import HistoricalTelemetryPage from "./pages/HistoricalTelemetryPage";
import AlarmsPage from "./pages/AlarmsPage";
import ManualInputPage from "./pages/ManualInputPage";
import SimulatorControlPage from "./pages/SimulatorControlPage";

function App() {
  return (
    <SimulatorProvider>
      <Routes>
        <Route path="/" element={<Layout />}>
          <Route index element={<Navigate to="/dashboard" replace />} />
          <Route path="dashboard" element={<DashboardPage />} />
          <Route path="telemetry" element={<HistoricalTelemetryPage />} />
          <Route path="alarms" element={<AlarmsPage />} />
          <Route path="manual-input" element={<ManualInputPage />} />
          <Route path="simulator" element={<SimulatorControlPage />} />
        </Route>
      </Routes>
    </SimulatorProvider>
  );
}

export default App;
