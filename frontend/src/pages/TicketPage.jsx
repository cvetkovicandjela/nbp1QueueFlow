import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../api.js";
import StatusBadge from "../components/StatusBadge.jsx";
import { useQueueUpdates } from "../useQueueUpdates.js";

export default function TicketPage() {
    const { id } = useParams();
    const [info, setInfo] = useState(null);
    const [error, setError] = useState("");

    const loadTicket = () =>
        api.get("/api/tickets/" + id).then(setInfo).catch((err) => setError(err.message));

    useEffect(() => {
        loadTicket();
    }, [id]);

    //kad se promeni red ove usluge, ponovo ucitamo tiket
    useQueueUpdates(info ? [info.ticket.serviceId] : [], loadTicket);

    // kad korisnik bude pozvan, to se vidi i u naslovu taba
    useEffect(() => {
        if (info && info.ticket.status === "CALLED") {
            document.title = "🔔 Vi ste na redu! - QueueFlow";
        } else {
            document.title = "QueueFlow";
        }
        return () => {
            document.title = "QueueFlow";
        };
    }, [info]);

    const handleCancel = async () => {
        if (!window.confirm("Da li ste sigurni da želite da otkažete tiket?")) return;

        setError("");
        try {
            const updated = await api.delete("/api/tickets/" + id);
            setInfo(updated);
        } catch (err) {
            setError(err.message);
        }
    };

    if (error && !info) return <p className="error">{error}</p>;
    if (!info) return <p>Učitavanje...</p>;

    const ticket = info.ticket;
    const waiting = ticket.status === "WAITING";

    return (
        <div>
            <p><Link to="/">← Sve usluge</Link></p>

            <div className="ticket-card">
                <h2>{info.serviceName}</h2>
                <StatusBadge status={ticket.status} />

                {ticket.status === "CALLED" && (
                    <div className="called-box" style={{ marginTop: 16 }}>
                        Vi ste na redu! Javite se na šalter.
                    </div>
                )}

                <div className="stats">
                    <div>
                        <div className="stat-label">Vaš broj</div>
                        <div className="big-number">{ticket.number}</div>
                    </div>
                    <div>
                        <div className="stat-label">Trenutno se obrađuje</div>
                        <div className="big-number">{info.currentCode || "—"}</div>
                    </div>
                    <div>
                        <div className="stat-label">Vaša pozicija</div>
                        <div className="big-number">{waiting ? info.position : "—"}</div>
                    </div>
                </div>

                <p>Tiket <strong>{ticket.code}</strong></p>

                {waiting && (
                    <p className="muted">Procenjeno vreme čekanja: oko {info.estimatedMinutes} min</p>
                )}
                {ticket.status === "COMPLETED" && <p>Hvala, vaš zahtev je obrađen.</p>}
                {ticket.status === "CANCELLED" && <p className="muted">Ovaj tiket je otkazan.</p>}
                {ticket.status === "SKIPPED" && (
                    <p className="muted">Niste se pojavili kada ste pozvani, pa je tiket preskočen. Možete uzeti novi.</p>
                )}

                {error && <p className="error">{error}</p>}

                {waiting && (
                    <div className="row-actions" style={{ justifyContent: "center" }}>
                        <button className="danger" onClick={handleCancel}>Otkaži tiket</button>
                    </div>
                )}

                {(waiting || ticket.status === "CALLED") && (
                    <p className="live">🟢 Pozicija se ažurira automatski.</p>
                )}
            </div>
        </div>
    );
}