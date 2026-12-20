import { useEffect, useState } from "react";
import { api } from "../api.js";
import StatusBadge, { STATUS_LABELS } from "../components/StatusBadge.jsx";

export default function AdminHistory() {
    const [items, setItems] = useState([]);
    const [statusFilter, setStatusFilter] = useState("");
    const [count, setCount] = useState(50);
    const [error, setError] = useState("");

    const loadHistory = () =>
        api
            .get("/api/admin/history?count=" + count)
            .then(setItems)
            .catch((err) => setError(err.message));

    useEffect(() => {
        loadHistory();
    }, [count]);

    // u istoriji nema WAITING i CALLED tiketa
    const statuses = ["COMPLETED", "CANCELLED", "SKIPPED"];

    const filtered = statusFilter
        ? items.filter((item) => item.ticket.status === statusFilter)
        : items;

    return (
        <div>
            <h1>Istorija tiketa</h1>

            <div className="row-actions" style={{ marginBottom: 16 }}>
                <select value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)} style={{ width: "auto" }}>
                    <option value="">Svi statusi</option>
                    {statuses.map((s) => (
                        <option key={s} value={s}>{STATUS_LABELS[s]}</option>
                    ))}
                </select>

                <select value={count} onChange={(e) => setCount(Number(e.target.value))} style={{ width: "auto" }}>
                    <option value={50}>Poslednjih 50</option>
                    <option value={100}>Poslednjih 100</option>
                    <option value={200}>Poslednjih 200</option>
                </select>

                <button className="secondary" onClick={loadHistory}>Osveži</button>
            </div>

            {error && <p className="error">{error}</p>}

            {filtered.length === 0 ? (
                <p className="muted">Nema tiketa za prikaz.</p>
            ) : (
                <table>
                    <thead>
                        <tr>
                            <th>Tiket</th>
                            <th>Usluga</th>
                            <th>Korisnik</th>
                            <th>Status</th>
                            <th>Uzet u</th>
                        </tr>
                    </thead>
                    <tbody>
                        {filtered.map((item) => (
                            <tr key={item.ticket.id}>
                                <td>{item.ticket.code}</td>
                                <td>{item.serviceName}</td>
                                <td>{item.userName}</td>
                                <td><StatusBadge status={item.ticket.status} /></td>
                                <td>{new Date(item.ticket.createdAt).toLocaleString("sr-Latn-RS")}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
}