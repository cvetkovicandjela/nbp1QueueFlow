import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { api } from "../api.js";
import { useQueueUpdates } from "../useQueueUpdates.js";

export default function AdminQueue() {
    const { serviceId } = useParams();
    const [data, setData] = useState(null);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    const loadQueue = () =>
        api
            .get("/api/admin/queues/" + serviceId)
            .then(setData)
            .catch((err) => setError(err.message));

    useEffect(() => {
        loadQueue();
    }, [serviceId]);

    //kad neko uzme ili otkaze tiket, lista se sama osvezi
    useQueueUpdates([serviceId], loadQueue);

    //izvrsi akciju, prikaze poruku ili gresku, pa ponovo ucita red
    const runAction = async (action, successMessage) => {
        setError("");
        setMessage("");
        try {
            const result = await action();
            setMessage(typeof successMessage === "function" ? successMessage(result) : successMessage);
        } catch (err) {
            setError(err.message);
        }
        await loadQueue();
    };

    const callNext = () =>
        runAction(
            () => api.post("/api/admin/queues/" + serviceId + "/next"),
            (info) => "Pozvan je tiket " + info.ticket.code + "."
        );

    const complete = (ticketId) =>
        runAction(() => api.post("/api/admin/tickets/" + ticketId + "/complete"), "Korisnik je označen kao uslužen.");

    const skip = (ticketId) =>
        runAction(() => api.post("/api/admin/tickets/" + ticketId + "/skip"), "Korisnik je preskočen.");

    const setPriority = (ticketId, priority) =>
        runAction(
            () => api.put("/api/admin/tickets/" + ticketId + "/priority", { priority }),
            priority === 1 ? "Tiket je prioritetan i ide na početak reda." : "Prioritet je uklonjen."
        );

    if (!data) {
        return error ? <p className="error">{error}</p> : <p>Učitavanje...</p>;
    }

    const { service, waiting } = data;
    const hasCalled = !!service.currentTicketId;

    return (
        <div className="stack">
            <p><Link to="/admin">← Svi redovi</Link></p>
            <h1>{service.name}</h1>

            {error && <p className="error">{error}</p>}
            {message && <p className="info">{message}</p>}

            <div className="card stack">
                <h3>Trenutno se obrađuje</h3>
                {hasCalled ? (
                    <>
                        <div className="big-number">{service.currentCode}</div>
                        <div className="row-actions">
                            <button className="ok" onClick={() => complete(service.currentTicketId)}>Označi kao uslužen</button>
                            <button className="danger" onClick={() => skip(service.currentTicketId)}>Preskoči (nije se pojavio)</button>
                        </div>
                    </>
                ) : (
                    <p className="muted">Trenutno nema pozvanog korisnika.</p>
                )}

                <div>
                    <button onClick={callNext} disabled={hasCalled || waiting.length === 0}>
                        Pozovi sledećeg
                    </button>
                    {hasCalled && (
                        <span className="muted"> Prvo završite sa trenutnim korisnikom.</span>
                    )}
                </div>
            </div>

            <h2>Na čekanju ({waiting.length})</h2>
            {waiting.length === 0 ? (
                <p className="muted">Nema korisnika u redu.</p>
            ) : (
                <table>
                    <thead>
                        <tr>
                            <th>Pozicija</th>
                            <th>Tiket</th>
                            <th>Korisnik</th>
                            <th>Uzet u</th>
                            <th>Prioritet</th>
                            <th></th>
                        </tr>
                    </thead>
                    <tbody>
                        {waiting.map((item) => (
                            <tr key={item.ticket.id}>
                                <td>{item.position}</td>
                                <td>{item.ticket.code}</td>
                                <td>{item.userName}</td>
                                <td>{new Date(item.ticket.createdAt).toLocaleTimeString("sr-Latn-RS")}</td>
                                <td>{item.ticket.priority === 1 ? <span className="priority">★ Prioritetan</span> : "Običan"}</td>
                                <td>
                                    {item.ticket.priority === 1 ? (
                                        <button className="secondary" onClick={() => setPriority(item.ticket.id, 0)}>
                                            Ukloni prioritet
                                        </button>
                                    ) : (
                                        <button className="secondary" onClick={() => setPriority(item.ticket.id, 1)}>
                                            Postavi prioritet
                                        </button>
                                    )}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}
        </div>
    );
}