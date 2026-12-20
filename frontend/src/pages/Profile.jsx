import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../AuthContext.jsx";
import StatusBadge from "../components/StatusBadge.jsx";

export default function Profile() {
    const { user, updateUser, logout } = useAuth();
    const navigate = useNavigate();

    const [name, setName] = useState(user ? user.name : "");
    const [tickets, setTickets] = useState([]);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    useEffect(() => {
        if (!user) return;
        api
            .get("/api/tickets/my")
            .then(setTickets)
            .catch((err) => setError(err.message));
    }, [user]);

    if (!user) {
        return <p className="info">Potrebno je da se <Link to="/login">prijavite</Link>.</p>;
    }

    const handleSave = async (e) => {
        e.preventDefault();
        setError("");
        setMessage("");
        try {
            const updated = await api.put("/api/auth/me", { name });
            updateUser(updated);
            setMessage("Ime je sačuvano.");
        } catch (err) {
            setError(err.message);
        }
    };

    const handleDeleteAccount = async () => {
        if (!window.confirm("Trajno obrisati nalog? Ovo se ne može poništiti.")) return;

        try {
            await api.delete("/api/auth/me");
            await logout();
            navigate("/");
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div className="stack">
            <h1>Moj profil</h1>

            <div className="card">
                <form onSubmit={handleSave}>
                    <div className="form-row">
                        <label>Email</label>
                        <input value={user.email} disabled />
                    </div>
                    <div className="form-row">
                        <label>Ime</label>
                        <input value={name} onChange={(e) => setName(e.target.value)} required />
                    </div>
                    <div className="row-actions">
                        <button type="submit">Sačuvaj</button>
                        <button type="button" className="danger" onClick={handleDeleteAccount}>Obriši nalog</button>
                    </div>
                </form>
            </div>

            {error && <p className="error">{error}</p>}
            {message && <p className="info">{message}</p>}

            <h2>Istorija tiketa</h2>
            {tickets.length === 0 ? (
                <p className="muted">Još nemate nijedan tiket.</p>
            ) : (
                <table>
                    <thead>
                        <tr>
                            <th>Usluga</th>
                            <th>Tiket</th>
                            <th>Status</th>
                            <th>Vreme</th>
                        </tr>
                    </thead>
                    <tbody>
                        {tickets.map((item) => (
                            <tr key={item.ticket.id}>
                                <td>{item.serviceName}</td>
                                <td>
                                    <Link to={"/ticket/" + item.ticket.id}>{item.ticket.code}</Link>
                                </td>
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