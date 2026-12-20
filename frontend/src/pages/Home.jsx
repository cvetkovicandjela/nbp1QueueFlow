import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { api } from "../api.js";
import { useAuth } from "../AuthContext.jsx";
import { useQueueUpdates } from "../useQueueUpdates.js";

export default function Home() {
    const { user } = useAuth();
    const navigate = useNavigate();

    const [services, setServices] = useState([]);
    const [myTickets, setMyTickets] = useState([]);
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(true);

    const loadServices = () =>
        api.get("/api/services").then(setServices).catch((err) => setError(err.message));

    const loadMyTickets = () => {
        if (!user) {
            setMyTickets([]);
            return Promise.resolve();
        }
        return api.get("/api/tickets/my").then(setMyTickets).catch((err) => setError(err.message));
    };

    useEffect(() => {
        Promise.all([loadServices(), loadMyTickets()]).finally(() => setLoading(false));
    }, [user]);

    //kad se promeni bilo koji red, osvezimo listu
    useQueueUpdates(
        services.map((s) => s.id),
        () => {
            loadServices();
            loadMyTickets();
        }
    );

    // aktivan tiket (WAITING ili CALLED) korisnika za datu uslugu
    const findActiveTicket = (serviceId) =>
        myTickets.find(
            (t) =>
                t.ticket.serviceId === serviceId &&
                (t.ticket.status === "WAITING" || t.ticket.status === "CALLED")
        );

    const takeTicket = async (serviceId) => {
        setError("");
        try {
            const info = await api.post("/api/tickets", { serviceId });
            navigate("/ticket/" + info.ticket.id);
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div>
            <h1>Usluge studentske službe</h1>
            <p className="muted">Izaberite uslugu i preuzmite elektronski tiket. Ne morate fizički da čekate u redu.</p>

            {error && <p className="error">{error}</p>}
            {loading && <p>Učitavanje...</p>}

            <div className="grid">
                {services.map((service) => {
                    const active = findActiveTicket(service.id);

                    return (
                        <div key={service.id} className="card stack">
                            <h3>{service.name}</h3>
                            <p className="muted">{service.description}</p>

                            <div>
                                <div>Na čekanju: <strong>{service.waitingCount}</strong></div>
                                <div>Trenutno se obrađuje: <strong>{service.currentCode || "-"}</strong></div>
                                <div className="muted">Prosečno trajanje: {service.avgMinutes} min</div>
                            </div>

                            {!service.isActive ? (
                                <button disabled>Trenutno nije aktivna</button>
                            ) : active ? (
                                <Link to={"/ticket/" + active.ticket.id} className="btn secondary">
                                    Prati svoj tiket ({active.ticket.code})
                                </Link>
                            ) : user ? (
                                <button onClick={() => takeTicket(service.id)}>Uzmi tiket</button>
                            ) : (
                                <Link to="/login" className="btn secondary">Prijavite se da biste uzeli tiket</Link>
                            )}
                        </div>
                    );
                })}
            </div>
        </div>
    );
}