import { useEffect, useState } from "react";
import api from "../services/api";

export default function Dashboard() {
  const [apps, setApps] = useState([]);
  const [position, setPosition] = useState("");
  const [company, setCompany] = useState("");

  const load = async () => {
    try {
      const res = await api.get("/jobapplications");
      setApps(res.data);
    } catch (err) {
      alert("Could not load applications");
    }
  };

  const create = async () => {
    try {
      await api.post("/jobapplications", {
        position,
        company,
        notes: "",
        status: 0
      });
      setPosition("");
      setCompany("");
      load();
    } catch (err) {
      alert("Error creating application");
    }
  };

  useEffect(() => {
    load();
  }, []);

  return (
    <div>
      <h2>Dashboard</h2>
      <input
        placeholder="Position"
        value={position}
        onChange={e => setPosition(e.target.value)}
      />
      <input
        placeholder="Company"
        value={company}
        onChange={e => setCompany(e.target.value)}
      />
      <button onClick={create}>Add</button>

      <ul>
        {apps.map(a => (
          <li key={a.id}>
            {a.position} - {a.company} - {a.status}
          </li>
        ))}
      </ul>
    </div>
  );
}
