import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { api } from "../api.js";
import { useQueueUpdates } from "../useQueueUpdates.js";

export default function AdminQueues() {
    const [queues, setQueues] = useState([]);
    const [error, setError] = useState("");

    const loadQueues = () =>
        api
            .get("/api/admin/queues")
            .then(setQueues)
            .catch((err) => setError(err.message));

    useEffect(() => {
        loadQueues();
    }, []);

    // uzivo: kad se bilo koji red promeni, osvezimo pregled
    useQueueUpdates(
        queues.map((q) => q.id),
        loadQueues
    );

    const totalWaiting = queues.reduce((sum, q) => sum + q.waitingCount, 0);

    return (
        <div>
            <h1>Redovi čekanja</h1>
            <p className="muted">Ukupno korisnika na čekanju: <strong>{totalWaiting}</strong></p>

            {error && <p className="error">{error}</p>}

            <div className="grid">
                {queues.map((queue) => (
                    <div key={queue.id} className="card stack">
                        <h3>{queue.name}</h3>

                        <div>
                            <div>Na čekanju: <strong>{queue.waitingCount}</strong></div>
                            <div>Trenutno se obrađuje: <strong>{queue.currentCode || "-"}</strong></div>
                            {!queue.isActive && <div className="muted">Usluga je neaktivna</div>}
                        </div>

                        <Link to={"/admin/queue/" + queue.id} className="btn">Otvori red</Link>
                    </div>
                ))}
            </div>
        </div>
    );
}