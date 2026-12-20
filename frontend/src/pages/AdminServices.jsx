import { useEffect, useState } from "react";
import { api } from "../api.js";

const EMPTY_FORM = { name: "", description: "", avgMinutes: 5, isActive: true };

export default function AdminServices() {
    const [services, setServices] = useState([]);
    const [form, setForm] = useState(EMPTY_FORM);
    const [editingId, setEditingId] = useState(null);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    const loadServices = () =>
        api
            .get("/api/services")
            .then(setServices)
            .catch((err) => setError(err.message));

    useEffect(() => {
        loadServices();
    }, []);

    const handleChange = (key, value) => {
        setForm({ ...form, [key]: value });
    };

    const handleEdit = (service) => {
        setForm({
            name: service.name,
            description: service.description || "",
            avgMinutes: service.avgMinutes,
            isActive: service.isActive,
        });
        setEditingId(service.id);
        setError("");
        setMessage("");
        window.scrollTo({ top: 0, behavior: "smooth" });
    };

    const handleCancel = () => {
        setForm(EMPTY_FORM);
        setEditingId(null);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setError("");
        setMessage("");

        const body = {
            name: form.name.trim(),
            description: form.description,
            avgMinutes: Number(form.avgMinutes),
            isActive: form.isActive,
        };

        try {
            if (editingId) {
                await api.put("/api/services/" + editingId, body);
                setMessage("Izmene su sačuvane.");
            } else {
                await api.post("/api/services", body);
                setMessage("Usluga je dodata.");
            }
            handleCancel();
            loadServices();
        } catch (err) {
            setError(err.message);
        }
    };

    const handleDelete = async (service) => {
        if (!window.confirm('Obrisati uslugu "' + service.name + '"?')) return;

        setError("");
        setMessage("");
        try {
            await api.delete("/api/services/" + service.id);
            setMessage("Usluga je obrisana.");
            if (editingId === service.id) handleCancel();
            loadServices();
        } catch (err) {
            setError(err.message);
        }
    };

    return (
        <div>
            <h1>Upravljanje uslugama</h1>

            <div className="card">
                <h3>{editingId ? "Izmena usluge" : "Nova usluga"}</h3>
                <form onSubmit={handleSubmit}>
                    <div className="form-row">
                        <label>Naziv *</label>
                        <input value={form.name} onChange={(e) => handleChange("name", e.target.value)} required />
                    </div>
                    <div className="form-row">
                        <label>Opis</label>
                        <textarea
                            rows={3}
                            value={form.description}
                            onChange={(e) => handleChange("description", e.target.value)}
                        />
                    </div>
                    <div className="form-row">
                        <label>Prosečno trajanje obrade jednog korisnika (min)</label>
                        <input
                            type="number"
                            min="1"
                            value={form.avgMinutes}
                            onChange={(e) => handleChange("avgMinutes", e.target.value)}
                            required
                        />
                    </div>
                    <div className="checkbox-row">
                        <input
                            id="isActive"
                            type="checkbox"
                            checked={form.isActive}
                            onChange={(e) => handleChange("isActive", e.target.checked)}
                        />
                        <label htmlFor="isActive">Usluga je aktivna (korisnici mogu da uzimaju tikete)</label>
                    </div>

                    <div className="row-actions">
                        <button type="submit">{editingId ? "Sačuvaj izmene" : "Dodaj uslugu"}</button>
                        {editingId && (
                            <button type="button" className="secondary" onClick={handleCancel}>Otkaži</button>
                        )}
                    </div>
                </form>
            </div>

            {error && <p className="error">{error}</p>}
            {message && <p className="info">{message}</p>}

            <h2>Usluge ({services.length})</h2>
            <table>
                <thead>
                    <tr>
                        <th>Naziv</th>
                        <th>Opis</th>
                        <th>Trajanje</th>
                        <th>Aktivna</th>
                        <th>Na čekanju</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    {services.map((service) => (
                        <tr key={service.id}>
                            <td>{service.name}</td>
                            <td>{service.description || "-"}</td>
                            <td>{service.avgMinutes} min</td>
                            <td>{service.isActive ? "Da" : "Ne"}</td>
                            <td>{service.waitingCount}</td>
                            <td>
                                <div className="row-actions">
                                    <button className="secondary" onClick={() => handleEdit(service)}>Izmeni</button>
                                    <button className="danger" onClick={() => handleDelete(service)}>Obriši</button>
                                </div>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}