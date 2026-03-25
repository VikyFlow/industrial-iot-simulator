import { NavLink } from "react-router-dom";

const links = [
  { to: "/dashboard", label: "Dashboard" },
  { to: "/telemetry", label: "Historical Telemetry" },
  { to: "/alarms", label: "Alarms" },
  { to: "/manual-input", label: "Manual Input" },
  { to: "/simulator", label: "Simulator Control" }
];

function Sidebar() {
  return (
    <aside className="sidebar">
      <h1 className="sidebar-title">Industrial IoT</h1>

      <nav className="nav-list" aria-label="Main navigation">
        {links.map((link) => (
          <NavLink
            key={link.to}
            to={link.to}
            className={({ isActive }) =>
              isActive ? "nav-link nav-link-active" : "nav-link"
            }
          >
            {link.label}
          </NavLink>
        ))}
      </nav>
    </aside>
  );
}

export default Sidebar;
